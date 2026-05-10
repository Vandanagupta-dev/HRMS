using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class CompanyModel
    {
        public string Search { get; set; }
        public string CompanyNameSearch { get; set; }
        public int CompanyStatus { get; set; }
        public int Id { get; set; }
        public int UId { get; set; }
        public int isAdmin { get; set; }
        public Nullable<int> Title { get; set; }
        public string CompanyName { get; set; }
        public string MobileNo { get; set; }
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public string AlternateEmailId { get; set; }
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public string OfficialEmailId { get; set; }
        public string CompanyAddress { get; set; }
        public string GSTNo { get; set; }
        public string PAN { get; set; }
        public int ComType { get; set; }
        public int AUId { get; set; }
        public int ACId { get; set; }
        public int StateId { get; set; }
        public string CompanyAddress1 { get; set; }
        public string GSTNo1 { get; set; }
        public string PAN1 { get; set; }
        public string MobileNo1 { get; set; }
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public string OfficialEmailId1 { get; set; }
        public List<CompanyDetailList> GetCompanyDetails { get; set; }
        public int? SateOfSupplyId { get; set; }
        public string SateOfSupply { get; set; }

        public string BankName { get; set; }
        public string BankAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSCCode { get; set; }
        public int IsDefault { get; set; }
    }
    public class CompanyDetailList
    {
        public int Id { get; set; }
        public Nullable<int> Title { get; set; }
        public string TitleName { get; set; }
        public string CompanyName { get; set; }
        public string MobileNo { get; set; }
        public string AlternateEmailId { get; set; }
        public string OfficialEmailId { get; set; }
        public string CompanyAddress { get; set; }
        public string GSTNo { get; set; }
        public string PAN { get; set; }
        public Nullable<int> ComType { get; set; }
        public string ComTypeName { get; set; }
        public string ApprovedDate { get; set; }
        public string ApprovedBy { get; set; }
        public Nullable<int> IsActive { get; set; }
        public string CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string IpAddress { get; set; }
        public int? SateOfSupplyId { get; set; }
        public string SateOfSupply { get; set; }
    }
    public class CompanyAddressDetail
    {
        public int AUId { get; set; }
        public int CUId { get; set; }
        public string MobileNo { get; set; }
        public string StateName { get; set; }
        public int StateId { get; set; }
        public string OfficialEmailId { get; set; }
        public string CompanyAddress { get; set; }
        public string GSTNo { get; set; }
        public string PAN { get; set; }
        public string SateOfSupply { get; set; }
        public int? SateOfSupplyId { get; set; }
    }
    public class CompanyBankDetail
    {
        public int AUId { get; set; }
        public int? CUId { get; set; }
        public string BankName { get; set; }
        public string BankAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSCCode { get; set; }
        public int? IsDefault { get; set; }
    }
}
