using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HR.CalibreWebSol
{
    public class TypeMasterModel
    {



        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Ipaddress { get; set; }
        public List<TypeMasterData> TypeMasterlists { get; set; }
    }
        public class TypeMasterData
    {
            public int TypeId { get; set; }
            public string TypeName { get; set; }
            public string CreateBy { get; set; }
            public DateTime CreateDate { get; set; }
            public string Ipaddress { get; set; }

        }
    }
