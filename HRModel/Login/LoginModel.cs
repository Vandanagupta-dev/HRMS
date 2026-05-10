using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{

    public class LoginModel
    {
        [Required(ErrorMessage="Please Enter Login Id!")]
        public string Loginid { get; set; }        
        public string Password { get; set; }
        [Required(ErrorMessage = "Please Enter Password!")]
        public string UserOriginalPassword { get; set; }
        public string F_LoginId { get; set; }
        [Required(ErrorMessage = "Please Enter Employee Code")]
        public string F_EmpCode { get; set; }
        [Required(ErrorMessage = "Please Enter Mobile No")]
        public string F_MobileNo { get; set; }
        [Required(ErrorMessage = "Please Enter Email Id")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public string F_EmialId { get; set; }
        [Required(ErrorMessage = "Please Enter Unique Pin")]
        public string UniquePin { get; set; }
        public string UnLockCount { get; set; }

        public string UF_LoginId { get; set; }
        public string UF_MobileNo { get; set; }
        public string UF_EmialId { get; set; }
        public int EmpId { get; set; }
    }
    public class UserAuthenticationE
    {
        public int EmpId { get; set; }
        public string Password { get; set; }
        public string LoginId { get; set; }
        public string EmpCode { get; set; }
    }
    public partial class UserDetail_Entity
    {
        public int? UserID { get; set; }
        public int CompanyId { get; set; }
        public int UserType { get; set; }
        public string UserName { get; set; }
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string EmailID { get; set; }

        public int isAdmin { get; set; }
        public int isSubAdmin { get; set; }
        public int isReportingmgr { get; set; }
        public int isTestingL1 { get; set; }
        public int isTestingL2 { get; set; }
       

        public DateTime? BirthDate { get; set; }
        public string OfficialEmailId { get; set; }
        public string PersonalEmailId { get; set; }
        public string AlternateEmailId { get; set; }
        public int? IsActive { get; set; }
        public int? ReportingManager { get; set; }
        public string UserImage { get; set; }
        public int? Gender { get; set; }
        public string LoginID { get; set; }
        public string Password { get; set; }
        public int? UpdateBy { get; set; }
        public int? Title { get; set; }
        public string TitleDisplay { get; set; }
        public int? ProfileUpdated { get; set; }
        public int? DesigantionId { get; set; }
        public int? DepartmenId { get; set; }
        public string DepartmenName { get; set; }
        public string DesigantionName { get; set; }
        public string EmpCode { get; set; }
    }
    public class Role
    {
        public int? RoleId { get; set; }
        public string RoleName { get; set; }
        public string IpAddress { get; set; }
    }
    public class MenuList
    {
        public string DisplayName { get; set; }
        public int Level { get; set; }
        public int MenuId { get; set; }
        public int ParentId { get; set; }
        public string Url { get; set; }
        public int Visible { get; set; }
        public Nullable<int> SortOrder { get; set; }
    }
}
