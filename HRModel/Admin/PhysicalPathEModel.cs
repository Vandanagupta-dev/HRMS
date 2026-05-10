using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRModel.Admin
{
    public class PhysicalPathEModel
    {
        public int ID { get; set; }
        public string SearchPhysicalName { get; set; }
        public string PhysicalName { get; set; }
        public string PhysicalData { get; set; }      
        public int CreateBy { get; set; }
        public string IPAddress { get; set; }
        public string PhysicalPath { get; set; }
        public List<PhysicalPathEModelDetails> PhysicalPathList { get; set; }
    }
    public class PhysicalPathEModelDetails
    {
        public int ID { get; set; }
        public string PhysicalName { get; set; }
        public string PhysicalData { get; set; }      
    }
}