using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.ProfileInfo
{
    public class EmpProfileModel
    {
        public int EmpId { get; set; }
        public int userType { get; set; }
        public int Status { get; set; }
        public string Search { get; set; }
        public int RestrictCommunication { get; set; }
        public List<EMpProfileList> EMpProfileLists { get; set; }
    }
    public class EMpProfileList
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string EmpCode { get; set; }
        public string JoiningDate { get; set; }
        public int userType { get; set; }
        public string userTypeName { get; set; }
        public Nullable<long> MobileNo { get; set; }
        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public Nullable<System.DateTime> RelievingDate { get; set; }
        public Nullable<int> RestrictCommunication { get; set; }
    }
    public class ProfileModel
    {
        public int EmpId { get; set; }
        public int userType { get; set; }
        public string AadhaarNo { get; set; }
        public string LoginId { get; set; }
        public string EmpCode { get; set; }
        public int Title { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public int ReportingManager { get; set; }
        public string DateOfBirth { get; set; }
        public int Gender { get; set; }
        [Required]
        public int Department { get; set; }
        [Required]
        public int Designation { get; set; }
        public string DesignationEffectDate { get; set; }
        public string DOJ { get; set; }
        public string AsPerLatterJoiningDate { get; set; }
        public string OfficeMailId { get; set; }
        public string CommunicationEmailId { get; set; }
        public string ParMailId { get; set; }
        public string AlterNateMailId { get; set; }
        public string MobileNo { get; set; }
        public string EmgConNo { get; set; }
        public string AltMobileNo { get; set; }
        public string StdCode { get; set; }
        public string TeleNo { get; set; }
        public string CurAddress { get; set; }
        public string PerAddress { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string IfscCode { get; set; }
        public string PAN { get; set; }
        public string BankAddress { get; set; }
        public string UANNo { get; set; }
        public string MemberId { get; set; }
        public string ESICNo { get; set; }
        [Required]
        public int Experience { get; set; }
        [Required]
        public int MaritalStatus { get; set; }
        [Required]
        public string HusbandName { get; set; }
        public string ProfilePic { get; set; }
        public string ProfilePicLoc { get; set; }
        public string UniquePin { get; set; }
        public Nullable<System.DateTime> RelievingDate { get; set; }
        public Nullable<System.DateTime> RelievingDateAsPerLetter { get; set; }
        public List<CuserBankList> CuserBankLists { get; set; }
        public List<CuserAddresList> CuserAddresLists { get; set; }
        public List<CuserOtherList> CuserOtherLists { get; set; }
        public List<CuserFamilyList> CuserFamilyLists { get; set; }
        public List<CuserEducationList> CuserEducationLists { get; set; }
        public List<CuserWorkExpList> CuserWorkExpLists { get; set; }


    }
    public class CuserBankList
    {
        
        public int Id { get; set; }
        public int EmpId { get; set; }
        public string BankName { get; set; }
        public string BankAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSCCode { get; set; }
        public string RefDocument { get; set; }
        public string ApprovedBy { get; set; }
        public string ApproveDate { get; set; }
        public string CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public string UpdateOn { get; set; }
        public string IpAddress { get; set; }
    }
    public class CuserAddresList
    {

        public int Id { get; set; }
        public int EmpId { get; set; }
        public string AddressType { get; set; }
        public string Address { get; set; }
        public string RefDocument { get; set; }
        public string ApprovedBy { get; set; }
        public string ApproveDate { get; set; }
        public string CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public string UpdateOn { get; set; }
        public string IpAddress { get; set; }
    }
    public class CuserOtherList
    {

        public int Id { get; set; }
        public int EmpId { get; set; }
        public int DetailTypeId { get; set; }
        public string DetailTypeName { get; set; }
        public string DetailType { get; set; }
        public string ContactName { get; set; }
        public string RefDocument { get; set; }
        public string ApprovedBy { get; set; }
        public string ApproveDate { get; set; }
        public string CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public string UpdateOn { get; set; }
        public string IpAddress { get; set; }
    }
    public class CuserFamilyList
    {

        public int FamilyId { get; set; }
        public int EmpId { get; set; }
        public string Relation { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string AdharNo { get; set; }
        public string CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public string UpdateOn { get; set; }
        public string IpAddress { get; set; }
    }
    public class CuserEducationList
    {

        public int EDId { get; set; }
        public int EmpId { get; set; }
        public int EducationType { get; set; }
        public string EducationTypeName { get; set; }
        public int Qualification { get; set; }
        public string QualificationName { get; set; }
        public string Stream { get; set; }
        public string Marks { get; set; }
        public int PassingYear { get; set; }
        public string Document { get; set; }
        public string InstituteName { get; set; }
        public string FullMarks { get; set; }
        public string CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public string UpdateOn { get; set; }
        public string IpAddress { get; set; }
    }
    public class CuserWorkExpList
    {

        public int EmploymentId { get; set; }
        public int EmpId { get; set; }

        public string CompanyName { get; set; }

        public string Designation { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyContactNo { get; set; }
        public string Comments { get; set; }
        public string ReasonToLeave { get; set; }
        public string AnnualCTC { get; set; }
        public string GrossMonthlySalary { get; set; }
        public string NetMonthlySalary { get; set; }
        public string ExprienceLatter { get; set; }
        public string OfferLater { get; set; }
        public string LastMonthSalarySlip { get; set; }
        public string ReleavingLatter { get; set; }

        public string NoDocReason { get; set; }
        public string ApprovedBy { get; set; }
        public string ApproveDate { get; set; }
        public string Duration { get; set; }
        public string CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public string UpdateOn { get; set; }
        public string IpAddress { get; set; }
    }
}
