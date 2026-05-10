using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GcmSharp;
using System.Net;
using System.IO;
using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;

namespace HR.DBService
{
    public class PushAndroidNotication
    {
        //public void GetPushNotficationHR(string MessageId, string BodyMessage, string MessageTitle)
        //{
        //    try
        //    {
        //        GcmManagerOptions options = new GcmManagerOptions()
        //        {
        //            AuthenticationKey = PhysicalFilePath.AuthenticationKey,//"Auth Key",
        //            PackageName = PhysicalFilePath.PackageName,//"com.example.notification",
        //            SenderId = PhysicalFilePath.SenderId,//"SenderId",
        //            Expect100Continue = false, //default
        //            UseNagleAlgorithm = false //default
        //        };

        //        GcmManager manager = new GcmManager(options);

        //        GcmMessage message = new GcmMessage().To(MessageId)
        //              .WithData(new { body = BodyMessage, date = DateTime.Now.ToString("dd/MM/yyyy"), time = DateTime.Now.ToString("hh:mm tt"), title = MessageTitle, icon = "https://my.calibrewebsol.com/images/calibrelogo.png" });

        //        GcmMessageResponse response = manager.SendMessage(message);
        //        string ss = response.Success.ToString();
        //        string ss1 = response.ResponseStatus.ToString();


        //    }
        //    catch (Exception ex)
        //    {
        //        string Msg = ex.Message;
        //        return;
        //    }
        //}

        //Commented on 10/02/2026 start
        //public void GetPushNotficationHR(string MessageId, string BodyMessage, string MessageTitle, string NotificationType)
        //{
        //    try
        //    {
        //        string serverKey = "AIzaSyD2jD3e8R0I0JEF2RN45y-pSSew6zNCIMc";
        //        //string serverKey = PhysicalFilePath.AuthenticationKey;

        //        try
        //        {
        //            var result = "-1";
        //            var webAddr = "https://fcm.googleapis.com/fcm/send";

        //            var httpWebRequest = (HttpWebRequest)WebRequest.Create(webAddr);
        //            httpWebRequest.ContentType = "application/json";
        //            httpWebRequest.Headers.Add("Authorization:key=" + serverKey);
        //            httpWebRequest.Method = "POST";

        //            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
        //            {
        //                String TokenId = MessageId;
        //                string json = "{\"to\": \"" + TokenId + "\",\"data\": {\"body\": \"" + BodyMessage + "\",\"title\": \"" + MessageTitle + "\",\"NotificationType\": \"" + NotificationType + "\",\"newdate\": \"" + DateTime.Now.ToString("dd/MM/yyyy") + "\",\"newtime\": \"" + DateTime.Now.ToString("hh:mm tt") + "\"}}";
        //                streamWriter.Write(json);
        //                streamWriter.Flush();
        //            }

        //            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
        //            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
        //            {
        //                result = streamReader.ReadToEnd();
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            string ex_message = ex.Message;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        string Msg = ex.Message;
        //    }
        //}

        //public void GetPushNotficationHR_Task(string MessageId, string BodyMessage, string MessageTitle, string NotificationType, string TaskId)
        //{
        //    try
        //    {
        //        string serverKey = "AIzaSyD2jD3e8R0I0JEF2RN45y-pSSew6zNCIMc";
        //        // string serverKey = PhysicalFilePath.AuthenticationKey;
        //        try
        //        {
        //            var result = "-1";
        //            var webAddr = "https://fcm.googleapis.com/fcm/send";

        //            var httpWebRequest = (HttpWebRequest)WebRequest.Create(webAddr);
        //            httpWebRequest.ContentType = "application/json";
        //            httpWebRequest.Headers.Add("Authorization:key=" + serverKey);
        //            httpWebRequest.Method = "POST";

        //            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
        //            {
        //                String TokenId = MessageId;
        //                string json = "{\"to\": \"" + TokenId + "\",\"data\": {\"body\": \"" + BodyMessage + "\",\"title\": \"" + MessageTitle + "\",\"NotificationType\": \"" + NotificationType + "\",\"TaskId\": \"" + TaskId + "\",\"newdate\": \"" + DateTime.Now.ToString("dd/MM/yyyy") + "\",\"newtime\": \"" + DateTime.Now.ToString("hh:mm tt") + "\"}}";
        //                streamWriter.Write(json);
        //                streamWriter.Flush();
        //            }

        //            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
        //            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
        //            {
        //                result = streamReader.ReadToEnd();
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            string ex_message = ex.Message;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string Msg = ex.Message;
        //    }
        //}


        //Commented on 10/02/2026 end


       

        private static string GetAccessToken()
        {
            
            string path = System.Web.Hosting.HostingEnvironment.MapPath("~/NotificationFile/Notification.json");
            //string path = PhysicalFilePath.AuthenticationKey;
            GoogleCredential credential = GoogleCredential.FromFile(path).CreateScoped("https://www.googleapis.com/auth/firebase.messaging");

            return credential.UnderlyingCredential.GetAccessTokenForRequestAsync().Result;
        }

        public static string SendNotification(string deviceToken, string title, string body)
        {
            try
            {
                string accessToken = GetAccessToken();

                string url = "https://fcm.googleapis.com/v1/projects/pwd-sewa-bd7b2/messages:send";

                var payload = new
                {
                    message = new
                    {
                        token = deviceToken,
                        notification = new
                        {
                            title = title,
                            body = body
                        },
                        data = new
                        {
                            date = DateTime.Now.ToString("dd/MM/yyyy"),
                            time = DateTime.Now.ToString("hh:mm tt")
                        }
                    }
                };

                string json = JsonConvert.SerializeObject(payload);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Headers.Add("Authorization", "Bearer " + accessToken);

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                var response = (HttpWebResponse)request.GetResponse();

                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }


        public string GetPushNotficationHR(string MessageId, string BodyMessage, string MessageTitle, string NotificationType)
        {
            try
            {
                string accessToken = GetAccessToken();

                string url = "https://fcm.googleapis.com/v1/projects/pwd-sewa-bd7b2/messages:send";

                var payload = new
                {
                    message = new
                    {
                        token = MessageId,
                        notification = new
                        {
                            title = MessageTitle,
                            body = BodyMessage
                        },
                        data = new
                        {
                            date = DateTime.Now.ToString("dd/MM/yyyy"),
                            time = DateTime.Now.ToString("hh:mm tt")
                        }
                    }
                };

                string json = JsonConvert.SerializeObject(payload);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Headers.Add("Authorization", "Bearer " + accessToken);

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                var response = (HttpWebResponse)request.GetResponse();

                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }


        public void GetPushNotficationHR_Task(string MessageId, string BodyMessage, string MessageTitle, string NotificationType, string TaskId)
        {
            try
            {
                string accessToken = GetAccessToken();
                var webAddr = "https://fcm.googleapis.com/v1/projects/pwd-sewa-bd7b2/messages:send";

                var httpWebRequest = (HttpWebRequest)WebRequest.Create(webAddr);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Headers.Add("Authorization", "Bearer " + accessToken);
                httpWebRequest.Method = "POST";

                var payload = new
                {
                    message = new
                    {
                        token = MessageId,
                        notification = new
                        {
                            title = MessageTitle,
                            body = BodyMessage
                        },
                        data = new
                        {
                            NotificationType = NotificationType,
                            TaskId = TaskId,
                            newdate = DateTime.Now.ToString("dd/MM/yyyy"),
                            newtime = DateTime.Now.ToString("hh:mm tt")
                        }
                    }
                };

                string json = JsonConvert.SerializeObject(payload);

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                }

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();

                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    string result = streamReader.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                using (var reader = new StreamReader(ex.Response.GetResponseStream()))
                {
                    string error = reader.ReadToEnd(); 
                }
            }
        }
        
    }
}
