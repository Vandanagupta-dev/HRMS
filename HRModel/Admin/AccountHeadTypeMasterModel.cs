using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HR.CalibreWebSol
{
    public class AccountHeadTypeMasterModel
    {
        public int AccountHeadTypeId { get; set; }
        public string AccountHeadType { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int UpdateBy { get; set; }
        public int UpdateDate { get; set; }
        public string IpAddress { get; set; }
        public List<AccountHeadTypeData> AccountHeadTypeList { get; set; }

    }
    public class AccountHeadTypeData
    {
        public int AccountHeadTypeId { get; set; }
        public string AccountHeadType { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int UpdateBy { get; set; }
        public int UpdateDate { get; set; }
        public string IpAddress { get; set; }
    }
}