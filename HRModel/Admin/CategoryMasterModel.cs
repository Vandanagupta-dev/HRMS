using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HR.CalibreWebSol
{
    public class CategoryMasterModel
    {


        public string CategoryName { get; set; }
        public int CategoryId { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Ipaddress { get; set; }



        public List<CategoryMasterData> CategoryMasterlists { get; set; }
    }
        public class CategoryMasterData
    {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
            public string CreateBy { get; set; }
            public DateTime CreateDate { get; set; }
            public string Ipaddress { get; set; }




           
        
    }

    }
