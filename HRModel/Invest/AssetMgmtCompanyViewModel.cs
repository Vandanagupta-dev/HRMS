
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class AssetMgmtCompanyViewModel
    {
        public int? AssetMgmtCompId_Pk { get; set; }

        [Required]
        public string AssetMgmtCompName { get; set; }
        public string AssetMgmtCompAdd { get; set; }
        public string AssetMgmtCompEmailId1 { get; set; }
        public string AssetMgmtCompEmailId2 { get; set; }
        public string AssetMgmtCompContact { get; set; }
        public string AssetMgmtCompContactMobile { get; set; }
        public string Comment { get; set; }

        public List<AssetMgmtCompanyViewModel> CompanyList { get; set; }
        public string SearchName { get; set; }
    }


}