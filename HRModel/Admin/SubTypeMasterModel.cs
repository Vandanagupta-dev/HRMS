using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HR.CalibreWebSol
{
    public class SubTypeMasterModel
    {
       // public string SubTypesearch { get; set; }
        public int SubTypeId { get; set; }
        public string SubTypeName { get; set; }
        public int TypeId { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Ipaddress { get; set; }
        public List<SubTypeMasterData> SubTypeMasterlist { get; set; }
    }
    public class SubTypeMasterData
    {
        public int SubTypeId { get; set; }

        public string SubTypeName { get; set; }
        public string TypeName { get; set; }
        public int  CreateBy { get; set; }
        public int TypeId { get; set; }
        public DateTime CreateDate { get; set; }
        public string Ipaddress { get; set; }
    }
    }
