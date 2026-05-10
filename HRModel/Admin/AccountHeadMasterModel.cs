using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HR.CalibreWebSol
{
    public class AccountHeadMasterModel
    {

        public int AccountHeadId { get; set; }
        public string AccountHeadType { get; set; }
        public string AccountHead { get; set; }
        public int CreateBy { get; set; }
        public DateTime  CreateDate { get; set; }
        public int UpdateBy { get; set; }
        public int UpdateDate { get; set; }
        public string  IpAddress{ get; set; }
        public int AccountHeadTypeId { get; set; }
        public List<AccountHeadMasterData> AccountHeadMasterList { get; set; }
    }
    public class AccountHeadMasterData
    {
        public int AccountHeadId { get; set; }
        public string AccountHead { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int UpdateBy { get; set; }
        public int UpdateDate { get; set; }
        public string IpAddress { get; set; }
        public int AccountHeadTypeId { get; set; }
        public string AccountHeadType { get; set; }
    }
}