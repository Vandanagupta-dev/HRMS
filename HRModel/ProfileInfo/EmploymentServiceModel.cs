using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class EmploymentServiceModel
    {
        public int Update_EmployementId { get; set; }
        public int EmploymentId { get; set; }
        public string Search { get; set; }
        public int RoleId { get; set; }
        public int EmpId { get; set; }
        public int UEmpId { get; set; }
        public int AEmpId { get; set; }
        public string CompanyName { get; set; }
        public string Designation { get; set; }
        [Required(ErrorMessage = "Please Enter From Date")]
        // [DateRange("01/01/1995")]
        public string FromDate { get; set; }
        public string ReasonToLeave { get; set; }
        public string AnnualCTC { get; set; }
        public string GrossMonthlySalary { get; set; }
        public string NetMonthlySalary { get; set; }
        [Required(ErrorMessage = "Please Enter To Date")]
        public string ToDate { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyContactNo { get; set; }
        public string Document { get; set; }
        public string Comments { get; set; }
        [Required]
        public string ReasonForNoDoc { get; set; }
        [Required]
        public string OfferLater { get; set; }
        [Required]
        public string ExprienceLatter { get; set; }
        [Required]
        public string SalarySlip { get; set; }
        [Required]
        public string ReleavingLatter { get; set; }
        [Required(ErrorMessage = "Choose Any one")]
        public string DocCheck { get; set; }
        public List<EmploymentData> EmploymentList { get; set; }

    }

    public class EmploymentData
    {
        public string DocumentLocation { get; set; }
        public string EmpName { get; set; }
        public int EmpId { get; set; }
        public int EmploymentId { get; set; }
        public string CompanyName { get; set; }
        public string Designation { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyContactNo { get; set; }
        public string OfferLater { get; set; }
        public string ExprienceLatter { get; set; }
        public string LastMonthSalarySlip { get; set; }
        public string ReleavingLatter { get; set; }
        public string NoDocReason { get; set; }
        public string Comments { get; set; }
        public string ReasonToLeave { get; set; }
        public string AnnualCTC { get; set; }
        public string GrossMonthlySalary { get; set; }
        public string NetMonthlySalary { get; set; }
        public string OfferLaterLoc { get; set; }
        public string ExprienceLatterLoc { get; set; }
        public string LastMonthSalarySlipLoc { get; set; }
        public string ReleavingLatterLoc { get; set; }
        public string Duration { get; set; }
    }

}
