using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using HRModel.Admin;
using HR.DataBase;
using HR.DBService;
using Newtonsoft.Json;

namespace HR.CalibreWebSol.Controllers
{
    public static class SMSClass
    {
        private static SMSCredentialE GetSMSCredential(string SMSType)
        {
            SMSCredentialE obj = new SMSCredentialE();
            using (var ctx = new HRDataEntities())
            {
                var parameters = new object[] { SMSType };
                obj = ctx.Database.SqlQuery<SMSCredentialE>("SP_User_GetLatestSMSCredential {0}", parameters).FirstOrDefault();
            }
            return obj;
        }
        public static bool isUnicodeSMSContent(String Content)
        {
            bool isUnicode = ASCIIEncoding.GetEncoding(0).GetString(ASCIIEncoding.GetEncoding(0).GetBytes(Content)) != Content;
            return isUnicode;
        }
        public static string GetOnlyThirtyChar(string txt)
        {
            if (txt.Length <= 30)
                return txt;
            else
            {
                return txt.Substring(0, 27) + "...";
            }
        }
        #region SMS Template Entity and Data
        public static SMSTemplate_E GetSMSTemplate(int ID)
        {
            //string SMSTemplate = "";

            SMSTemplate_E SMSTemplate = new SMSTemplate_E();

            try
            {
                using (WebClient wc = new WebClient())
                {
                    wc.Encoding = Encoding.UTF8;
                    var resultjson = wc.DownloadString(PhysicalFilePath.SMSTemplate);
                    var SMSTemplateData = (SMSTemplateE)JsonConvert.DeserializeObject(resultjson, typeof(SMSTemplateE));
                    if (SMSTemplateData.Result == true)
                    {
                        SMSTemplate = SMSTemplateData.SMSTemplateData.Where(x => x.ID == ID && x.IsActive == 1 && x.Entity_Id != null && x.Template_Id != null).FirstOrDefault();
                    }
                }
            }
            catch { }
            if (string.IsNullOrEmpty(SMSTemplate.SMSTemplate))
                SMSTemplate.SMSTemplate = "";
            else
            {
                SMSTemplate.SMSTemplate = SMSTemplate.SMSTemplate.Replace(" ", "%20");
            }
            return SMSTemplate;
        }
        public class SMSTemplateE
        {
            public string Message { get; set; }
            public bool Result { get; set; }
            public List<SMSTemplate_E> SMSTemplateData { get; set; }
        }
        public partial class SMSTemplate_E
        {
            public int ID { get; set; }
            public string SMSTemplate { get; set; }
            public Nullable<int> IsActive { get; set; }
            public Nullable<int> CreateBy { get; set; }
            public Nullable<System.DateTime> CreateDate { get; set; }
            public Nullable<int> CreateOfficeId { get; set; }
            public string IpAddress { get; set; }
            public string Entity_Id { get; set; }
            public string Template_Id { get; set; }
            public Nullable<int> Template_Type { get; set; }
            public string Resistered_TSP { get; set; }
            public Nullable<int> Module_Id { get; set; }
            public string ClientName { get; set; }
        }
        #endregion     
        #region Home Send SMS
        public static string Home_SendSMS(long? mobileNumber,string EmpName)
        {
            //string Content = "Dear " + item.EmpName + ", Calibre Websol Pvt Ltd wishes you a very Happy Birthday.";
            var SMSTemplate = SMSClass.GetSMSTemplate(47);
            if (SMSTemplate.SMSTemplate != "")
            {
                string Content = string.Format(SMSTemplate.SMSTemplate, GetOnlyThirtyChar(EmpName));
                try
                {
                    string SMSType = isUnicodeSMSContent(Content) == true ? "Hindi" : "English";
                    SMSCredentialE objSMS_C = GetSMSCredential(SMSType);
                    WebClient Client = new WebClient();
                    string baseUrl = string.Format(objSMS_C.SMSUrl, objSMS_C.UserName, objSMS_C.Password, objSMS_C.SenderId, mobileNumber, HttpUtility.UrlEncode(Content.Replace("%20", " ")), SMSTemplate.Entity_Id, SMSTemplate.Template_Id);

                    Stream data = Client.OpenRead(baseUrl);
                    StreamReader reader = new StreamReader(data);
                    string UUID = reader.ReadToEnd().ToString();
                    data.Close();
                    reader.Close();
                    return Content;
                }
                catch {
                    return "";
                }
            } 
            else
            {
                return "";
            }
        }
        #endregion        
    }
}