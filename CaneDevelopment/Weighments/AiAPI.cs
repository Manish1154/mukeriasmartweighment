using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace CaneDevelopment.Weighments
{
    public class AiAPI
    {
        public async Task<string> CallAPI(string APIURL, string front_image, string back_image, string top_image, string side_image, string unit_id, string weighbridge_id, string weighment_type)
        {
            try
            {
                //"http://192.168.2.151:5051/process"
                var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Post, APIURL);
                var content = new MultipartFormDataContent();
                if (front_image.Trim().Length > 0) content.Add(new StreamContent(File.OpenRead(front_image)), "front_image", front_image);
                if (back_image.Trim().Length > 0) content.Add(new StreamContent(File.OpenRead(back_image)), "back_image", back_image);
                if (side_image.Trim().Length > 0) content.Add(new StreamContent(File.OpenRead(side_image)), "side_image", side_image);
                if (top_image.Trim().Length > 0) content.Add(new StreamContent(File.OpenRead(top_image)), "top_image", top_image);
                content.Add(new StringContent(unit_id), "unit_id");
                content.Add(new StringContent(weighbridge_id), "weighbridge_id");
                content.Add(new StringContent(weighment_type), "weighment_type");
                request.Content = content;
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                string Result = await response.Content.ReadAsStringAsync();
                return Result;
            }
            catch (Exception ex)
            {
                return "VIBException" + ex.Message;
            }
        }

        public Root ProcessData(string jsonString)
        {

            Root response =JsonConvert.DeserializeObject<Root>(jsonString);
            return response;
        }

    }

    public class Root
    {
        public string status { get; set; }
        public string message { get; set; }
        public Data data { get; set; }
    }

    public class Data
    {
        public string transaction_id { get; set; }
        public string unit_id { get; set; }
        public bool overall_safe { get; set; }
        public string overall_status { get; set; }
        public string overall_reason { get; set; }
        public Weighments weighments { get; set; }
        public PerformanceMetrics performance_metrics { get; set; }
    }

    public class Weighments
    {
        public Tare TARE { get; set; }
    }

    public class Tare
    {
        public string weighbridge_id { get; set; }
        public object weighment_id { get; set; }
        public bool overall_safe { get; set; }
        public string overall_status { get; set; }
        public string overall_reason { get; set; }
        public Views views { get; set; }
    }

    public class Views
    {
        public CameraView FRONT { get; set; }
        public CameraView BACK { get; set; }
        public CameraView SIDE { get; set; }
        public CameraView TOP { get; set; }
    }

    public class CameraView
    {
        public string status { get; set; }
        public bool? is_safe { get; set; }
        public bool? vehicle_outside_ramp { get; set; }
        public bool? person_on_ramp { get; set; }
        public bool? vehicle_loaded { get; set; }
        public bool? multiple_vehicles { get; set; }
        public bool? vehicle_present { get; set; }
        public int? inspection_id { get; set; }
        public DateTime? processed_time { get; set; }
    }

    public class PerformanceMetrics
    {
        public double total_processing_time_ms { get; set; }
        public PerformanceDetails details { get; set; }
    }

    public class PerformanceDetails
    {
        public double side_view_ms { get; set; }
        public double back_view_ms { get; set; }
        public double front_view_ms { get; set; }
        public double top_view_ms { get; set; }
    }
}
