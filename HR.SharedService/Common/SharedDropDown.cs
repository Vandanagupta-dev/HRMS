using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
namespace HR.SharedService
{
    public class SharedDropDown
    {
        public static IList<SelectListItem> GetFinancialMonthWithZero()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "--All--", Value = "0" });
            _result.Add(new SelectListItem { Text = "April", Value = "4" });
            _result.Add(new SelectListItem { Text = "May", Value = "5" });
            _result.Add(new SelectListItem { Text = "June", Value = "6" });
            _result.Add(new SelectListItem { Text = "July", Value = "7" });
            _result.Add(new SelectListItem { Text = "August", Value = "8" });
            _result.Add(new SelectListItem { Text = "September", Value = "9" });
            _result.Add(new SelectListItem { Text = "October", Value = "10" });
            _result.Add(new SelectListItem { Text = "November", Value = "11" });
            _result.Add(new SelectListItem { Text = "December", Value = "12" });
            _result.Add(new SelectListItem { Text = "January", Value = "1" });
            _result.Add(new SelectListItem { Text = "Febuary", Value = "2" });
            _result.Add(new SelectListItem { Text = "March", Value = "3" });
            return _result;
        }
        public static IList<SelectListItem> GetGSTExcelReport_Heading()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Supplier Name", Value = "0" });
            _result.Add(new SelectListItem { Text = "GSTIN", Value = "1" });
            _result.Add(new SelectListItem { Text = "Get in period", Value = "2" });
            _result.Add(new SelectListItem { Text = "Reconcile in period", Value = "3" });
            _result.Add(new SelectListItem { Text = "Invoice No", Value = "4" });
            _result.Add(new SelectListItem { Text = "State", Value = "5" });
            _result.Add(new SelectListItem { Text = "POS", Value = "6" });
            _result.Add(new SelectListItem { Text = "Invoice Date", Value = "7" });
            _result.Add(new SelectListItem { Text = "Invoice Value", Value = "8" });
            _result.Add(new SelectListItem { Text = "Taxable Value", Value = "9" });
            _result.Add(new SelectListItem { Text = "IGST", Value = "10" });
            _result.Add(new SelectListItem { Text = "CGST", Value = "11" });
            _result.Add(new SelectListItem { Text = "SGST", Value = "12" });
            _result.Add(new SelectListItem { Text = "CESS", Value = "13" });
            _result.Add(new SelectListItem { Text = "CFS", Value = "14" });
            _result.Add(new SelectListItem { Text = "RC", Value = "15" });
            _result.Add(new SelectListItem { Text = "Remark/Matching Criteria", Value = "16" });
            return _result;
            
        }
        public static IList<SelectListItem> GetRepositoryStatus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Accepted", Value = "Yes" });
            _result.Add(new SelectListItem { Text = "Reject", Value = "Reject" });
            return _result;
        }
        public static IList<SelectListItem> GetAppStatus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Pending", Value = "Pending" });
            return _result;
        }
        public static IList<SelectListItem> GetGSTRYear()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            int currentYear = System.DateTime.Today.Year;
            int Nextyear = currentYear + 4;
            for (int i = 2014; i < Nextyear; i++)
            {
                string Values = i.ToString();
                string texts = i.ToString() + "-" + (i + 1).ToString();
                _result.Add(new SelectListItem { Text = texts, Value = Values });
            }
            return _result;
        }

        #region Leave
        public static IList<SelectListItem> GetInTimeTyoe()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
        _result.Add(new SelectListItem { Text = "System", Value = "1" });
            _result.Add(new SelectListItem { Text = "Manually", Value = "2" });
            return _result;
        }

        public static IList<SelectListItem> GetLeaveFor()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Full Day", Value = "1" });
            _result.Add(new SelectListItem { Text = "First Half Day", Value = "2" });
            _result.Add(new SelectListItem { Text = "Second Half Day", Value = "3" });
            return _result;
        }
        public static IList<SelectListItem> GetLeaveType()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Emergency Leave", Value = "1" });
            _result.Add(new SelectListItem { Text = "Casual Leave", Value = "2" });
            _result.Add(new SelectListItem { Text = "Medical Leave", Value = "3" });
            _result.Add(new SelectListItem { Text = "Personal Leave", Value = "4" });
            _result.Add(new SelectListItem { Text = "LWP", Value = "5" });
            // By Pankaj Sharma 0n 11/5/2024
            //_result.Add(new SelectListItem { Text = "Saturday", Value = "6" });
            return _result;
        }
        public static IList<SelectListItem> GetMonth()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "January", Value = "1" });
            _result.Add(new SelectListItem { Text = "Febuary", Value = "2" });
            _result.Add(new SelectListItem { Text = "March", Value = "3" });
            _result.Add(new SelectListItem { Text = "April", Value = "4" });
            _result.Add(new SelectListItem { Text = "May", Value = "5" });
            _result.Add(new SelectListItem { Text = "June", Value = "6" });
            _result.Add(new SelectListItem { Text = "July", Value = "7" });
            _result.Add(new SelectListItem { Text = "August", Value = "8" });
            _result.Add(new SelectListItem { Text = "September", Value = "9" });
            _result.Add(new SelectListItem { Text = "October", Value = "10" });
            _result.Add(new SelectListItem { Text = "November", Value = "11" });
            _result.Add(new SelectListItem { Text = "December", Value = "12" });
            return _result;
        }
        public static IList<SelectListItem> GetYearNew()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            int currentYear = System.DateTime.Today.Year;
            int StartYear = 2018;
            
            for (int i = StartYear; i < currentYear+1; i++)
            {
                string Values = i.ToString();
                string texts = i.ToString() + "-" + (i + 1).ToString();
                _result.Add(new SelectListItem { Text = Values, Value = Values });
            }
            return _result;
        }
        public static IList<SelectListItem> GetYear()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "2012", Value = "2012" });
            _result.Add(new SelectListItem { Text = "2013", Value = "2013" });
            _result.Add(new SelectListItem { Text = "2014", Value = "2014" });
            _result.Add(new SelectListItem { Text = "2015", Value = "2015" });
            _result.Add(new SelectListItem { Text = "2016", Value = "2016" });
            _result.Add(new SelectListItem { Text = "2017", Value = "2017" });
            _result.Add(new SelectListItem { Text = "2018", Value = "2018" });
            _result.Add(new SelectListItem { Text = "2019", Value = "2019" });
            _result.Add(new SelectListItem { Text = "2020", Value = "2020" });
            _result.Add(new SelectListItem { Text = "2021", Value = "2021" });
            _result.Add(new SelectListItem { Text = "2022", Value = "2022" });
            _result.Add(new SelectListItem { Text = "2023", Value = "2023" });
            _result.Add(new SelectListItem { Text = "2024", Value = "2024" });
            _result.Add(new SelectListItem { Text = "2025", Value = "2025" });
            _result.Add(new SelectListItem { Text = "2026", Value = "2026" });
            _result.Add(new SelectListItem { Text = "2027", Value = "2027" });
            _result.Add(new SelectListItem { Text = "2028", Value = "2028" });
            _result.Add(new SelectListItem { Text = "2029", Value = "2029" });
            _result.Add(new SelectListItem { Text = "2030", Value = "2030" });
            return _result;
        }
        public static IList<SelectListItem> GetLeaveApproveDD()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "No Action", Value = "1" });
            _result.Add(new SelectListItem { Text = "Approve", Value = "2" });
            _result.Add(new SelectListItem { Text = "Reject", Value = "4" });
            return _result;
        }
        #endregion
        #region User Title
        public enum TitleServices
        {
            Mr = 1,
            Ms = 2,
            Mrs = 3,
            Other = 4,
        }
        public enum VTitleServices
        {
            Ms = 1,
            
        }

        public class MyTitleName
        {
            public static string getMyTitleName(int roleId)
            {
                switch (roleId)
                {
                    case (int)TitleServices.Mr:
                        return "Mr.";
                    case (int)TitleServices.Ms:
                        return "Ms.";
                    case (int)TitleServices.Mrs:
                        return "Mrs.";
                    case (int)TitleServices.Other:
                        return "Other";
                    default:
                        return string.Empty;
                }
            }
            public static string getVTitleName(int roleId)
            {
                switch (roleId)
                {
                    case (int)VTitleServices.Ms:
                        return "M/s";
                    default:
                        return string.Empty;
                }
            }
        }
        public static IList<SelectListItem> GetTitle()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Mr.", Value = "1" });
            _result.Add(new SelectListItem { Text = "Ms.", Value = "2" });
            _result.Add(new SelectListItem { Text = "Mrs.", Value = "3" });
            return _result;
        }
        public static IList<SelectListItem> GetTitle1()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "M/s", Value = "1" });
            return _result;
        }

        #endregion
        #region  Marital Status
        public static IList<SelectListItem> GetMaritalStatus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Single", Value = "1" });
            _result.Add(new SelectListItem { Text = "Married", Value = "2" });
            return _result;
        }
        #endregion
        #region gender
        public static IList<SelectListItem> GetGender()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Male", Value = "1" });
            _result.Add(new SelectListItem { Text = "Female", Value = "2" });
            return _result;
        }
        #endregion
        #region Yes / No
        public static IList<SelectListItem> GetYESNO()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Yes", Value = "1" });
            _result.Add(new SelectListItem { Text = "No", Value = "0" });
            return _result;
        }
        public static IList<SelectListItem> GetYESNO2()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "All", Value = "-1" });
            _result.Add(new SelectListItem { Text = "Yes", Value = "1" });
            _result.Add(new SelectListItem { Text = "No", Value = "0" });
            return _result;
        }
        #endregion

        #region Enable / Disable
        public static IList<SelectListItem> GetEnable()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Enable", Value = "1" });
            _result.Add(new SelectListItem { Text = "Disable", Value = "0" });
            return _result;
        }
        #endregion

        #region Job Status
        public static IList<SelectListItem> GetJobStatus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "In Job", Value = "1" });
            _result.Add(new SelectListItem { Text = "Left Job", Value = "0" });
            return _result;
        }
        #endregion
        public static IList<SelectListItem> GetStatusForAttendance()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Half Day", Value = "Half Day" });
            _result.Add(new SelectListItem { Text = "Full Day", Value = "Full Day" });
            _result.Add(new SelectListItem { Text = "Leave", Value = "Leave" });
            _result.Add(new SelectListItem { Text = "Holiday", Value = "Holiday" });
            _result.Add(new SelectListItem { Text = "Absent", Value = "Absent" });
            return _result;
        }

        public static IList<SelectListItem> GetInTimeType()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "System", Value = "1" });
            _result.Add(new SelectListItem { Text = "Manually", Value = "2" });
            return _result;
        }
        public static IList<SelectListItem> GetApprovalType()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "--Select--", Value = "0",Selected=true });
            _result.Add(new SelectListItem { Text = "Approved", Value = "1" });
            _result.Add(new SelectListItem { Text = "Pending", Value = "2" });
            return _result;
        }
        public static IList<SelectListItem> GetAStatus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Updated", Value = "1" });
            _result.Add(new SelectListItem { Text = "Not Updated", Value = "2" });
            return _result;
        }

        public static IList<SelectListItem> GetActiveInactive()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Active", Value = "1" });
            _result.Add(new SelectListItem { Text = "In Active", Value = "0" });
            return _result;
        }
        public static IList<SelectListItem> GetStatusDD()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Full Day", Value = "Full Day" });
            _result.Add(new SelectListItem { Text = "Half Day", Value = "Half Day" });
            _result.Add(new SelectListItem { Text = "Leave", Value = "Leave" });
            return _result;
        }
        #region Attendance report type
        public static IList<SelectListItem> AttendanceReportType()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "--Select--", Value = "0", Selected = true });
            _result.Add(new SelectListItem { Text = "Previous date", Value = "1" });
            _result.Add(new SelectListItem { Text = "Current Date", Value = "2" });
            _result.Add(new SelectListItem { Text = "Last 7 days", Value = "3" });
            _result.Add(new SelectListItem { Text = "Last Month", Value = "4" });
            _result.Add(new SelectListItem { Text = "Custom Date", Value = "5" });
            return _result;
        }
        #endregion
        #region Attendance Status
        public static IList<SelectListItem> GetStatusRM()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Half Day", Value = "Half Day" });
            _result.Add(new SelectListItem { Text = "Full Day", Value = "Full Day" });
            _result.Add(new SelectListItem { Text = "Leave", Value = "Leave" });
            _result.Add(new SelectListItem { Text = "Holiday", Value = "Holiday" });
            _result.Add(new SelectListItem { Text = "Absent", Value = "Absent" });

            return _result;
        }
        public static IList<SelectListItem> GetHours()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            for (int x = 1; x <= 12; x++)
            {
                _result.Add(new SelectListItem { Text = x.ToString(), Value = x.ToString() });
            }
            return _result;
        }
        public static IList<SelectListItem> GetMinutes()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            for (int x = 0; x < 60; x++)
            {
                string Text1 = (x.ToString().Length == 1 ? "0" + x.ToString() : x.ToString());
                string Value1 = (x.ToString().Length == 1 ? "0" + x.ToString() : x.ToString());
                _result.Add(new SelectListItem { Text = Text1, Value = Value1 });
            }
            return _result;
        }
        public static IList<SelectListItem> GetAMPM()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "AM", Value = "AM" });
            _result.Add(new SelectListItem { Text = "PM", Value = "PM" });
            return _result;
        }
        #endregion
        #region Task
        public static IList<SelectListItem> GetDocumentFirtType()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Employee", Value = "1" });
            _result.Add(new SelectListItem { Text = "Vender", Value = "2" });
            _result.Add(new SelectListItem { Text = "Other", Value = "3" });
            return _result;
        }
        public static IList<SelectListItem> GetDropDownStatus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Active", Value = "1" });
            _result.Add(new SelectListItem { Text = "Disable", Value = "2" });
            return _result;
        }
        public static IList<SelectListItem> GetPageNameStatus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Approved", Value = "1" });
            _result.Add(new SelectListItem { Text = "Reject", Value = "2" });
            return _result;
        }
        public static IList<SelectListItem> GetUserStatusNew()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "All", Value = "-1" });
            _result.Add(new SelectListItem { Text = "Active", Value = "1", Selected = true });
            _result.Add(new SelectListItem { Text = "In-Active", Value = "2" });
            return _result;
        }
        public static IList<SelectListItem> GetUserStatus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Active", Value = "1" });
            _result.Add(new SelectListItem { Text = "In-Active", Value = "2" });
            return _result;
        }
        public static IList<SelectListItem> WorkReportType1()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "--Select--", Value = "0", Selected = true });
            _result.Add(new SelectListItem { Text = "Work Date", Value = "1" });
            _result.Add(new SelectListItem { Text = "Custom Date", Value = "2" });
            return _result;
        }
        public static IList<SelectListItem> GetDailyWorkStaus1()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "--Select--", Value = "0", Selected = true });
            _result.Add(new SelectListItem { Text = "Yet to Start", Value = "1" });
            _result.Add(new SelectListItem { Text = "In Progress", Value = "2" });
            _result.Add(new SelectListItem { Text = " Completed", Value = "3" });
            return _result;
        }
        public static IList<SelectListItem> GetDailyWorkStaus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Yet to Start", Value = "1" });
            _result.Add(new SelectListItem { Text = "In Progress", Value = "2" });
            _result.Add(new SelectListItem { Text = "Completed", Value = "3" });
            return _result;
        }
        public static IList<SelectListItem> GetIsSelected()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "No", Value = "1" });
            _result.Add(new SelectListItem { Text = "Yes", Value = "2" });
            return _result;
        }
        public static IList<SelectListItem> GetStatusNew()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Yet to Start", Value = "1" });
            _result.Add(new SelectListItem { Text = "In Progress", Value = "2" });
            _result.Add(new SelectListItem { Text = "Pending for Testing", Value = "3" });
            return _result;
        }
        #endregion

        #region Family Type
        public static IList<SelectListItem> GetFamilyDD()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Father", Value = "1" });
            _result.Add(new SelectListItem { Text = "Mother", Value = "2" });
            _result.Add(new SelectListItem { Text = "Husband", Value = "3" });
            _result.Add(new SelectListItem { Text = "Wife", Value = "4" });
            _result.Add(new SelectListItem { Text = "Brother", Value = "5" });
            _result.Add(new SelectListItem { Text = "Sister", Value = "6" });
            return _result;
        }
        #endregion
        #region User Address type
        public static IList<SelectListItem> GetAddressType()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Billing Address", Value = "Billing Address" });
            _result.Add(new SelectListItem { Text = "Supply Address", Value = "Supply Address" });
            _result.Add(new SelectListItem { Text = "Current Address", Value = "Current Address" });
            _result.Add(new SelectListItem { Text = "Permanent Address", Value = "Permanent Address" });
            return _result;
        }
        public static IList<SelectListItem> GetModeDropdown()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Cash", Value = "1" });
            _result.Add(new SelectListItem { Text = "NEFT", Value = "2" });
            _result.Add(new SelectListItem { Text = "Cheque", Value = "3" });

            return _result;
        }
        public static IList<SelectListItem> GetModeDropdown1()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "All", Value = "0", Selected = true });
            _result.Add(new SelectListItem { Text = "Cash", Value = "1" });
            _result.Add(new SelectListItem { Text = "NEFT", Value = "2" });
            _result.Add(new SelectListItem { Text = "Cheque", Value = "3" });
            _result.Add(new SelectListItem { Text = "NEFT/Cheque", Value = "4" });

            return _result;
        }
        public static IList<SelectListItem> GetResignatioStatus()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Approved", Value = "Approved" });
            _result.Add(new SelectListItem { Text = "Terminated", Value = "Terminated" });
            return _result;
        }
        public static IList<SelectListItem> GetFinancialMonth()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();            
            _result.Add(new SelectListItem { Text = "April", Value = "4" });
            _result.Add(new SelectListItem { Text = "May", Value = "5" });
            _result.Add(new SelectListItem { Text = "June", Value = "6" });
            _result.Add(new SelectListItem { Text = "July", Value = "7" });
            _result.Add(new SelectListItem { Text = "August", Value = "8" });
            _result.Add(new SelectListItem { Text = "September", Value = "9" });
            _result.Add(new SelectListItem { Text = "October", Value = "10" });
            _result.Add(new SelectListItem { Text = "November", Value = "11" });
            _result.Add(new SelectListItem { Text = "December", Value = "12" });
            _result.Add(new SelectListItem { Text = "January", Value = "1" });
            _result.Add(new SelectListItem { Text = "Febuary", Value = "2" });
            _result.Add(new SelectListItem { Text = "March", Value = "3" });
            return _result;
        }
        #endregion

        public static IList<SelectListItem> GetMonthlyReportStatus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Pending for Approval", Value = "1" });
            _result.Add(new SelectListItem { Text = "Approved", Value = "2" });
            return _result;
        }
        public static IList<SelectListItem> GetAdhocDropdown()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Own", Value = "1" });
            _result.Add(new SelectListItem { Text = "Subordinate", Value = "2" });
            _result.Add(new SelectListItem { Text = "Own & Subordinate", Value = "3" });
            return _result;
        }
        public static IList<SelectListItem> GetSalesBookReportType()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Default", Value = "0" });
            _result.Add(new SelectListItem { Text = "HSN Code", Value = "1" });
            _result.Add(new SelectListItem { Text = "Tax Invoice", Value = "2" });
            _result.Add(new SelectListItem { Text = "Non Taxable Invoice", Value = "3" });
            return _result;
        }
        public static IList<SelectListItem> GetTicketStaus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Open", Value = "Open" });
            _result.Add(new SelectListItem { Text = "In Progress", Value = "In Progress" });
            _result.Add(new SelectListItem { Text = "Close", Value = "Close" });
            return _result;
        }
        public static IList<SelectListItem> GetPageUploadStaus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Pending", Value = "Pending" });
            _result.Add(new SelectListItem { Text = "Reject", Value = "Reject" });
            _result.Add(new SelectListItem { Text = "Close", Value = "Close" });
            return _result;
        }
        public static IList<SelectListItem> GetSearchHolidayType()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "All", Value = "0" });
            _result.Add(new SelectListItem { Text = "Sunday", Value = "1" });
            _result.Add(new SelectListItem { Text = "Company Holiday", Value = "2" });
            _result.Add(new SelectListItem { Text = "Other", Value = "3" });
            return _result;
        }
        public static IList<SelectListItem> GetStatusEmployee()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "All", Value = "1" });
            _result.Add(new SelectListItem { Text = "Active", Value = "2" });
            _result.Add(new SelectListItem { Text = "In-Active", Value = "3" });
            _result.Add(new SelectListItem { Text = "Not Updated", Value = "4" });
            return _result;
        }
        public static IList<SelectListItem> GetMonth2()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "April", Value = "1" });
            _result.Add(new SelectListItem { Text = "May", Value = "2" });
            _result.Add(new SelectListItem { Text = "June", Value = "3" });
            _result.Add(new SelectListItem { Text = "July", Value = "4" });
            _result.Add(new SelectListItem { Text = "August", Value = "5" });
            _result.Add(new SelectListItem { Text = "September", Value = "6" });
            _result.Add(new SelectListItem { Text = "October", Value = "7" });
            _result.Add(new SelectListItem { Text = "November", Value = "8" });
            _result.Add(new SelectListItem { Text = "December", Value = "9" });

            _result.Add(new SelectListItem { Text = "January", Value = "10" });
            _result.Add(new SelectListItem { Text = "Febuary", Value = "11" });
            _result.Add(new SelectListItem { Text = "March", Value = "12" });
            return _result;
        }
        public static IList<SelectListItem> GetfinYear3()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "2012-2013", Value = "2012" });
            _result.Add(new SelectListItem { Text = "2013-2014", Value = "2013" });
            _result.Add(new SelectListItem { Text = "2014-2015", Value = "2014" });
            _result.Add(new SelectListItem { Text = "2015-2016", Value = "2015" });
            _result.Add(new SelectListItem { Text = "2016-2017", Value = "2016" });
            _result.Add(new SelectListItem { Text = "2017-2018", Value = "2017" });
            _result.Add(new SelectListItem { Text = "2018-2019", Value = "2018" });
            _result.Add(new SelectListItem { Text = "2019-2020", Value = "2019" });
            _result.Add(new SelectListItem { Text = "2020-2021", Value = "2020" });
            _result.Add(new SelectListItem { Text = "2021-2022", Value = "2021" });
            _result.Add(new SelectListItem { Text = "2022-2023", Value = "2022" });
            _result.Add(new SelectListItem { Text = "2023-2024", Value = "2023" });
            _result.Add(new SelectListItem { Text = "2024-2025", Value = "2024" });
            _result.Add(new SelectListItem { Text = "2025-2026", Value = "2025" });
            _result.Add(new SelectListItem { Text = "2026-2027", Value = "2026" });
            _result.Add(new SelectListItem { Text = "2027-2028", Value = "2027" });
            _result.Add(new SelectListItem { Text = "2028-2029", Value = "2028" });
            _result.Add(new SelectListItem { Text = "2029-2030", Value = "2029" });
            _result.Add(new SelectListItem { Text = "2030-2031", Value = "2030" });
            return _result;
        }
        public static IList<SelectListItem> ModeOfPayment()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Cash", Value = "1" });
            _result.Add(new SelectListItem { Text = "NEFT", Value = "2" });
            _result.Add(new SelectListItem { Text = "Cheque", Value = "3" });

            return _result;
        }
        public static IList<SelectListItem> RepType()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Consolidate", Value = "1" });
            _result.Add(new SelectListItem { Text = "Details", Value = "2" });
            return _result;
        }

        public static int GetMonthNoFromMonthSrlNo(int MonthSrNo)
        {
            int MonthNo = 0;
            if (MonthSrNo == 1)
                MonthNo = 4;
            if (MonthSrNo == 2)
                MonthNo = 5;
            if (MonthSrNo == 3)
                MonthNo = 6;
            if (MonthSrNo == 4)
                MonthNo = 7;
            if (MonthSrNo == 5)
                MonthNo = 8;
            if (MonthSrNo == 6)
                MonthNo = 9;
            if (MonthSrNo == 7)
                MonthNo = 10;
            if (MonthSrNo == 8)
                MonthNo = 11;
            if (MonthSrNo == 9)
                MonthNo = 12;
            if (MonthSrNo == 10)
                MonthNo = 1;
            if (MonthSrNo == 11)
                MonthNo = 2;
            if (MonthSrNo == 12)
                MonthNo = 3;
            return MonthNo;
        }
        public static int GetMonthSrNoFromMonthNo(int MonthNo)
        {
            int MonthSrNo = 0;
            if (MonthNo == 1)
                MonthSrNo = 10;
            if (MonthNo == 2)
                MonthSrNo = 11;
            if (MonthNo == 3)
                MonthSrNo = 12;
            if (MonthNo == 4)
                MonthSrNo = 1;
            if (MonthNo == 5)
                MonthSrNo = 2;
            if (MonthNo == 6)
                MonthSrNo = 3;
            if (MonthNo == 7)
                MonthSrNo = 4;
            if (MonthNo == 8)
                MonthSrNo = 5;
            if (MonthNo == 9)
                MonthSrNo = 6;
            if (MonthNo == 10)
                MonthSrNo = 7;
            if (MonthNo == 11)
                MonthSrNo = 8;
            if (MonthNo == 12)
                MonthSrNo = 9;
            return MonthSrNo;
        }
        public static int GetYearFromMonthSrlNo(int MonthSrNo, int Year)
        {
            int Year1 = Year;
            if (MonthSrNo == 10 || MonthSrNo == 11 || MonthSrNo == 12)
                Year1 = Year + 1;
            return Year1;
        }
        public static int GetPreYearFromMonthNo(int MonthNo, int Year)
        {
            int Year1 = Year;
            if (MonthNo == 1 || MonthNo == 2 || MonthNo == 3)
                Year1 = Year - 1;
            return Year1;
        }
        public static IList<SelectListItem> BillTypeDropDown()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Monthly", Value = "0" });
            _result.Add(new SelectListItem { Text = "Annual", Value = "1" });
            _result.Add(new SelectListItem { Text = "Bi-Monthly", Value = "2" });
            _result.Add(new SelectListItem { Text = "Quarterly", Value = "3" });
            _result.Add(new SelectListItem { Text = "Half Yearly", Value = "4" });
            _result.Add(new SelectListItem { Text = "As and When Required", Value = "5" });
            return _result;
        }
        public static IList<SelectListItem> TaxOrderDropDown()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Extra", Value = "0" });
            _result.Add(new SelectListItem { Text = "inclusive", Value = "1" });

            return _result;
        }
        public static IList<SelectListItem> StatusDropDown()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "In Progress", Value = "In Progress" });
            _result.Add(new SelectListItem { Text = "Open", Value = "Open" });
            _result.Add(new SelectListItem { Text = "Close", Value = "Close" });
            return _result;
        }
        public static IList<SelectListItem> StatusDropDown1()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Open + In Progress", Value = "0" });
            _result.Add(new SelectListItem { Text = "In Progress", Value = "In Progress" });
            _result.Add(new SelectListItem { Text = "Open", Value = "Open" });
            _result.Add(new SelectListItem { Text = "Close", Value = "Close" });
            return _result;
        }
        public static IList<SelectListItem> GetOrderYear()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            int currentYear = System.DateTime.Today.Year;
            int Nextyear = currentYear + 4;
            _result.Add(new SelectListItem { Text = "--All--", Value = "0" });
            for (int i = 2014; i < Nextyear; i++)
            {
                string Values = i.ToString();
                string texts = i.ToString() + "-" + (i + 1).ToString();
                _result.Add(new SelectListItem { Text = texts, Value = Values });
            }
            return _result;
        }
        public static IList<SelectListItem> GetDropDownBankStatus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Active", Value = "1" });
            _result.Add(new SelectListItem { Text = "Close", Value = "0" });
            return _result;
        }
        public static IList<SelectListItem> GetListIsRestriction()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Yes", Value = "1" });
            _result.Add(new SelectListItem { Text = "No", Value = "0" });
            return _result;
        }
        public static IList<SelectListItem> GetListIsVersionNo()
        {
            IList<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "Yes", Value = "1" });
            _result.Add(new SelectListItem { Text = "No", Value = "0" });
            return _result;
        }
        
        public static List<SelectListItem> GetDropDownUploadStatus()
        {
            return new List<SelectListItem>
       {
        new SelectListItem { Text = "Upload", Value = "Upload" },
        new SelectListItem { Text = "Not Upload", Value = "Not Upload" }
       };
        }
    }
}
