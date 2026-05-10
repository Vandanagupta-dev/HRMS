using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.SharedService
{
    public class CommonServices
    {
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        public DateTime getIndianStandardTime()
        {
            DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE);
            return indianTime;
        }

        public static DateTime getIndianStandardTimeinStatic()
        {
            DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE);
            return indianTime;
        }


        public static string getFormatedDatetime(DateTime datetime, bool isRequiredSeconds = false)
        {
            if (isRequiredSeconds)
            {
                return String.Format("{0:F}", datetime);
            }
            else
            {
                return String.Format("{0:dddd, MMMM d, yyyy}", datetime);
            }
        }


        public static string getFormatedDatetime(DateTime? datetime, bool isRequiredSeconds = false)
        {
            if (isRequiredSeconds)
            {
                return String.Format("{0:F}", datetime);
            }
            else
            {
                return String.Format("{0:dddd, MMMM d, yyyy}", datetime);
            }
        }

    }
}
