using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
   public class ChangeIntimeOuttimeModal
    {
        public string SearchDate { get; set; }
        public int? ID { get; set; }
        public String EmpName { get; set; }
        public string InTime { get; set; }
        public string InTime_HH { get; set; }
        public string InTime_MM { get; set; }
        public string InTime_TT { get; set; }
        public string WorkDate { get; set; }
        public string Old_InTime { get; set; }
        public string OutTime { get; set; }
        public string OutTime_HH { get; set; }
        public string OutTime_MM { get; set; }
        public string OutTime_TT { get; set; }
        public string Old_OutTime { get; set; }
        public string SearchRecord { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string IPAddress { get; set; }
        public List<ChangeIntimeOuttimeModalList> ChangeIntimeOuttimeModalDetails { get; set; }
    }
    public class ChangeIntimeOuttimeModalList
    {
        public int ID { get; set; }
        public String EmpName { get; set; }
        public String EmpCode { get; set; }
        public string LocationName { get; set; }
        public string WorkDate { get; set; }
        public string InTime { get; set; }
        public string InTime_HH { get; set; }
        public string InTime_MM { get; set; }
        public string InTime_TT { get; set; }
        public string OutTime { get; set; }
        public string OutTime_HH { get; set; }
        public string OutTime_MM { get; set; }
        public string OutTime_TT { get; set; }
        public int IsVisible { get; set; }
        public string InTimeCurrentLocation { get; set; }
        public string OutTimeCurrentLocation { get; set; }

    }
}
