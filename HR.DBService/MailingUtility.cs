using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using HR.DataBase;

namespace HR.DBService
{
    public class MailingUtility
    {
        public static EmailCredentialE GetEmailCredential(int? MailType)
        {
            EmailCredentialE obj = new EmailCredentialE();
            using (var ctx = new HRDataEntities())
            {
                string DisplayName = "";
                if (MailType == 2)
                {
                    MailType = 2;
                    DisplayName = "CPWD ERS";
                }
                else if (MailType == 4)
                {
                    MailType = 4;
                    DisplayName = "Delhi Fire Service";
                }
                else if (MailType == 3)
                {
                    MailType = 3;
                    DisplayName = "Delhi Metro Rail Corp";
                }
                else if (MailType == 1)
                {
                    MailType = 1;
                    DisplayName = "PWD Delhi";
                }
                else
                {
                    MailType = 0;
                    DisplayName = "Calibre Websol Pvt. Ltd.";
                }

                var parameters = new object[] { MailType };
                obj = ctx.Database.SqlQuery<EmailCredentialE>("SP_User_GetLatestEmailCredential {0}", parameters).FirstOrDefault();
                obj.DisplayName = DisplayName;
            }
            return obj;
        }
        #region IMailSender Members
        public void Send(IList<string> lstTo, IList<string> lstCC, string strSubject, string strBody, bool isHtml, int? MailType)
        {
            try
            {
                EmailCredentialE objEmail_C = GetEmailCredential(MailType);
                string FromAddress = objEmail_C.FromAddress;
                string BCCAddress = objEmail_C.BCCAddress;
                string SmtpServer = objEmail_C.SmtpServer;
                int Port = objEmail_C.Port;
                string Username = objEmail_C.Username;
                string Password = objEmail_C.Password;
                string DisplayName = objEmail_C.DisplayName;

                var mailMessage = new MailMessage { };
                mailMessage.From = new MailAddress(FromAddress, DisplayName);
                foreach (string strTo in lstTo)
                    mailMessage.To.Add(new MailAddress(strTo));
                if (!string.IsNullOrEmpty(BCCAddress))
                {
                    mailMessage.Bcc.Add(new MailAddress(BCCAddress));
                }
                try
                {
                    foreach (string strCC in lstCC)
                        mailMessage.CC.Add(new MailAddress(strCC));
                }
                catch { }
                mailMessage.Subject = strSubject;
                mailMessage.Body = strBody;
                mailMessage.IsBodyHtml = isHtml;

                if (Port != 0)
                {
                    var smtp = new SmtpClient(SmtpServer, Port) { };
                    smtp.UseDefaultCredentials = true;
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential(Username, Password);
                    smtp.Send(mailMessage);
                }
                else
                {
                    var smtp = new SmtpClient(SmtpServer, Port) { };
                    smtp.Credentials = new NetworkCredential(Username, Password);
                    smtp.Send(mailMessage);
                }
            }
            catch
            {
                
            }
        }
        
        public void Send(string strTo, List<string> strCC, string strSubject, string strBody, bool isHtml, int? MailType)
        {
            Send(new List<string> { strTo }, strCC, strSubject, strBody, isHtml, MailType);
        }

        public void SendWithAttachment(IList<string> lstTo, IList<string> lstCC, string strSubject, string strBody, IList<string> FilePathList, int? MailType)
        {
            try
            {
                EmailCredentialE objEmail_C = GetEmailCredential(MailType);
                string FromAddress = objEmail_C.FromAddress;
                string BCCAddress = objEmail_C.BCCAddress;
                string SmtpServer = objEmail_C.SmtpServer;
                int Port = objEmail_C.Port;
                string Username = objEmail_C.Username;
                string Password = objEmail_C.Password;
                string DisplayName = objEmail_C.DisplayName;

                var mailMessage = new MailMessage { };
                mailMessage.From = new MailAddress(FromAddress, DisplayName);
                foreach (string strTo in lstTo)
                    mailMessage.To.Add(new MailAddress(strTo));

                if (!string.IsNullOrEmpty(BCCAddress))
                {
                    mailMessage.Bcc.Add(new MailAddress(BCCAddress));
                }

                try
                {
                    foreach (string strCC in lstCC)
                        mailMessage.CC.Add(new MailAddress(strCC));
                }
                catch { }
                if (FilePathList != null)
                {
                    foreach (string strFilePath in FilePathList)
                    {
                        if (!string.IsNullOrEmpty(strFilePath))
                        {
                            Attachment aaa = new Attachment(strFilePath);
                            mailMessage.Attachments.Add(aaa);
                        }
                    }
                }
                mailMessage.Subject = strSubject;
                mailMessage.Body = strBody;
                mailMessage.IsBodyHtml = true;

                if (Port != 0)
                {
                    var smtp = new SmtpClient(SmtpServer, Port) { };
                    smtp.UseDefaultCredentials = true;
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential(Username, Password);
                    smtp.Send(mailMessage);
                }
                else
                {
                    var smtp = new SmtpClient(SmtpServer, Port) { };
                    smtp.Credentials = new NetworkCredential(Username, Password);
                    smtp.Send(mailMessage);
                }
            }
            catch
            {
                
            }
        }

        #endregion
        public class EmailCredentialE
        {
            public string FromAddress { get; set; }
            public string BCCAddress { get; set; }
            public string SmtpServer { get; set; }
            public int Port { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
            public string DisplayName { get; set; }
        }

        #region Send work Submission
        public void SendworkSubmission(IList<string> lstTo, IList<string> lstCC, string strSubject, string strBody, bool isHtml, int? MailType)
        {
            try
            {
                EmailCredentialE objEmail_C = GetEmailCredential(MailType);
                string FromAddress = objEmail_C.FromAddress;
                // string BCCAddress = objEmail_C.BCCAddress;
                string SmtpServer = objEmail_C.SmtpServer;
                int Port = objEmail_C.Port;
                string Username = objEmail_C.Username;
                string Password = objEmail_C.Password;
                string DisplayName = objEmail_C.DisplayName;

                var mailMessage = new MailMessage { };
                mailMessage.From = new MailAddress(FromAddress, DisplayName);
                foreach (string strTo in lstTo)
                    mailMessage.To.Add(new MailAddress(strTo));
                //if (!string.IsNullOrEmpty(BCCAddress))
                //{
                //    mailMessage.Bcc.Add(new MailAddress(BCCAddress));
                //}
                try
                {
                    foreach (string strCC in lstCC)
                        mailMessage.CC.Add(new MailAddress(strCC));
                }
                catch { }
                mailMessage.Subject = strSubject;
                mailMessage.Body = strBody;
                mailMessage.IsBodyHtml = isHtml;

                if (Port != 0)
                {
                    var smtp = new SmtpClient(SmtpServer, Port) { };
                    smtp.UseDefaultCredentials = true;
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential(Username, Password);
                    smtp.Send(mailMessage);
                }
                else
                {
                    var smtp = new SmtpClient(SmtpServer, Port) { };
                    smtp.Credentials = new NetworkCredential(Username, Password);
                    smtp.Send(mailMessage);
                }
            }
            catch
            {

            }
        }

        public void SendworkSubmission(string strTo, List<string> strCC, string strSubject, string strBody, bool isHtml, int? MailType)
        {
            SendworkSubmission(new List<string> { strTo }, strCC, strSubject, strBody, isHtml, MailType);
        }


        #endregion
    }
}
