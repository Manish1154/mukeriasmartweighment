using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighment
{
    internal static class VlcCamera
    {
        private sealed class CameraPicture : AxHost
        {
            private CameraPicture() : base("") { }

            public static Image FromComPicture(object picture)
            {
                return GetPictureFromIPicture(picture);
            }
        }

        internal sealed class Connection
        {
            private readonly AxAXVLC.AxVLCPlugin2 player;
            private readonly Label label;
            private readonly string cameraName;
            private readonly string urlFormat;
            private readonly string user;
            private readonly string password;
            private readonly string ip;
            private DateTime nextAttempt = DateTime.MinValue;
            private bool itemAdded;
            private bool statusFailed;

            public Connection(AxAXVLC.AxVLCPlugin2 player, Label label, string cameraName,
                string urlFormat, string user, string password, string ip)
            {
                this.player = player;
                this.label = label;
                this.cameraName = cameraName;
                this.urlFormat = urlFormat;
                this.user = user;
                this.password = password;
                this.ip = ip;
            }

            public bool HasPlaylistItem { get { return itemAdded; } }
            public bool IsPlaying { get; private set; }

            public void Update()
            {
                DateTime now = DateTime.UtcNow;
                try
                {
                    if (statusFailed && now < nextAttempt)
                        return;

                    if (!statusFailed && itemAdded && player.playlist.isPlaying)
                    {
                        IsPlaying = true;
                        player.Visible = true;
                        label.ForeColor = Color.Green;
                        label.Text = cameraName + " CAMERA WORKING";
                        nextAttempt = now.AddSeconds(10);
                        return;
                    }

                    IsPlaying = false;
                    if (label.ForeColor == Color.Green)
                    {
                        player.Visible = false;
                        label.ForeColor = Color.Red;
                        label.Text = cameraName + " CAMERA NOT WORKING";
                    }

                    if (now < nextAttempt)
                        return;

                    nextAttempt = now.AddSeconds(10);
                    label.ForeColor = Color.Red;
                    label.Text = cameraName + " CAMERA RECONNECTING";
                    player.Visible = true;
                    if (!itemAdded)
                    {
                        string url = string.Format(urlFormat, HttpUtility.UrlEncode(user), HttpUtility.UrlEncode(password), ip);
                        player.playlist.add(new Uri(url).AbsoluteUri);
                        itemAdded = true;
                    }
                    else
                    {
                        player.playlist.stop();
                    }
                    player.playlist.play();
                    statusFailed = false;
                }
                catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException ||
                    ex is ArgumentException || ex is FormatException || ex is InvalidOperationException)
                {
                    IsPlaying = false;
                    statusFailed = true;
                    nextAttempt = now.AddSeconds(10);
                    label.ForeColor = Color.Red;
                    label.Text = cameraName + " CAMERA ERROR: " + ex.Message;
                }
            }
        }

        public static bool Capture(AxAXVLC.AxVLCPlugin2 player, string fileName, string cameraName, out string message)
        {
            message = "";
            if (!player.playlist.isPlaying)
            {
                message = "Please check the " + cameraName + " camera.";
                return false;
            }

            string directory = Directory.GetCurrentDirectory();
            for (int attempt = 0; attempt < 5; attempt++)
            {
                var existing = new HashSet<string>(Directory.GetFiles(directory, "*.bmp"), StringComparer.OrdinalIgnoreCase);
                object picture = player.video.takeSnapshot();
                if (picture != null)
                {
                    using (Image image = CameraPicture.FromComPicture(picture))
                    using (FileStream output = new FileStream(Path.Combine(GWControl.IMAGE_FOLDER_PATH, fileName), FileMode.CreateNew))
                        image.Save(output, ImageFormat.Bmp);
                    return new VibrantLib.Server.Command().CopyTokenImageToServer(fileName, out message);
                }

                Thread.Sleep(1000);
                string[] snapshots = Directory.GetFiles(directory, "*.bmp")
                    .Where(path => !existing.Contains(path))
                    .OrderByDescending(path => File.GetCreationTimeUtc(path))
                    .ToArray();
                if (snapshots.Length > 1)
                {
                    message = "Multiple new BMP files found; unable to identify the " + cameraName + " camera image.";
                    return false;
                }
                if (snapshots.Length == 1)
                {
                    using (Image image = Image.FromFile(snapshots[0]))
                    using (FileStream output = new FileStream(Path.Combine(GWControl.IMAGE_FOLDER_PATH, fileName), FileMode.CreateNew))
                        image.Save(output, ImageFormat.Bmp);
                    return new VibrantLib.Server.Command().CopyTokenImageToServer(fileName, out message);
                }
            }

            message = "The " + cameraName + " camera did not save a new BMP image in " + directory + ".";
            return false;
        }
    }
}
