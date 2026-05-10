using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace HR.CalibreWebSol
{
    public class PeriodMasterModel
    {

        public int   ID { get; set; }
      //[DataType(DataType.Date)]
    //DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public string PeriodFrom  { get; set; }
    //  [DataType(DataType.Date)]
     // [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public string PeriodTo { get; set; }
       
        public string MonthYear { get; set; }
         public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string IPAddress { get; set; }
        public int  Isedit { get; set; }
        public List<PeriodMasterData> PeriodMasterlists { get; set; }
    }
    public class PeriodMasterData
    {
        public int ID { get; set; }
     // [DataType(DataType.Date)]
      //[DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public string PeriodFrom { get; set; }
       //DataType(DataType.Date)]
      //[DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public string PeriodTo { get; set; }
        
        public string MonthYear { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int Isedit { get; set; }
        public string IPAddress { get; set; }
    }
}