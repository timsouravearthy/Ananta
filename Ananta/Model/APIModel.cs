using Ananta.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Ananta.Model
{
    public static class APIModel
    {
        public static async void ExcelSendServer(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return;

            string fileName = Path.GetFileName(filePath);

            string ftpUrl = "ftp://www.agskipl.in/httpdocs/Uploads/Excel/" + fileName;

            string ftpUsername = "agskiakb";
            string ftpPassword = "4e4DejJ^o?iQtjs4";

            try
            {
                byte[] fileBytes = await File.ReadAllBytesAsync(filePath);

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);

                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
                request.UseBinary = true;
                request.UsePassive = true;
                request.KeepAlive = false;

                request.ContentLength = fileBytes.Length;

                using (Stream requestStream = await request.GetRequestStreamAsync())
                {
                    await requestStream.WriteAsync(fileBytes, 0, fileBytes.Length);
                }

                using (FtpWebResponse response =
                       (FtpWebResponse)await request.GetResponseAsync())
                {
                    if (response.StatusCode == FtpStatusCode.ClosingData ||
                        response.StatusCode == FtpStatusCode.CommandOK)
                    {
                        // Delete local file after successful FTP upload
                        File.Delete(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("FTP Upload Error: " + ex.Message);
            }
        }
        //public async static void ExcelSendServer(string filePath)
        //{
        //    if (filePath != "" || filePath != null)
        //    {
        //        //string filePath = "C:\\MEDICORE\\MaxPulse_General\\SHARE\\0029_Aman_07032024_1025_HRV.xls";
        //        string fileName = Path.GetFileName(filePath);
        //        byte[] fileBytes = File.ReadAllBytes(filePath);

        //        string base64String = Convert.ToBase64String(fileBytes);

        //        string url = APIURL() + "File/Save/Excel"; // Replace with your API URL
        //        ApiModel model = new ApiModel
        //        {
        //            Type = "Excel",
        //            Format = "xls",
        //            File = base64String,
        //            FileName = fileName
        //        };

        //        try
        //        {
        //            using (HttpClient client = new HttpClient())
        //            {
        //                string json = JsonConvert.SerializeObject(model);
        //                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
        //                HttpResponseMessage response = await client.PostAsync(url, content);
        //                response.EnsureSuccessStatusCode();

        //                string responseBody = await response.Content.ReadAsStringAsync();
        //                //textBox1.Text = responseBody;
        //            }
        //        }
        //        catch (HttpRequestException ex)
        //        {
        //            MessageBox.Show($"Request error: {ex.Message}");
        //        }
        //    }
        //    //return true;
        //}
        //public async static void ReportSendServer(string filePath)
        //{
        //    if (filePath != "" || filePath != null)
        //    {

        //        string fileName = Path.GetFileName(filePath);
        //        byte[] fileBytes = File.ReadAllBytes(filePath);

        //        string base64String = Convert.ToBase64String(fileBytes);

        //        string url = APIURL() + "/File/Save/Report"; // Replace with your API URL
        //        ApiModel model = new ApiModel
        //        {
        //            Type = "Excel",
        //            Format = "jpg",
        //            File = base64String,
        //            FileName = fileName
        //        };

        //        try
        //        {
        //            using (HttpClient client = new HttpClient())
        //            {
        //                string json = JsonConvert.SerializeObject(model);
        //                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
        //                HttpResponseMessage response = await client.PostAsync(url, content);
        //                response.EnsureSuccessStatusCode();

        //                string responseBody = await response.Content.ReadAsStringAsync();
        //                //textBox1.Text = responseBody;
        //            }
        //        }
        //        catch (HttpRequestException ex)
        //        {
        //            MessageBox.Show($"Request error: {ex.Message}");
        //        }
        //    }
        //    //return true;
        //}
        public async static void ReportSendServer(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return;

            string fileName = Path.GetFileName(filePath);

            string ftpUrl = "ftp://www.agskipl.in/httpdocs/Uploads/Report/" + fileName;

            string ftpUsername = "agskiakb";
            string ftpPassword = "4e4DejJ^o?iQtjs4";

            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);

                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
                request.UseBinary = true;
                request.UsePassive = true;
                request.KeepAlive = false;

                byte[] fileBytes = File.ReadAllBytes(filePath);

                request.ContentLength = fileBytes.Length;

                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(fileBytes, 0, fileBytes.Length);
                }

                using (FtpWebResponse response =
                       (FtpWebResponse)request.GetResponse())
                {
                    Console.WriteLine("Upload completed: " + response.StatusDescription);
                    // Delete local file after successful upload
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Upload failed: " + ex.Message);
            }
        }
        public static string APIURL()
        {
            string query = "SELECT Top 1 [Val] from Settings WHERE [Key]='API_URL';"; // Change this query as per your requirement

            using (SqlConnection connection = new SqlConnection(MDIParentDashboard.SQLConnection))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            reader.Read();
                            return reader.GetString(0);
                        }
                        else
                        {
                            Console.WriteLine("No records found.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }

                }
            }
            return "";
        }
    }
}
