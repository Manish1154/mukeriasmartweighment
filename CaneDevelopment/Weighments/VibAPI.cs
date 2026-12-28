using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public class AIResult
    {
        public int ProcessMode { get; set; }
        public bool ISSafe { get; set; }
        public string Remark { get; set; }
        public string ANNOTATED_FRONT_IMAGE { get; set; }
        public string ANNOTATED_BACK_IMAGE { get; set; }
        public string ANNOTATED_SIDE_IMAGE { get; set; }
        public string ANNOTATED_TOP_IMAGE { get; set; }
        public string JsonResult { get; set; }
    }

    public class VibAPI
    {
        private static readonly HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        private readonly string url;
        private readonly string apiKey;
        private readonly string unitId;
        private readonly string weighbridgeId;

        public VibAPI(string url, string apiKey, string unitId, string weighbridgeId)
        {
            this.url = url;
            this.apiKey = apiKey;
            this.unitId = unitId;
            this.weighbridgeId = weighbridgeId;
        }

        public static VibAPI ForCounter(int counter)
        {
            string apiKey = ConfigurationManager.AppSettings["AI_API_KEY"];
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("AI_API_KEY is missing from application configuration.");

            const string query = @"SELECT K.K_AI_API_URL, K.K_KANTA_NAME
                FROM KANTA K WHERE K.K_ID = @counter";
            using (var connection = new SqlConnection(Constr.constr))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@counter", SqlDbType.Int).Value = counter;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("AI counter settings were not found.");
                    return new VibAPI(reader["K_AI_API_URL"].ToString(), apiKey,
                        GWControl.FACTORY_CODE.ToString(CultureInfo.InvariantCulture), reader["K_KANTA_NAME"].ToString());
                }
            }
        }

        public async Task<AIResult> CallAI(string weighmentType, string frontImage, string backImage,
            string sideImage, string topImage)
        {
            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(apiKey)
                || string.IsNullOrWhiteSpace(unitId) || string.IsNullOrWhiteSpace(weighbridgeId))
                throw new InvalidOperationException("AI service settings are incomplete.");

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            using (var content = new MultipartFormDataContent())
            {
                request.Headers.Add("x-api-key", apiKey);
                content.Add(new StringContent(unitId), "unit_id");
                content.Add(new StringContent(weighbridgeId), "weighbridge_id");
                content.Add(new StringContent(weighmentType), "weighment_type");
                AddImage(content, "front_image", frontImage);
                AddImage(content, "back_image", backImage);
                AddImage(content, "side_image", sideImage);
                AddImage(content, "top_image", topImage);
                request.Content = content;
                using (HttpResponseMessage response = await client.SendAsync(request).ConfigureAwait(false))
                {
                    response.EnsureSuccessStatusCode();
                    string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    JObject root = JObject.Parse(json);
                    JToken status = root["status"];
                    JToken data = root["data"];
                    if (status == null || status.Type != JTokenType.String || string.IsNullOrWhiteSpace((string)status)
                        || data == null || data.Type != JTokenType.Object)
                        throw new InvalidDataException("Invalid AI response.");
                    if (string.Equals((string)status, "error", StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("AI service returned an error: " + (string)data["error"]);
                    JToken safe = data["overall_safe"];
                    if (safe == null || safe.Type != JTokenType.Boolean)
                        throw new InvalidDataException("AI response does not contain a valid safety result.");
                    return new AIResult
                    {
                        ProcessMode = 1,
                        ISSafe = (bool)safe,
                        Remark = (string)data["overall_reason"],
                        JsonResult = json,
                        ANNOTATED_FRONT_IMAGE = GetAnnotatedImage(data, "FRONT"),
                        ANNOTATED_BACK_IMAGE = GetAnnotatedImage(data, "BACK"),
                        ANNOTATED_SIDE_IMAGE = GetAnnotatedImage(data, "SIDE"),
                        ANNOTATED_TOP_IMAGE = GetAnnotatedImage(data, "TOP")
                    };
                }

            }
        }

        private static void AddImage(MultipartFormDataContent content, string field, string path)
        {
            if (!string.IsNullOrEmpty(path))
                content.Add(new StreamContent(File.OpenRead(path)), field, Path.GetFileName(path));
        }

        private static string GetAnnotatedImage(JToken data, string view)
        {
            JToken views = data["weighments"] == null ? null : data["weighments"]["views"];
            JToken image = views == null ? null : views[view];
            if (image == null)
                return null;
            string folder = (string)image["annotated_image_folder"];
            string name = (string)image["annotated_image_name"];
            if (string.IsNullOrWhiteSpace(folder) || string.IsNullOrWhiteSpace(name))
                return null;
            if (Path.GetFileName(name) != name)
                throw new InvalidDataException("Invalid AI annotated image filename.");
            return Path.Combine(folder, name);
        }

        internal static class AIEvidence
        {
            public static bool WaitForImageReady(string path)
            {
                var elapsed = System.Diagnostics.Stopwatch.StartNew();
                long lastSize = -1;
                while (elapsed.ElapsedMilliseconds < 5000)
                {
                    try
                    {
                        if (File.Exists(path))
                        {
                            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
                            {
                                long size = stream.Length;
                                if (size > 0 && size == lastSize)
                                {
                                    using (var image = Image.FromStream(stream, false, true))
                                        return image.Width > 0 && image.Height > 0;
                                }
                                lastSize = size;
                            }
                        }
                    }
                    catch (IOException) { }
                    catch (ArgumentException) { }
                    catch (OutOfMemoryException) { }
                    Thread.Sleep(200);
                }
                return false;
            }

            public static void SaveBackup(string fileName)
            {
                if (string.IsNullOrWhiteSpace(fileName))
                    return;
                string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImgFileBackup");
                Directory.CreateDirectory(directory);
                File.Copy(Path.Combine(GWControl.IMAGE_FOLDER_PATH, fileName), Path.Combine(directory, fileName), true);
            }

            public static string SaveAnnotatedImage(string annotatedPath, string originalName, string imageTime, string view)
            {
                if (string.IsNullOrWhiteSpace(annotatedPath))
                    return originalName;
                if (!File.Exists(annotatedPath))
                    throw new FileNotFoundException("AI annotated image not found.", annotatedPath);
                string extension = Path.GetExtension(annotatedPath);
                string name = "AI_" + GWControl.KANTA_COUNTERNO + "_" + imageTime + "_A" + view + extension;
                File.Copy(annotatedPath, Path.Combine(GWControl.IMAGE_FOLDER_PATH, name), false);
                string message;
                if (!new VibrantLib.Server.Command().CopyTokenImageToServer(name, out message) || !string.IsNullOrWhiteSpace(message))
                    throw new IOException("AI annotated image could not be copied to server: " + message);
                return name;
            }

            public static void SaveAbnormalDetails(string documentNo, string reason, string frontName, string backName, string json)
            {
                const string query = @"UPDATE ABNORMAL_WMNT SET AW_IMG1=@front, AW_IMG2=@back, AW_AI_RESP=@response
                    WHERE AW_TYPE='1' AND AW_DOC_NO=@document AND AW_REASON=@reason AND AW_ACTION=0";
                using (var connection = new SqlConnection(Constr.constr))
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@front", SqlDbType.VarChar, 50).Value = frontName;
                    command.Parameters.Add("@back", SqlDbType.VarChar, 50).Value = backName;
                    command.Parameters.Add("@response", SqlDbType.NVarChar, -1).Value = (object)json ?? DBNull.Value;
                    command.Parameters.AddWithValue("@document", documentNo);
                    command.Parameters.AddWithValue("@reason", reason);
                    connection.Open();
                    if (command.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("AI abnormal record was not updated.");
                }
            }
        }
    }
}
