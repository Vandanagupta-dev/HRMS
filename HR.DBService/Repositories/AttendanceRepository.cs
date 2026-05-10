using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;
using System.Configuration;
using System.Collections;
using System.Security.Cryptography;
using System.Globalization;
using HRModel;
using HR.DataBase;
using HR.SharedService;
using HRModel.ProfileInfo;
using System.Data.Entity;
namespace HR.DBService.Repositories
{
    public class AttendanceRepository
    {
        IFormatProvider culture = new CultureInfo("en-GB", true);
        #region Get Monthly PayOut List
        public List<MonthlyPayOutList> GetUserMonthlyPayOut(int EmpId, int DDMonth, int DDYear)
        {
            List<MonthlyPayOutList> lt = new List<MonthlyPayOutList>();
            try
            {
                using (var db = new HRDataEntities())
                {
                    var parameter = new object[] { EmpId, DDMonth, DDYear };
                    lt = db.Database.SqlQuery<MonthlyPayOutList>("SP_GetEMpFInalAttendanceForPay {0},{1},{2}", parameter).ToList();
                }

            }
            catch
            {

            }
            return lt;
        }
        public int CheckPayOutExists(int EmpId, int DDMonth, int DDYear)
        {
            int Id = 0;
            try
            {
                using (var db = new HRDataEntities())
                {
                    Id = db.tbl_UserMonthAttendanceDeatil.Where(x => x.EmpId == EmpId && x.PayMonth == DDMonth && x.PayYear == DDYear).ToList().Count;
                }

            }
            catch
            {

            }
            return Id;
        }
        #endregion
        #region User Additional Time List for Update / Add new
        public List<AttendanceTimeList> GetUserAttendaneListForTime(int EmpId, DateTime? FromDate, DateTime? ToDate)
        {
            List<AttendanceTimeList> lt = new List<AttendanceTimeList>();
            try
            {
                using (var db = new HRDataEntities())
                {
                    var parameter = new object[] { EmpId, FromDate, ToDate };
                    lt = db.Database.SqlQuery<AttendanceTimeList>("Sp_GetEmpAttendanceList_DateWise {0},{1},{2}", parameter).ToList();
                }

            }
            catch (Exception ex)
            {
                string Exception = ex.Message;
            }
            return lt;
        }
        public string InsertUpdateAdditionalTime(AdditionalTimeModel obj, int UserId)
        {
            string Result = "";
            if (obj.AttendanceTimeLists != null)
            {
                using (var db = new HRDataEntities())
                {
                    foreach (var s in obj.AttendanceTimeLists)
                    {
                        int AdditionalTime = 0;
                        if (!string.IsNullOrEmpty(s.AdditionalTime) && s.AdditionalTime != "0.0" && s.AdditionalTime != "0")
                        {
                            if (s.AdditionalTime.Contains("."))
                            {
                                if (s.AdditionalTime.Contains("-"))
                                {
                                    string[] ars = s.AdditionalTime.Split('.');
                                    AdditionalTime = (Convert.ToInt32(ars[0].Replace("-", "")) * 60) + (Convert.ToInt32(ars[1]));
                                    AdditionalTime = -AdditionalTime;
                                }
                                else
                                {
                                    string[] ars = s.AdditionalTime.Split('.');
                                    AdditionalTime = (Convert.ToInt32(ars[0]) * 60) + (Convert.ToInt32(ars[1]));
                                }
                            }
                            else
                            {
                                AdditionalTime = Convert.ToInt32(s.AdditionalTime);
                                //if (s.AdditionalTime.Contains("-"))
                                //{                                    
                                //    AdditionalTime = -AdditionalTime;
                                //}
                            }
                        }
                        else
                        {
                            AdditionalTime = 0;
                        }
                        var parameter = new object[] { s.Empid, Convert.ToDateTime(s.WorkDate, culture),s.ATID,Convert.ToInt32(s.TimespentM), AdditionalTime,
                                Convert.ToInt32(s.TimespentM)+ Convert.ToInt32(AdditionalTime), UserId };
                        var res = db.Database.SqlQuery<int>("SP_InsertUpdateAdditionalTime {0},{1},{2},{3},{4},{5},{6}", parameter).FirstOrDefault();
                        Result = "Additional Time List Updated Successfully";


                    }
                }
            }
            return Result;
        }
        #endregion
        #region User Holiday List for Update / Add new
        public List<UserHolidayList> GetUserHoliDayList(int EmpId, int DDMonth, int DDYear, DateTime dt,int SearchHolidayType)
        {
            List<UserHolidayList> lt = new List<UserHolidayList>();
            try
            {
                using (var db = new HRDataEntities())
                {
                    var parameter = new object[] { EmpId, DDMonth, DDYear, dt, SearchHolidayType };
                    lt = db.Database.SqlQuery<UserHolidayList>("Sp_GetUserHoliDayListById {0},{1},{2},{3},{4}", parameter).ToList();
                }
                    
            }
            catch
            {

            }
            return lt;
        }
        public string InsertUpdateHoliday(UserHolidayModel obj,int UserId,string IpAddress)
        {
            string Result = "";
            if(obj.UserHolidayLists!=null)
            {
                using (var db = new HRDataEntities())
                {
                    foreach(var s in obj.UserHolidayLists)
                    {
                        int SelectedIds = 0;
                        if (s.SelectedId == true)
                            SelectedIds = 1;
                        var parameter = new object[] {SelectedIds,s.HolidayId, s.EmpId,Convert.ToDateTime(s.HolidayDates,culture),
                            s.HolidayMonth,s.HolidayYear,s.HolidayDay,s.Holiday,UserId,IpAddress};
                       var res= db.Database.SqlQuery<int>("SP_InsertUpdateHoliday {0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", parameter).FirstOrDefault();
                        Result = "Holiday List Updated Successfully";
                    }
                }
            }
            return Result;
        }
        public string InsertUpdateHolidayEmp(UserHolidayModel obj, int UserId, string IpAddress)
        {
            string Result = "";
            if (obj.ListOfEmpHolidays != null)
            {
                using (var db = new HRDataEntities())
                {
                    foreach (var s in obj.ListOfEmpHolidays)
                    {
                        
                        if (s.SelectedEmpId == true)
                        {
                            DateTime? dtnew = null;
                            if (!string.IsNullOrEmpty(obj.OtherHolidayDate))
                                dtnew= Convert.ToDateTime(obj.OtherHolidayDate, culture);
                            var parameter = new object[] {obj.HolidayId,s.EmpId,UserId,dtnew,obj.Remarks, IpAddress};
                            var res = db.Database.SqlQuery<int>("InsertEmpHolidaybyAdmin {0},{1},{2},{3},{4},{5}", parameter).FirstOrDefault();
                            Result = "Holiday List Updated Successfully";
                        }
                        
                    }
                }
            }
            return Result;
        }
        #endregion
        public List<AttReportReport> GetLoginUserAttendanceReport(int EmpId, int UserID, string Status, DateTime? FromDate, DateTime? ToDate)
        {
            List<AttReportReport> obj = new List<AttReportReport>();
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { EmpId, UserID, Status, FromDate, ToDate };
                var result = db.Database.SqlQuery<AttReportReport>("Sp_GetAttendanceUserReport {0},{1},{2},{3},{4}", parameter).ToList();
                obj = (from s in result
                       select new AttReportReport
                       {
                           EmpId = s.EmpId,
                           EmpName = s.EmpName,
                           LocationName = s.LocationName,
                           WrkDate = s.WrkDate,
                           Day = s.Day,
                           ShiftTiming = s.ShiftTiming,
                           InTimeNew = (s.InTimeNew == null ? "" : s.InTimeNew.Replace("ActualPathName", PhysicalFilePath.ActualPathName).Replace("Folder_OtherDoc", PhysicalFilePath.Folder_OtherDoc)),
                           InTimeIpAddress = s.InTimeIpAddress,
                           OutTimeNew = (s.OutTimeNew == null ? "" : s.OutTimeNew.Replace("ActualPathName", PhysicalFilePath.ActualPathName).Replace("Folder_OtherDoc", PhysicalFilePath.Folder_OtherDoc)),
                           OutTimeIpAddress = s.OutTimeIpAddress,
                           OfficeHours = s.OfficeHours,
                           TotalHours = s.TotalHours,
                           Status1 = s.Status1,
                           WorkDay = s.WorkDay,
                           RMStatus = s.RMStatus,
                           Remark = s.Remark,
                       }).ToList();
            }
            return obj;

        }
    }
}
