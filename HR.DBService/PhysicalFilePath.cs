using HR.DataBase;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HR.DBService
{
    public class PhysicalFilePath
    {
        public class PhysicalPathE
        {
            public string PhysicalName { get; set; }
            public string PhysicalData { get; set; }
        }
        public static List<PhysicalPathE> GetPhysicalPathDataList()
        {
            List<PhysicalPathE> obj = new List<PhysicalPathE>();
            using (var ctx = new HRDataEntities())
            {
                obj = (from s in ctx.Database.SqlQuery<PhysicalPathE>("SP_User_GetPhysicalPathData").ToList()
                       select new PhysicalPathE
                       {
                           PhysicalName = s.PhysicalName,
                           PhysicalData = (s.PhysicalData == "" ? "" : PhysicalFilePath.DecryptData(s.PhysicalData))
                       }).ToList();
            }
            return obj;
        }
        public static string GetPhysicalPathData(string PhysicalName)
        {
            string PhysicalData = "";
            List<PhysicalPathE> obj = new List<PhysicalPathE>();
            obj = GetPhysicalPathDataList();
            var DataExists = obj.Where(x => x.PhysicalName == PhysicalName).FirstOrDefault();
            if (DataExists != null)
                PhysicalData = DataExists.PhysicalData;
            return PhysicalData;
        }
        #region Encryption/decryption
        private const string ENCRYPTION_KEY = "key";
        private readonly static byte[] SALT = Encoding.ASCII.GetBytes(ENCRYPTION_KEY.Length.ToString());

        public static string EncryptData(string inputText)
        {
            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            byte[] plainText = Encoding.Unicode.GetBytes(inputText);
            PasswordDeriveBytes SecretKey = new PasswordDeriveBytes(ENCRYPTION_KEY, SALT);

            using (ICryptoTransform encryptor = rijndaelCipher.CreateEncryptor(SecretKey.GetBytes(32), SecretKey.GetBytes(16)))
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(plainText, 0, plainText.Length);
                        cryptoStream.FlushFinalBlock();
                        return Convert.ToBase64String(memoryStream.ToArray());
                    }
                }
            }
        }
        public static string DecryptData(string inputText)
        {
            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            byte[] encryptedData = Convert.FromBase64String(inputText);
            PasswordDeriveBytes secretKey = new PasswordDeriveBytes(ENCRYPTION_KEY, SALT);

            using (ICryptoTransform decryptor = rijndaelCipher.CreateDecryptor(secretKey.GetBytes(32), secretKey.GetBytes(16)))
            {
                using (MemoryStream memoryStream = new MemoryStream(encryptedData))
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        byte[] plainText = new byte[encryptedData.Length];
                        int decryptedCount = cryptoStream.Read(plainText, 0, plainText.Length);
                        return Encoding.Unicode.GetString(plainText, 0, decryptedCount);
                    }
                }
            }
        }
        #endregion
        #region New
        public static string PathImageName { get { return GetPhysicalPathData("PathImageName"); } }
        public static string PathName { get { return GetPhysicalPathData("PathName"); } }
        public static string OneDrive_HR { get { return GetPhysicalPathData("OneDrive_HR"); } }
        public static string ActualPathName { get { return GetPhysicalPathData("ActualPathName"); } }
        public static string Folder_ProfileImage { get { return GetPhysicalPathData("Folder_ProfileImage"); } }
        public static string Folder_DailyTaskDocument { get { return GetPhysicalPathData("Folder_DailyTaskDocument"); } }
        public static string Folder_Education { get { return GetPhysicalPathData("Folder_Education"); } }
        public static string Folder_EmpExperience { get { return GetPhysicalPathData("Folder_EmpExperience"); } }
        public static string Folder_EmploymentService { get { return GetPhysicalPathData("Folder_EmploymentService"); } }
        public static string Folder_Bank { get { return GetPhysicalPathData("Folder_Bank"); } }
        public static string Folder_Address { get { return GetPhysicalPathData("Folder_Address"); } }
        public static string Folder_OtherDoc { get { return GetPhysicalPathData("Folder_OtherDoc"); } }
        public static string Folder_PD { get { return GetPhysicalPathData("Folder_PD"); } }
        public static string Folder_APK { get { return GetPhysicalPathData("Folder_APK"); } }
        public static string Folder_Project { get { return GetPhysicalPathData("Folder_Project"); } }
        public static string PackageName { get { return GetPhysicalPathData("PackageName"); } }
        public static string AuthenticationKey { get { return GetPhysicalPathData("AuthenticationKey"); } }
        public static string SenderId { get { return GetPhysicalPathData("SenderId"); } }
        public static string GoogleApiKey { get { return GetPhysicalPathData("GoogleApiKey"); } }
        public static string Folder_Ticket { get { return GetPhysicalPathData("Folder_Ticket"); } }
        public static string Link_UpdationStatus { get { return GetPhysicalPathData("Link_UpdationStatus"); } }
        public static string Folder_Delete { get { return GetPhysicalPathData("Folder_Delete"); } }
        public static string Folder_Orderbook { get { return GetPhysicalPathData("Folder_Orderbook"); } }
        public static string Folder_ProjectDocument { get { return GetPhysicalPathData("Folder_ProjectDocument"); } }
        public static string Folder_SalarySlip { get { return GetPhysicalPathData("Folder_SalarySlip"); } }
        public static string Sql_Query_TokenId { get { return GetPhysicalPathData("Sql_Query_TokenId"); } }

        public static string SMSTemplate { get { return GetPhysicalPathData("SMSTemplate"); } }
        #endregion
        #region Old
        //public const string PathImageName = @"D:\HostingSpaces\Calibre Websol\my.calibrewebsol.com\\wwwroot\";
        //public const string PathName = @"D:\CHANDAN\Working Code on 25-10-2018\HR.CalibreWebSol\HR.CalibreWebSol\Upload\";
        //public const string ActualPathName = "http://localhost:58892/Upload/";
        //public const string Folder_ProfileImage = "ProfileImage";
        //public const string Folder_DailyTaskDocument = "DailyTaskDocument";
        //public const string Folder_Education = "Education";
        //public const string Folder_EmpExperience = "EmpExperience";
        //public const string Folder_EmploymentService = "EmploymentService";
        //public const string Folder_Bank = "Bank";
        //public const string Folder_Address = "Address";
        //public const string Folder_OtherDoc = "OtherDoc";
        //public const string Folder_PD = "PersonalDocument";
        //public const string Folder_APK = "APK";
        //public const string Folder_Project = "Project";
        //public const string PackageName = "com.hrbysat";
        //public const string AuthenticationKey = "AIzaSyD2jD3e8R0I0JEF2RN45y-pSSew6zNCIMc";
        //public const string SenderId = "887402697366";
        #endregion

        public static string Folder_Worksubmission { get { return GetPhysicalPathData("Folder_Worksubmission"); } }
    }
}
