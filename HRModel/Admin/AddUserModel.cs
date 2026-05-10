using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel.Admin
{
    public class AddUserModel
    {
        public int ApprovedId { get; set; }
        public int EmpId { get; set; }
        public string SendMailP { get; set; }
        public string SendMailF { get; set; }
        public string SendMailP1 { get; set; }
        public string SendMailF1 { get; set; }
        public int? JobStatus { get; set; }
        public string AadhaarNo { get; set; }
        public int? UserStatus { get; set; }
        public int? OnRollId { get; set; }
        public int? UserIdSearch { get; set; }
        [Required(ErrorMessage = "Please Enter Name")]
        public string EmpName { get; set; }
        [Required(ErrorMessage = "Please Enter Email Id")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public string EmailId { get; set; }
        public int Designation { get; set; }
        public int Department { get; set; }
        public string LoginId { get; set; }
        public int Gender { get; set; }
        public string MobileNo { get; set; }
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public string OfficeMailId { get; set; }
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public string ParMailId { get; set; }
        public string DOJ { get; set; }
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string AsPerLatterJoiningDate { get; set; }

        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string DateOfBirth { get; set; }
        public int Title { get; set; }
        public int ReportingManager { get; set; }
        public int MaritalStatus { get; set; }
        public string AlternateMobileNo { get; set; }
        public int Experience { get; set; }
        public string CurrentAddress { get; set; }
        public string CurrentAddress1 { get; set; }
        public string CurrentAddress11 { get; set; }
        public string PermanentAddress { get; set; }
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string EffectiveDesignationDate { get; set; }
        public string UserImage { get; set; }
        public string ESIC_No { get; set; }
        public string UAN_NO { get; set; }
        public string PanNo { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string BankAddress { get; set; }
        public string IFSCcode { get; set; }
        public string MemberId { get; set; }


        //Partial Add
        public string P_Name { get; set; }
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public string P_Emial { get; set; }
        public int P_Department { get; set; }
        public int P_Designation { get; set; }
        public int P_ReportingManager { get; set; }

        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string P_DOJ { get; set; }
        public string P_ReportingTime { get; set; }
        public int P_WorkLocation { get; set; }
        public string Search { get; set; }
        public int EmpIdUpdate { get; set; }
        public int employeeStatus { get; set; }
        public int UserType { get; set; }
        public int RoleId { get; set; }
        public string UserTypeName { get; set; }
        public List<UserList> UserLists { get; set; }
        // Partial Other
        public string P_Name1 { get; set; }
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public int Title1 { get; set; }
        public string P_Emial1 { get; set; }
        public string P_Mobile1 { get; set; }
        public string P_landLine { get; set; }
        public string P_StdCode { get; set; }
        public int EmpIdUpdate1 { get; set; }
        public int CompanyId1 { get; set; }
        // Full Other
        public string P_Name11 { get; set; }
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public int Title11 { get; set; }
        public int CompanyId11 { get; set; }
        public string P_Emial11 { get; set; }
        public string P_Mobile11 { get; set; }
        public string P_landLine1 { get; set; }
        public string P_StdCode1 { get; set; }
        public string P_LoginId { get; set; }
        public int EmpIdUpdate2 { get; set; }

    }

    public class CompanylIstdrp
    {
        public string Value { get; set; }
        public string Text { get; set; }
    }
    public class UserList
    {
        public string AadhaarNo { get; set; }
        public int EmpId { get; set; }
        public string EmpCode { get; set; }
        public int Title { get; set; }
        public string EmpName { get; set; }
        public string BirthDate { get; set; }
        public int MaritalStatus { get; set; }
        public int Gender { get; set; }
        public string MobileNo { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public int IsActive { get; set; }
        public int CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string PersonalEmailId { get; set; }
        public string AlternateEmailId { get; set; }
        public int ReportingManager { get; set; }
        public string OfficialEmailId { get; set; }
        public string Status { get; set; }
        public string JoiningDate { get; set; }
        public string AsPerLatterJoiningDate { get; set; }
        public int Experience { get; set; }
        public string AlternateMobileNo { get; set; }
        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string EffectiveDesignationDate { get; set; }
        public string UserImage { get; set; }
        public string ESIC_No { get; set; }
        public string UAN_NO { get; set; }
        public string PanNo { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string BankAddress { get; set; }
        public string IFSCcode { get; set; }
        public string MemberId { get; set; }
        public int OnRoll { get; set; }
        public int InJob { get; set; }
        public string UserImageLoc { get; set; }
        public int UserType { get; set; }
        public string UserTypeName { get; set; }
        public string checkbox { get; set; }
        public string AStatus { get; set; }
    }
}
