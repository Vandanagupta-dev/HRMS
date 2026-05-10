using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.SharedService
{
    public class CommonMessage
    {
        public const string NoRoleFound = "No privileges found for the selected user";
        public const string InvalidLoginId = "Invalid Login Id";
        public const string InvalidPassword = "Invalid Password";
        public const string InvalidLoginPassword = "Your login id & password is incorrect. Please try again with correct login id & password.";
        public const string LockAccount= "Your account is locked, please use Unlock Account or Forgot Password";

        public const string Save = "Saved Successfully.";
        public const string Approved = "Detail has been Approved Successfully.";
        public const string Update = "Updated Successfully.";
        public const string Delete = "Delete Successfully.";
        public const string Catchmsg = "Something Went Wrong, Please Try Again.";
        public const string AlredyExist = "Record already exist.";

        public const string UpdateOuttime = "Out time has been updated successfully.";
        public const string TryCatchMsg = "Somthing went wrong! please try again.";
        public const string HolidayExist = "Holiday already exist for this date.";
        public const string Deleted = "Deleted succeessfully";

        public const string AddCompany = "Company Detail has been added successfully.";
        public const string UpdateCompany = "Company Detail has been updated successfully.";
        public const string AddressCompany = "Company Address Detail has been added successfully.";
        public const string UpdateAddCompany = "Company Address Detail has been updated successfully.";
        public const string StatusCompany = "Company status has been changed successfully.";

    }
}
