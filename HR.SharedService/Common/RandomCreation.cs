using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace HR.SharedService
{
    public class RandomCreation
    {

        private static Random random = new Random();

        public static string AppLoginId(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());

        }
        public static string AppPassword()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[8];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            var finalString = new String(stringChars);
            return finalString;
        }

        public static string UserId(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());

        }

        public static string Password()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[8];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            var finalString = new String(stringChars);
            return finalString;
        }

        public static string Encrypt(string clearText)
        {
            string EncryptionKey = "MAKV2SPBNI99212";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }
        public static string Decrypt(string cipherText)
        {
            string EncryptionKey = "MAKV2SPBNI99212";
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        public static int DaysInMonth(int Month, int Year)
        {
            int Days = 0;
            if (Month == 2 && (Year % 4) != 0)
                Days = 28;
            else
                Days = 29;
            if (Month == 1 || Month == 3 || Month == 5 || Month == 7 || Month == 8 || Month == 10 || Month == 12)
                Days = 31;
            else if (Month == 4 || Month == 6 || Month == 9 || Month == 11)
                Days = 30;
            return Days;
        }
        public static string MonthName()
        {
            string MonthName = String.Format("{0:MMMM}", DateTime.Now);
            return MonthName;
        }
        public static string MonthName(int Month)
        {
            string MonthName = "";
            MonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(Month).ToString();
            return MonthName;
        }
        public static int GetCurrentYear()
        {
            int Year = 0;
            Year = DateTime.Now.Year;
            return Year;
        }
        public static int GetCurrentMonth()
        {
            int Month = 0;
            Month = DateTime.Now.Month;
            return Month;
        }
        public static DateTime GetCurrentDate()
        {
            DateTime Date = DateTime.Now;
            return Date;
        }
        public static int GetDay()
        {
            int Day = 0;
            Day = DateTime.Now.Day;
            return Day;
        }
        public static int ChnageNullableToInt(int? Value)
        {
            int Nid = Convert.ToInt32(Value);
            return Nid;
        }
        public static int ChnageStringToInt(string Value)
        {
            int N_Value = Convert.ToInt32(Value);
            return N_Value;
        }
        public static string ChnageIntToString(int Value)
        {
            string N_Value = Value.ToString();
            return N_Value;
        }
        public static string DateNullOrDate(DateTime? Value)
        {
            IFormatProvider culture = new CultureInfo("en-GB", true);
            string N_Value = Value == null ? null : Convert.ToDateTime(Value, culture).ToString("dd/MM/yyyy");
            return N_Value;
        }
        public static string GetDateInFormat(DateTime? Value)
        {
            IFormatProvider culture = new CultureInfo("en-GB", true);
            string N_Value = Convert.ToDateTime(Value, culture).ToString("dd/MM/yyyy");
            return N_Value;
        }
        public static string CreateFileLink(string Folder, string File)
        {
            string N_value = "";// PhysicalFilePath.ActualPathName + Folder + "/" + File;
            return N_value;
        }
        public static bool IsZero(int? Value)
        {
            if (Value == 0)
                return true;
            else
                return false;
        }
        public static bool IsNull(string Value)
        {
            if (Value == null)
                return true;
            else
                return false;
        }
        public static bool IsEqual(string Value1, string Value2)
        {
            if (Value1 == Value2)
                return true;
            else
                return false;
        }
        public static bool IsEqual(int? Value1, int? Value2)
        {
            if (Value1 == Value2)
                return true;
            else
                return false;
        }
        public static DateTime ChnageToDateTime(string Date)
        {
            IFormatProvider culture = new CultureInfo("en-GB", true);
            DateTime DateTime = Convert.ToDateTime(Date, culture);
            return DateTime;
        }
        public static int AddIt(int val1, int val2, int val3, int val4, int val5, int val6, int val7, int val8)
        {
            int result = val1 + val2 + val3 + val4 + val5 + val6 + val7 + val8;
            return result;
        }
        public static int AddIt(int val1, int val2, int val3, int val4, int val5, int val6, int val7)
        {
            int result = val1 + val2 + val3 + val4 + val5 + val6 + val7;
            return result;
        }
        public static int AddIt(int val1, int val2, int val3, int val4, int val5, int val6)
        {
            int result = val1 + val2 + val3 + val4 + val5 + val6;
            return result;
        }
        public static int AddIt(int val1, int val2, int val3, int val4, int val5)
        {
            int result = val1 + val2 + val3 + val4 + val5;
            return result;
        }
        public static int AddIt(int val1, int val2, int val3, int val4)
        {
            int result = val1 + val2 + val3 + val4;
            return result;
        }
        public static int AddIt(int val1, int val2, int val3)
        {
            int result = val1 + val2 + val3;
            return result;
        }
        public static int AddIt(int val1, int val2)
        {
            int result = val1 + val2;
            return result;
        }



    }
}
