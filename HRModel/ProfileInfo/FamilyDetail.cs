using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class FamilyDetail
    {
        public int EmpId { get; set; }
        public int UEmpId { get; set; }
        public int LTId { get; set; }
        public string Search { get; set; }
        [Required]
        public int FamilyDDId { get; set; }
        public int FamilyId { get; set; }
        public string FamilyMemberName { get; set; }
        public string FamilyMemberMobile { get; set; }
        public string FamilyMemberAdhar { get; set; }
        public List<FamilyData> FamilyDetailList { get; set; }
    }
    public class FamilyData
    {
        public int FamilyId { get; set; }
        public Nullable<int> EmpId { get; set; }
        public string Relation { get; set; }
        public string FamilyName { get; set; }
        public string MobileNo { get; set; }
        public string AdharNo { get; set; }



    }
}
