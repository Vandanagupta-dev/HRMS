using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class LegerGroupVM
    {
        public int LedgerGroupId_Pk { get; set; }
        public string LedgerGroupName { get; set; }
        public int? UpdateBy { get; set; }
    }
    public class ExpensesHeadVM
    {
        public int LedgerId_Pk { get; set; }
        public int? LedgerGroupId_Fk { get; set; }
	
		public string LedgerName { get; set; }
        public int? UpdateBy { get; set; }


		public string LedgerGroupName { get; set; } 
													
		public List<LegerGroupVM> LedgerGroupList { get; set; }
	}


}