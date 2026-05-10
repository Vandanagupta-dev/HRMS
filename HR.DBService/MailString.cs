using HR.SharedService;
using HRModel.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.DBService
{
    public class MailString
    {
        #region LeaveRejetMailString
        public static bool MonthPayEmp(string MonthName, string EMpName, string AdminName, int Year, string comment, string EmpMailId, string RepotManagerMailId)
        {
            string Subject = "Monthly Attendance Report of - " + EMpName;
            string Strtable = "";
            Strtable += "<table><tr><td>Dear " + AdminName + ",</td></tr>";
            Strtable += "<tr><td>" + EMpName + " has submitted his monthly attendance report of " + MonthName + " " + Year + ".</td></tr>";
            Strtable += "<tr><td></td></tr>";
            Strtable += "<tr><td></td></tr>";
            Strtable += "<tr><td><table width='100%' border='1'><tr><td style='width:20%;background-color:orange;'>Employee Remarks</td><td style='width:80%;'>" + comment + "</td></tr></table></td></tr>";
            Strtable += "<tr><td></td></tr>";
            Strtable += "<tr><td></td></tr>";
            Strtable += "<tr><td>This is for your information and necessary action please.</td></tr>";
            Strtable += "<tr><td><br /></tr><tr><td><br /></tr></td><tr><td>Regards,</td></tr><tr><td>HR Department</td></tr><tr><td>This is a system generated email. Please do not respond to it.</td></tr></table>";
            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            strcc.Add(EmpMailId);
            lstto.Add(RepotManagerMailId);
            MainSender.Send(lstto, strcc, Subject, Strtable, true, null);
            return true;
        }
        public static bool MonthPayAdmin(string MonthName, string EMpName, string AdminName, int Year, string comment, string EmpMailId, string RepotManagerMailId, string EmpComment)
        {
            string Subject = "Monthly Attendance Report of - " + EMpName;
            string Strtable = "";
            Strtable += "<table><tr><td>Dear" + EMpName + ",</td></tr>";
            Strtable += "<tr><td>" + AdminName + " has been approved your monthly attendance report of " + MonthName + " " + Year + ".</td></tr>";
            Strtable += "<tr><td></td></tr>";
            Strtable += "<tr><td></td></tr>";
            Strtable += "<tr><td><table width='100%' border='1'>";
            Strtable += "<tr><td style='width:20%;background-color:orange;'>Employee Remarks</td><td style='width:80%;'>" + EmpComment + "</td></tr>";
            Strtable += "<tr><td style='width:20%;background-color:orange;'>Admin Remarks</td><td style='width:80%;'>" + comment + "</td></tr>";
            Strtable += "</table></td></tr>";
            Strtable += "<tr><td></td></tr>";
            Strtable += "<tr><td></td></tr>";
            Strtable += "<tr><td>This is for your information and necessary action please.</td></tr>";
            Strtable += "<tr><td><br /></tr><tr><td><br /></tr></td><tr><td>Regards,</td></tr><tr><td>HR Department</td></tr><tr><td>This is a system generated email. Please do not respond to it.</td></tr></table>";
            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            strcc.Add(EmpMailId);
            lstto.Add(RepotManagerMailId);
            MainSender.Send(strcc, lstto, Subject, Strtable, true, null);
            return true;
        }
        #endregion

        #region AddUserPartialMailString
        public static bool PartialAddUserMailString(string MailId, string Name, string UserId, string Password, string ReportingTime, string ReporingManager, string DateOfJoing, string WorkLocation, string UniquePin, string Designation)
        {

            string Subject = "";
            Subject += "New User Registration";
            string Strtable = "<table><tr><td>Dear " + Name + "</td></tr><tr><td>Welcome to Calibre Websol family.</td><tr><td>You have been appointed as " + Designation + " and your joining date is " + DateOfJoing + ".</td></tr><tr><td>You can access Calibre Websol HR Portal https://my.calibrewebsol.com using below credential and update your information before joining.</td></tr><tr><td><br></td></tr><tr><td>User Id : " + UserId + ", Password : " + Password + ", Unique PIN : " + UniquePin + "</td></tr><tr><td><br></td></tr><tr><td>Once you login, please change your user id & password. Unique PIN can be changed only once.</td></tr><tr><td><br/></td></tr><tr><td>Regards,</td></tr><tr><td><br/></td></tr><tr><td>Support Team, HR</td></tr></table>";
            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            //strcc.Add(MailId);
            lstto.Add(MailId);
            MainSender.Send(lstto, strcc, Subject, Strtable, true, null);
            return true;
        }
        #endregion

        #region AddUserFullMailString
        public static bool FullAddUserMailString(string MailId, string Name, string UserId, string Password, string UniquePin)
        {

            string Subject = "";
            Subject += "New User Registration";
            string Strtable = "<table><tr><td>Dear " + Name + "</td></tr><tr><td>User Credential Detail for login in http://hr.ciai.in as below</td></tr><tr><td><br></td></tr><tr><td>Your User Id : " + UserId + "</td></tr><tr><td><br/></td></tr><tr><td>Password : " + Password + "</td></tr><tr><td>Please login in http://hr.ciai.in with User Id and password. You need to change password after first login</td></tr><tr><td><br/></td></tr><tr><td>Regards,</td></tr><tr><td><br/></td></tr><tr>Support Team, HR<td></td></tr><tr><td><br/></td></tr><tr><td>This is system generated email, Please do not respond to it.</td></tr></table>";
            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            //strcc.Add(MailId);
            lstto.Add(MailId);
            MainSender.Send(lstto, strcc, Subject, Strtable, true, null);
            return true;
        }
        #endregion

        #region ForgotPassword
        public static bool ForgotPasswordMail(string EmpName, string LoginId, string RandomPass, string Ip, string MailId)
        {
            DateTime Today = System.DateTime.Now;
            IFormatProvider culture = new CultureInfo("en-GB", true);
            string Subject = "Password Recovery";
            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>Your login credential for <i>HR Module of Calibre Websol Private Limited</i> is as below:</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td style='padding-left:50px;'>Login Id: <b> " + LoginId + " </b></td>  </tr>";
            strtable += "<tr><td style='padding-left:50px;'>Password: <b> " + RandomPass + " </b></td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>Please change your password after login.</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td><i>Tech Support Team</i></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><i>This is a system generated email, sent on request submitted on " + Today.ToString("dd MMMM yyyy", CultureInfo.InvariantCulture) + " at " + Today.ToShortTimeString() + " from IP Address " + Ip + "</i></td></tr>";
            strtable += "</table>";
            var MainSender = new MailingUtility();
            MainSender.Send(MailId, null, Subject, strtable, true, null);
            return true;
        }
        #endregion
        #region Forgot Unique Pin
        public static bool ForgotUniquePinMail(string EmpName, string LoginId, string UniquePin, string Ip, string MailId)
        {
            DateTime Today = System.DateTime.Now;
            IFormatProvider culture = new CultureInfo("en-GB", true);
            string Subject = "Unique Pin Recovery";
            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>Your Unique Pin for <i>HR Module of Calibre Websol Private Limited</i> is as below:</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td style='padding-left:50px;'>Pin: <b> " + UniquePin + " </b></td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td><i>Tech Support Team</i></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><i>This is a system generated email, sent on request submitted on " + Today.ToString("dd MMMM yyyy", CultureInfo.InvariantCulture) + " at " + Today.ToShortTimeString() + " from IP Address " + Ip + "</i></td></tr>";
            strtable += "</table>";
            var MainSender = new MailingUtility();
            MainSender.Send(MailId, null, Subject, strtable, true, null);
            return true;
        }
        #endregion
        #region changePasword
        public static bool ChangePasswordMail(string EmpName, string MailId, string CurrentDate, string CurrentTime, string IpAddress)
        {

            string Subject = "Change Password";
            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>Your password has been changed successfully.</td></tr>";
            strtable += "<tr><td>You can access <i>HR Module of Calibre Websol Private Limited</i> using new password.</td>  </tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Login credential are change on " + CurrentDate + " at " + CurrentTime + " from IP Address: " + IpAddress + "</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td><i>Tech Support Team</i></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><br /><i>This is a system generated email. Please do not respond to it.</i></td></tr>";
            strtable += "</table>";
            var MainSender = new MailingUtility();
            MainSender.Send(MailId, null, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region LeaveApplyMailString
        public static bool LeaveApplyMailString(int LeaveFor, int LeaveType, double DayCount, string From, string To, string Remark, string EmpName, string ReportingManager, string RepotManagerMailId, string EmpMailId)
        {

            string Subject = "";
            string Leave = "";
            string Strtable = "";

            if (LeaveFor == 1)
                Leave = "Full Day";
            else if (LeaveFor == 2)
                Leave = "First Half Day";
            else if (LeaveFor == 3)
                Leave = "Second Half Day";

            if (DayCount == 1)
            {
                Subject = "Leave Request of " + EmpName + " for " + From + " (" + Leave + ")";
            }
            else if (LeaveFor == 2 || LeaveFor == 3)
            {
                Subject = "Leave Request of " + EmpName + " for " + From + " (" + Leave + ")";
            }
            else
            {
                Subject = "Leave Request of " + EmpName + " from " + From + " to " + To;
            }
            Strtable += "<table><tr><td>Dear " + ReportingManager + "</td></tr>";
            if (DayCount == 1 && LeaveFor == 1)
            {
                Strtable += "<tr><td>" + EmpName + " has applied leave for " + Leave + " on " + From + ".</td></tr>";
                Strtable += "<tr><td><i>" + Remark + "</i></td></tr>";
            }
            else if (LeaveFor == 2 || LeaveFor == 3)
            {
                Strtable += "<tr><td>" + EmpName + " has applied leave for " + Leave + " on " + From + ".</td></tr>";
                Strtable += "<tr><td><i>" + Remark + "</i></td></tr>";
            }
            else
            {
                Strtable += "<tr><td>" + EmpName + " has applied leave from " + From + " To " + To + ".</td></tr>";
                Strtable += "<tr><td><i>" + Remark + "</i></td></tr>";
            }
            Strtable += "<tr><td><br /></tr></td>";
            Strtable += "<tr><td>This is for your information & necessary action please.</ td></tr>";
            Strtable += "<tr><td><br /></tr></td>";
            Strtable += "<tr><td><br /></tr></td>";
            Strtable += "<tr><td>Regards,</td></tr>";
            Strtable += "<tr><td>HR Department</td></tr>";
            Strtable += "<tr><td>This is a system generated email. Please do not respond to it.</td></tr>";
            Strtable += "</table>";
            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            strcc.Add(EmpMailId);
            lstto.Add(RepotManagerMailId);
            MainSender.Send(lstto, strcc, Subject, Strtable, true, null);
            return true;
        }
        #endregion
        #region LeaveApproveMailString
        public static bool ApproveLeaveMail(int TotalLeaveDays, string EmpName, string LeaveFor, string LeaveDate, string LeaveToDate, string EmpMailId, string RepotManagerMailId, string RMName)
        {
            string Subject = "Leave Approval for " + LeaveDate;
            string Strtable = "";
            Strtable += "<table><tr><td>Dear " + EmpName + "</td></tr><tr><td>Your leave request ";
            if (TotalLeaveDays == 1)
            {
                Strtable += " for " + LeaveDate + " (" + LeaveFor + ")";
            }
            else
            {
                Strtable += " from " + LeaveDate + " to " + LeaveToDate;
            }
            Strtable += " has been approved by " + RMName + "</td></tr><tr><td><br /></tr><tr><td><br /></tr></td><tr><td>Regards,</td></tr><tr><td><i>HR Department</i></td></tr><tr><td><i>This is a system generated email. Please do not respond to it.</i></td></tr></table>";
            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            lstto.Add(EmpMailId);
            strcc.Add(RepotManagerMailId);
            MainSender.Send(lstto, strcc, Subject, Strtable, true, null);
            return true;
        }
        #endregion

        #region LeaveRejetMailString
        public static bool LeaveRejetMail(int TotalLeaveDays, string EmpName, string LeaveFor, string LeaveDate, string LeaveToDate, string EmpMailId, string RepotManagerMailId, string RMName)
        {
            string Subject = "Leave Reject for - " + LeaveDate;
            string Strtable = "";
            Strtable += "<table><tr><td>Dear " + EmpName + "</td></tr><tr><td>Your Leave request ";
            if (TotalLeaveDays == 1)
            {
                Strtable += " for " + LeaveDate + " (" + LeaveFor + ")";
            }
            else
            {
                Strtable += " from " + LeaveDate + " to " + LeaveToDate;
            }
            Strtable += " is rjected by " + RMName + ". Please contact your manager for more information.</td></tr><tr><td><br /></tr><tr><td><br /></tr></td><tr><td>Regards,</td></tr><tr><td>HR Department</td></tr><tr><td>This is a system generated email. Please do not respond to it.</td></tr></table>";
            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            lstto.Add(EmpMailId);
            strcc.Add(RepotManagerMailId);
            MainSender.Send(lstto, strcc, Subject, Strtable, true, null);
            return true;
        }
        #endregion
        #region ChangeLocation
        public static bool ChangeLocation(int LocationId, string LocationName, string date, string EmpName, string RepotManagerMailId, string MailId, string OldLocation)
        {
            string Subject = "";
            string strtable = "";
            if (LocationId == 1000)
            {
                Subject = "Leave Request of " + EmpName + " for " + date + " (Full Day)";

                strtable += "<table>";
                strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
                strtable += "<tr><td><br /></td>  </tr>";
                strtable += "<tr><td>Leave Applied By Admin on date: " + date + ".</td></tr>";
                strtable += "<tr><td><br />This is for your information please.</td></tr>";
                strtable += "<tr><td><br /></td></tr>";
                strtable += "<tr><td><br /></td></tr>";
                strtable += "<tr><td>Regards,<br /></td></tr>";
                strtable += "<tr><td>HR Department</td></tr>";
                strtable += "<tr><td><br /><i>This is a system generated email. Please do not respond to it.</i></td></tr>";
                strtable += "</table>";
            }
            else
            {
                Subject = "Change of work location for " + date;

                strtable += "<table>";
                strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
                strtable += "<tr><td><br /></td>  </tr>";
                strtable += "<tr><td>Your work location has been changed & it will be " + LocationName + " for " + date + ".</td></tr>";
                strtable += "<tr><td><br />This is for your information please.</td></tr>";
                strtable += "<tr><td><br /></td></tr>";
                strtable += "<tr><td><br /></td></tr>";
                strtable += "<tr><td>Regards,<br /></td></tr>";
                strtable += "<tr><td>HR Department</td></tr>";
                strtable += "<tr><td><br /><i>This is a system generated email. Please do not respond to it.</i></td></tr>";
                strtable += "</table>";
            }

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            strcc.Add(RepotManagerMailId);
            lstto.Add(MailId);
            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion
        #region UnAssignLocation
        public static bool UnAssginWorkLocation(string LocationName, string date, string EmpName, string RepotManagerMailId, string MailId)
        {

            string Subject = "Change of work location from " + date;

            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>Your work location has been changed from" + date + ". Your new location from" + date + " is not Assign.</td></tr>";
            strtable += "<tr><td><br />This is for your information please</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td>HR Department</td></tr>";
            strtable += "<tr><td><br /><i>This is a system generated email. Please do not respond to it.</i></td></tr>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            strcc.Add(RepotManagerMailId);
            lstto.Add(MailId);
            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion
        #region AssginWorkLocation
        public static bool AssginWorkLocation(string LocationName, string date, string EmpName, string RepotManagerMailId, string MailId)
        {

            string Subject = "Change of work location from " + date;

            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>Your work location has been changed from" + date + ". Your new location from" + date + " is " + LocationName + ".</td></tr>";
            strtable += "<tr><td><br />This is for your information please</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td>HR Department</td></tr>";
            strtable += "<tr><td><br /><i>This is a system generated email. Please do not respond to it.</i></td></tr>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            strcc.Add(RepotManagerMailId);
            lstto.Add(MailId);
            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region Monthly Report
        public static bool MailMonthlyReportFormat_ByAdmin(MonthlyReportModel obj, string RepotManagerMailId, string MailId, string Status, int NewSystem)
        {

            string Subject = "";
            if (Status == "Approve")
            {
                Subject = "Monthly Report: Period " + obj.PeriodFrom + " to " + obj.PeriodTo + " - Approved";
            }
            else
            {
                Subject = "Monthly Report: Period " + obj.PeriodFrom + " to " + obj.PeriodTo + " - For Review";
            }

            string strtable = "";
            strtable += "<style>																																									            ";
            strtable += "                .bg-warning {																																						";
            strtable += "                    background-color: #d0d0da !important;																															";
            strtable += "            }																																										";
            strtable += "            table {																																									";
            strtable += "              border-collapse: collapse;																																			";
            strtable += "              border-spacing: 0;																																					";
            strtable += "            }																																										";
            strtable += "            table {																																									";
            strtable += "              max-width: 100%;																																						";
            strtable += "              background-color: transparent;																																		";
            strtable += "            }																																										";
            strtable += "            .table {																																								";
            strtable += "              width: 100%;																																							";
            strtable += "              margin-bottom: -1px;																																				    ";
            strtable += "            }																																										";
            strtable += "            																																										";
            strtable += "            .table thead > tr > th,																																					";
            strtable += "            .table tbody > tr > th,																																					";
            strtable += "            .table tfoot > tr > th,																																					";
            strtable += "            .table thead > tr > td,																																					";
            strtable += "            .table tbody > tr > td,																																					";
            strtable += "            .table tfoot > tr > td {																																				";
            strtable += "              padding: 8px;																																							";
            strtable += "              line-height: 1.428571429;																																				";
            strtable += "              vertical-align: top;																																					";
            strtable += "              border-top: 1px solid #dddddd;																																		";
            strtable += "            }																																										";
            strtable += "            																																										";
            strtable += "            .table thead > tr > th {																																				";
            strtable += "              vertical-align: bottom;																																				";
            strtable += "              border-bottom: 2px solid #dddddd;																																		";
            strtable += "            }																																										";
            strtable += "            																																										";
            strtable += "           																																									        ";
            strtable += "            																																										";
            strtable += "            .table .table {																																							";
            strtable += "              background-color: #ffffff;																																			";
            strtable += "            }																																										";
            strtable += "           																																									        ";
            strtable += "            .table-bordered {																																						";
            strtable += "              border: 1px solid #dddddd;																																			";
            strtable += "            }																																										";
            strtable += "            																																										";
            strtable += "            .table-bordered > thead > tr > th,																																		";
            strtable += "            .table-bordered > tbody > tr > th,																																		";
            strtable += "            .table-bordered > tfoot > tr > th,																																		";
            strtable += "            .table-bordered > thead > tr > td,																																		";
            strtable += "            .table-bordered > tbody > tr > td,																																		";
            strtable += "            .table-bordered > tfoot > tr > td {																																		";
            strtable += "              border: 1px solid black;																																			    ";
            strtable += "            }																																										";
            strtable += "            </style>																																								";

            strtable += "            <table class='table table-bordered' style='width:1090px;' border='1'>																									";
            strtable += "                <tbody>																																								";
            strtable += "                    <tr class='bg-warning'>																																			";
            strtable += "                        <th style='width:100%;' colspan='6'>																														";
            strtable += "                Monthly Report: Period " + obj.PeriodFrom + " to " + obj.PeriodTo + " for Employee " + obj.EmpName + "                        ";
            strtable += "                        </th>																																						";
            strtable += "                    </tr>																																							";
            strtable += "            </table>																																								";
            if (NewSystem == 0)
            {
                strtable += "            <table class='table table-bordered' style='width:1090px;' border='1'>																									";
                strtable += "                <tbody>																																								";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Opening Balance																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.OpeningBalance + "                                                                                                    ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Extra Leave																																				";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.ExtraLeave + "                                                                                                        ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Leave Taken																																				";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.LeaveTaken + "                                                                                                        ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Additional Day																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.AdditionalDay + "                                                                                                 ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Leave Earn																																				";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.LeaveEarn + "                                                                                                     ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            LWP																																						";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.LWP + "                                                                                                           ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Closing Balance																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.ClosingBalance + "                                                                                                                                         ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                </tbody>																																							";
                strtable += "            </table>																																								";

                strtable += "            <table class='table table-bordered' style='width:1090px;' border='1'>																									";
                strtable += "                <tbody>		                                                                                                                                                    ";
                strtable += "                    <tr class='bg-warning'>                                                                                                                                        ";
                strtable += "                        <th style='width:100%;text-align:left;' colspan='6'>                                                                                                       ";
                strtable += "                            Attendance                                                                                                                                             ";
                strtable += "                        </th>                                                                                                                                                      ";
                strtable += "                    </tr>																																						    ";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Total Days in Month																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td colspan='2'>																																			";
                strtable += "                " + obj.TotalDaysInMonth + "                                                                                                                                       ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Sunday / Holiday (Days)																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td colspan='2'>																																			";
                strtable += "                " + obj.SundayHoliday + "                                                                                                                                          ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Present Days (as per time)																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.PresentDay + "                                                                                                                                             ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Leave (In Days)																																		";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.Leave + "                                                                                                                                                  ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Not Updated																																	        ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.NotUpdated + "                                                                                                                                             ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Total Time Required (min.)																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.TotalTimeRequired + "                                                                                                                                      ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Time Presense (min.) (as per time)																														";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                                          " + obj.TimePresense + "                                                                                                                 ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Yet to Update (min.)																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                                          " + obj.YetToUpdate + "                                                                                                                  ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Additional Time (min.)																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                                       " + obj.AdditionalTime + "                                                                                                                  ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Additional Leave (Days)																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                                        " + obj.AdditionalLeave + "                                                                                                                ";
                strtable += "                        </td>																																						";
                strtable += "                        <td colspan='2'></td>																																		";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr class='bg-warning'>																																		";
                strtable += "                        <th style='width:100%;text-align:left;' colspan='6'>																										";
                strtable += "                            Working																																				";
                strtable += "                        </th>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            No. of Task																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td colspan='2'>																																			";
                strtable += "                                           " + obj.NoOfTask + "                                                                                                                    ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Time Estimated (min.)																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td colspan='2'>																																			";
                strtable += "                                          " + obj.TimeEstimated + "                                                                                                                ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Actual Time Spent (min.)																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td colspan='2'>																																			";
                strtable += "                                        " + obj.ActualTimeSpent + "                                                                                                                ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Performance (%)																																		";
                strtable += "                        </td>																																						";
                strtable += "                        <td colspan='2'>																																			";
                strtable += "                                     " + obj.Performance + "                                                                                                                       ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
            }
            else
            {
                strtable += "            <table class='table table-bordered' style='width:1090px;' border='1'>																									";
                strtable += "                <tbody>																																								";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Opening Balance																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.OpeningBalance + "                                                                                                    ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Extra Leave																																				";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.ExtraLeave + "                                                                                                        ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Leave (In Days)																																				";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.Leave + "                                                                                                        ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Short Attendance (Days)																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.AdditionalLeave + "                                                                                                 ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Leave Taken																																				";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.LeaveTaken + "                                                                                                    ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Additional Leave allowed																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.AdditionalDay + "                                                                                                    ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Leave earned																																				";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.LeaveEarn + "                                                                                                        ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Leave taken during the month																																				";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.LeaveTakenDuringMonth + "                                                                                                        ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            LWP																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.LWP + "                                                                                                 ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Closing Balance																																					";
                strtable += "                        </td>																																						";
                strtable += "                        <td style='width: 30px;'>																																	";
                strtable += "                " + obj.ClosingBalance + "                                                                                                     ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                </tbody>																																							";
                strtable += "            </table>																																								";

                strtable += "            <table class='table table-bordered' style='width:1090px;' border='1'>																									";
                strtable += "                <tbody>		                                                                                                                                                    ";
                strtable += "                    <tr class='bg-warning'>                                                                                                                                        ";
                strtable += "                        <th style='width:100%;text-align:left;' colspan='6'>                                                                                                       ";
                strtable += "                            Attendance                                                                                                                                             ";
                strtable += "                        </th>                                                                                                                                                      ";
                strtable += "                    </tr>																																						    ";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Total Days in Month																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                " + obj.TotalDaysInMonth + "                                                                                                                                       ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Sunday																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                " + obj.Sunday + "                                                                                                                                          ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Company Holiday																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                " + obj.Company_Holiday + "                                                                                                                                          ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Holiday (Days) Allowed																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.Holiday_Allowed + "                                                                                                                                             ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            No of Days Present																																		";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.PresentDay + "                                                                                                                                                  ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Total Time Required (min.)																																	        ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.TotalTimeRequired + "                                                                                                                                             ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Time Presence (min.)																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.TimePresense + "                                                                                                                                      ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Additional Time Given (min.)																														";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                                          " + obj.AdditionalTime + "                                                                                                                 ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr class='bg-warning'>																																		";
                strtable += "                        <th style='width:100%;text-align:left;' colspan='6'>																										";
                strtable += "                            Work Performance                                                                                                                                       ";
                strtable += "                        </th>																																						";
                strtable += "                    </tr>																																							";

                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            % Last Month	                                                                                                                                            ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                           " + obj.Pre_Performance + "                                                                                                                    ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            No. of Day																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                          " + obj.PresentDayForTask + "                                                                                                                ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Time should be spent on Task (in min)																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                          " + obj.PresentDayForTask_Time + "                                                                                                                ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            No. of Task completed																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                           " + obj.NoOfTask + "                                                                                                                    ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Time required to complete the task (in min)																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                          " + obj.TimeEstimated + "                                                                                                                ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Actual Time spent on Task (in min)																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                          " + obj.ActualTimeSpent + "                                                                                                                ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            % Performance																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                           " + obj.Performance + "                                                                                                                    ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
            }
            if (NewSystem == 0)
            {
                strtable += "                    <tr>																																							";
                strtable += "                        <td colspan='6'>																																			";
                strtable += "                            Significant Achievement / Contribution<br>																												";
                strtable += "                                      " + obj.SignificantAchievement + "                                                                                                           ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
            }
            strtable += "                    <tr class='bg-warning'>																																		";
            strtable += "                        <th style='width:100%;text-align:left;' colspan='6'>																										";
            strtable += "                            Performance																																			";
            strtable += "                        </th>																																						";
            strtable += "                    </tr>																																							";
            if (NewSystem == 0)
            {
                strtable += "                    <tr>																																							";
                strtable += "                        <td style='width:100%;padding: 0px;border:unset;' colspan='6'>																								";
                strtable += "                            <table class='table table-bordered' style='width:100%' border='1'>																						";
                strtable += "                                <tbody>																																			";
                strtable += "                                    <tr>																																			";
                strtable += "                                        <td style='border - top: unset;'>																											";
                strtable += "                                            &nbsp;																																	";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td style='border-top: unset;text-align:center;'>																							";
                strtable += "                                            <b>Goal</b>																															";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td style='border-top: unset;text-align:center;'>																							";
                strtable += "                                            <b>Achievement against Goal</b>																										";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td style='border-top: unset;text-align:center;'>																							";
                strtable += "                                            <b>Managers Comments</b>																												";
                strtable += "                                        </td>																																		";
                strtable += "                                    </tr>																																			";
                strtable += "                                    <tr>																																			";
                strtable += "                                        <td>																																		";
                strtable += "                                            Performance Measure 1																													";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td>																																		";
                strtable += "                                                                        " + obj.PerformanceMeasure1_Goal + "                                                                       ";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td>																																		";
                strtable += "                                                                         " + obj.PerformanceMeasure1_AgainstGoal + "                                                               ";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td>																																		";
                strtable += "                                                                           " + obj.PerformanceMeasure1_Manager + "                                                                 ";
                strtable += "                                        </td>																																		";
                strtable += "                                    </tr>																																			";
                strtable += "                                    <tr>																																			";
                strtable += "                                        <td>																																		";
                strtable += "                                            Performance Measure 2																													";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td>																																		";
                strtable += "                                                                          " + obj.PerformanceMeasure2_Goal + "                                                                     ";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td>																																		";
                strtable += "                                                                        " + obj.PerformanceMeasure2_AgainstGoal + "                                                                ";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td>																																		";
                strtable += "                                                                       " + obj.PerformanceMeasure2_Manager + "                                                                     ";
                strtable += "                                        </td>																																		";
                strtable += "                                    </tr>																																			";
                strtable += "                                    <tr>																																			";
                strtable += "                                        <td>																																		";
                strtable += "                                            Performance Measure 3																													";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td>																																		";
                strtable += "                                                                         " + obj.PerformanceMeasure3_Goal + "                                                                      ";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td>																																		";
                strtable += "                                                                         " + obj.PerformanceMeasure3_AgainstGoal + "                                                               ";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td>																																		";
                strtable += "                                                                         " + obj.PerformanceMeasure3_Manager + "                                                                   ";
                strtable += "                                        </td>																																		";
                strtable += "                                    </tr>																																			";
                strtable += "                                    <tr>																																			";
                strtable += "                                        <td>																																		";
                strtable += "                                            Comments																																";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td colspan='2'>																															";
                strtable += "                                                                         " + obj.Comments_Goal + "                                                                                 ";
                strtable += "                                        </td>																																		";
                strtable += "                                        <td>																																		";
                strtable += "                                                                       " + obj.Comments_Manager + "                                                                                ";
                strtable += "                                        </td>																																		";
                strtable += "                                    </tr>																																			";
                strtable += "                                </tbody>																																			";
                strtable += "                            </table>																																				";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
            }
            strtable += "                    <tr>																																							";
            strtable += "                        <td colspan='3'>																																			";
            strtable += "                            Comments<br>																																			";
            strtable += "                                            " + obj.DeveloperComments + "                                                                                                          ";
            strtable += "                        </td>																																						";
            strtable += "                        <td colspan='3'>																																			";
            strtable += "                            Manager Comments<br>																																	";
            strtable += "                                          " + obj.ManagerComments + "                                                                                                              ";
            strtable += "                        </td>																																						";
            strtable += "                    </tr>																																							";
            strtable += "                    <tr>																																							";
            strtable += "                        <td>																																						";
            strtable += "                            Overall Rating																																			";
            strtable += "                        </td>																																						";
            strtable += "                        <td colspan='5'>																																			";
            strtable += "                                       " + obj.OverAllRatting + "                                                                                                                  ";
            strtable += "                        </td>																																						";
            strtable += "                    </tr>																																							";
            strtable += "                </tbody>																																							";
            strtable += "            </table>																																								";
            strtable += "            <table class='table table-bordered' style='width:1090px;' border='1'>																									";
            strtable += "                <tbody>																																							";
            strtable += "                    <tr class='bg-warning'>																																		";
            strtable += "                        <th style='width:100%;text-align:left;' colspan='6'>																										";
            strtable += "                            Salary Detail																																			";
            strtable += "                        </th>																																						";
            strtable += "                    </tr>																																							";
            strtable += "                    <tr>																																							";
            strtable += "                        <td style='width:100%;padding: 0px;border-top: unset;border-left: unset;border-right: unset;' colspan='6'>													";
            strtable += "                            <table class='table table-bordered' style='width:100%' border='1'>																						";
            strtable += "                                <tbody>																																			";
            strtable += "                                    <tr>																																			";
            strtable += "                                        <td style='border - top: unset;'>																											";
            strtable += "                                            Salary Amount																															";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td style='border - top: unset; width: 50px;'>                                                                                             ";
            strtable += "                                                                           " + obj.Salary + "                                                                                      ";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td style='border - top: unset;'>																											";
            strtable += "                                            Reimbursement Amount																													";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td style='border - top: unset; width: 50px;'>																								";
            strtable += "                                                                        " + obj.Reimbursement + "                                                                                  ";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td style='border - top: unset;'>																											";
            strtable += "                                            Deduction Amount																														";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td style='border - top: unset; width: 50px;'>																								";
            strtable += "                                                                         " + obj.Deduction + "                                                                                     ";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td style='border - top: unset;'>																											";
            strtable += "                                            LWP Amount																																";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td style='border - top: unset; width: 50px;'>																								";
            strtable += "                                                                            " + obj.LWPAmount + "                                                                                  ";
            strtable += "                                        </td>																																		";
            strtable += "                                    </tr>																																			";
            strtable += "                                    <tr>																																			";
            strtable += "                                        <td>																																		";
            strtable += "                                            PF Amount																																";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td style='width: 50px;'>																													";
            strtable += "                                                                           " + obj.PF + "                                                                                          ";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td>																																		";
            strtable += "                                            ESIC Amount																															";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td style='width: 50px;'>																													";
            strtable += "                                                                           " + obj.ESIC + "                                                                                        ";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td>																																		";
            strtable += "                                            TDS Amount																																";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td style='width: 50px;'>																													";
            strtable += "                                                                        " + obj.TDS + "                                                                                            ";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td>																																		";
            strtable += "                                            Payable Amount																														    ";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td style='width: 50px;'>																													";
            strtable += "                                                                           " + obj.NetPayable + "                                                                                  ";
            strtable += "                                        </td>																																		";
            strtable += "                                    </tr>																																			";
            strtable += "                                    <tr>																																			";
            strtable += "                                        <td>																																		";
            strtable += "                                            Comments																																";
            strtable += "                                        </td>																																		";
            strtable += "                                        <td colspan='7'>																															";
            strtable += "                                                                          " + obj.SalaryComment + "                                                                                ";
            strtable += "                                        </td>																																		";
            strtable += "                                    </tr>																																			";
            strtable += "                                </tbody>																																			";
            strtable += "                            </table>																																				";
            strtable += "                        </td>";
            strtable += "                    </tr>	";
            strtable += "                </tbody>	";
            strtable += "            </table>	";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            strcc.Add(RepotManagerMailId);
            lstto.Add(MailId);
            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        public static bool MailMonthlyReportFormat_ByEmployee(MonthlyReportModel obj, string RepotManagerMailId, string MailId, string MonthYear, int EmpId, string Url_Scheme, string Url_Authority, int NewSystem)
        {
            string Url = "/Common/GenerateMonthlyReport?ApprovalStatus=1&MonthYear=" + MonthYear + "&EmpId=" + EmpId + "&ByMailUrl=Yes";
            string encryptedUrl = Url_Scheme + "://" + Url_Authority + QueryStringModule.Encrypt(Url);

            string Subject = "Monthly Report: Period " + obj.PeriodFrom + " to " + obj.PeriodTo + " - Verification";

            string strtable = "";
            strtable += "<style>																																									            ";
            strtable += ".bg-warning {																																						";
            strtable += "                    background-color: #d0d0da !important;																															";
            strtable += "            }																																										";
            strtable += "            table {																																									";
            strtable += "              border-collapse: collapse;																																			";
            strtable += "              border-spacing: 0;																																					";
            strtable += "            }																																										";
            strtable += "            table {																																									";
            strtable += "              max-width: 100%;																																						";
            strtable += "              background-color: transparent;																																		";
            strtable += "            }																																										";
            strtable += "            .table {																																								";
            strtable += "              width: 100%;																																							";
            strtable += "              margin-bottom: -1px;																																				    ";
            strtable += "            }																																										";
            strtable += "            																																										";
            strtable += "            .table thead > tr > th,																																					";
            strtable += "            .table tbody > tr > th,																																					";
            strtable += "            .table tfoot > tr > th,																																					";
            strtable += "            .table thead > tr > td,																																					";
            strtable += "            .table tbody > tr > td,																																					";
            strtable += "            .table tfoot > tr > td {																																				";
            strtable += "              padding: 8px;																																							";
            strtable += "              line-height: 1.428571429;																																				";
            strtable += "              vertical-align: top;																																					";
            strtable += "              border-top: 1px solid #dddddd;																																		";
            strtable += "            }																																										";
            strtable += "            																																										";
            strtable += "            .table thead > tr > th {																																				";
            strtable += "              vertical-align: bottom;																																				";
            strtable += "              border-bottom: 2px solid #dddddd;																																		";
            strtable += "            }																																										";
            strtable += "            																																										";
            strtable += "           																																									        ";
            strtable += "            																																										";
            strtable += "            .table .table {																																							";
            strtable += "              background-color: #ffffff;																																			";
            strtable += "            }																																										";
            strtable += "           																																									        ";
            strtable += "            .table-bordered {																																						";
            strtable += "              border: 1px solid #dddddd;																																			";
            strtable += "            }																																										";
            strtable += "            																																										";
            strtable += "            .table-bordered > thead > tr > th,																																		";
            strtable += "            .table-bordered > tbody > tr > th,																																		";
            strtable += "            .table-bordered > tfoot > tr > th,																																		";
            strtable += "            .table-bordered > thead > tr > td,																																		";
            strtable += "            .table-bordered > tbody > tr > td,																																		";
            strtable += "            .table-bordered > tfoot > tr > td {																																		";
            strtable += "              border: 1px solid black;																																			    ";
            strtable += "            }																																										";
            strtable += "            </style>																																								";

            strtable += "<table class='table table-bordered' style='width:1090px;' border='1'>																												";
            strtable += "    <tbody>																																								";
            strtable += "        <tr class='bg-warning'>																																			";
            strtable += "            <th style='width:100%;' colspan='6'>																														";
            strtable += "                Monthly Report: Period " + obj.PeriodFrom + " to " + obj.PeriodTo + " for Employee " + obj.EmpName + "																		";
            strtable += "            </th>																																						";
            strtable += "        </tr>																																							";
            strtable += "</table>																																								";
            if (NewSystem == 0)
            {
                strtable += "<table class='table table-bordered' style='width:1090px;' border='1'>																												";
                strtable += "    <tbody>																																								";
                strtable += "        <tr>																																							";
                strtable += "            <td>																																						";
                strtable += "                Total Days in Month																																		";
                strtable += "            </td>																																						";
                strtable += "            <td colspan='2'>																																			";
                strtable += "                " + obj.TotalDaysInMonth + "																																		";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                Sunday / Holiday (Days)																																	";
                strtable += "            </td>																																						";
                strtable += "            <td colspan='2'>																																			";
                strtable += "                " + obj.SundayHoliday + "																																			";
                strtable += "            </td>																																						";
                strtable += "        </tr>																																							";
                strtable += "        <tr>																																							";
                strtable += "            <td>																																						";
                strtable += "                Present Days (as per time)																																			";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                " + obj.PresentDay + "																																				";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                Leave (In Days)																																			";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                " + obj.Leave + "																																					";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                Not Updated																																	";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                " + obj.NotUpdated + "																																				";
                strtable += "            </td>																																						";
                strtable += "        </tr>																																							";
                strtable += "        <tr>																																							";
                strtable += "            <td>																																						";
                strtable += "                Total Time Required (min.)																																";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                " + obj.TotalTimeRequired + "																																		";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                Time Presense (min.) (as per time)																																	";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                " + obj.TimePresense + "																																			";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                Yet to Update (min.)																																	";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                " + obj.YetToUpdate + "																																				";
                strtable += "            </td>																																						";
                strtable += "        </tr>																																							";
                strtable += "        <tr>																																							";
                strtable += "            <td>																																						";
                strtable += "                Additional Time (min.)																																	";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                " + obj.AdditionalTime + "																																			";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                Additional Leave (Days)																																	";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                " + obj.AdditionalLeave + "																																			";
                strtable += "            </td>																																						";
                strtable += "            <td colspan='2'></td>																																		";
                strtable += "        </tr>																																							";
                strtable += "        <tr class='bg-warning'>																																			";
                strtable += "            <th style='width:100%;text-align:left;' colspan='6'>																										";
                strtable += "                Working																																					";
                strtable += "            </th>																																						";
                strtable += "        </tr>																																							";
                strtable += "        <tr>																																							";
                strtable += "            <td>																																						";
                strtable += "                No. of Task																																				";
                strtable += "            </td>																																						";
                strtable += "            <td colspan='2'>																																			";
                strtable += "                " + obj.NoOfTask + "																																				";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                Time Estimated (min.)																																	";
                strtable += "            </td>																																						";
                strtable += "            <td colspan='2'>																																			";
                strtable += "                " + obj.TimeEstimated + "																																			";
                strtable += "            </td>																																						";
                strtable += "        </tr>																																							";
                strtable += "        <tr>																																							";
                strtable += "            <td>																																						";
                strtable += "                Actual Time Spent (min.)																																";
                strtable += "            </td>																																						";
                strtable += "            <td colspan='2'>																																			";
                strtable += "                " + obj.ActualTimeSpent + "																																			";
                strtable += "            </td>																																						";
                strtable += "            <td>																																						";
                strtable += "                Performance (%)																																			";
                strtable += "            </td>																																						";
                strtable += "            <td colspan='2'>																																			";
                strtable += "                " + obj.Performance + "																																				";
                strtable += "            </td>																																						";
                strtable += "        </tr>																																							";
            }
            else
            {
                strtable += "            <table class='table table-bordered' style='width:1090px;' border='1'>																									";
                strtable += "                <tbody>		                                                                                                                                                    ";
                strtable += "                    <tr class='bg-warning'>                                                                                                                                        ";
                strtable += "                        <th style='width:100%;text-align:left;' colspan='6'>                                                                                                       ";
                strtable += "                            Attendance                                                                                                                                             ";
                strtable += "                        </th>                                                                                                                                                      ";
                strtable += "                    </tr>																																						    ";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Total Days in Month																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                " + obj.TotalDaysInMonth + "                                                                                                                                       ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Sunday																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                " + obj.Sunday + "                                                                                                                                          ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Company Holiday																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                " + obj.Company_Holiday + "                                                                                                                                          ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Holiday (Days) Allowed																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.Holiday_Allowed + "                                                                                                                                             ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            No of Days Present																																		";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.PresentDay + "                                                                                                                                                  ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Total Time Required (min.)																																	        ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.TotalTimeRequired + "                                                                                                                                             ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            Time Presence (min.)																																";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                " + obj.TimePresense + "                                                                                                                                      ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Additional Time Given (min.)																														";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                                          " + obj.AdditionalTime + "                                                                                                                 ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr class='bg-warning'>																																		";
                strtable += "                        <th style='width:100%;text-align:left;' colspan='6'>																										";
                strtable += "                            Work Performance                                                                                                                                       ";
                strtable += "                        </th>																																						";
                strtable += "                    </tr>																																							";

                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            % Last Month	                                                                                                                                            ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                           " + obj.Pre_Performance + "                                                                                                                    ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            No. of Day																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                          " + obj.PresentDayForTask + "                                                                                                                ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Time should be spent on Task (in min)																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                          " + obj.PresentDayForTask_Time + "                                                                                                                ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            No. of Task completed																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                           " + obj.NoOfTask + "                                                                                                                    ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Time required to complete the task (in min)																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                          " + obj.TimeEstimated + "                                                                                                                ";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																						";
                strtable += "                            Actual Time spent on Task (in min)																																	";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                          " + obj.ActualTimeSpent + "                                                                                                                ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
                strtable += "                    <tr>																																							";
                strtable += "                        <td>																																						";
                strtable += "                            % Performance																																			";
                strtable += "                        </td>																																						";
                strtable += "                        <td>																																			";
                strtable += "                                           " + obj.Performance + "                                                                                                                    ";
                strtable += "                        </td>																																						";
                strtable += "                    </tr>																																							";
            }
            if (NewSystem == 0)
            {
                strtable += "        <tr>																																							";
                strtable += "            <td colspan='6'>																																			";
                strtable += "                Significant Achievement / Contribution<br>																												";
                strtable += "                " + obj.SignificantAchievement + "																																	";
                strtable += "            </td>																																						";
                strtable += "        </tr>																																							";
            }
            strtable += "        <tr class='bg-warning'>																																			";
            strtable += "            <th style='width:100%;text-align:left;' colspan='6'>																										";
            strtable += "                Performance																																				";
            strtable += "            </th>																																						";
            strtable += "        </tr>																																							";
            if (NewSystem == 0)
            {
                strtable += "        <tr>																																							";
                strtable += "            <td style='width:100%;padding: 0px;border:unset;' colspan='6'>																														";
                strtable += "                <table class='table table-bordered' style='width:100%' border='1'>																									";
                strtable += "                    <tbody>																																				";
                strtable += "                        <tr>																																			";
                strtable += "                            <td style='border-top: unset;'>																																		";
                strtable += "                                &nbsp;																																	";
                strtable += "                            </td>																																		";
                strtable += "                            <td style='border-top: unset;text-align:center;'>																												";
                strtable += "                                <b>Goal</b>																																";
                strtable += "                            </td>																																		";
                strtable += "                            <td style='border-top: unset;text-align:center;'>																												";
                strtable += "                                <b>Achievement against Goal</b>																											";
                strtable += "                            </td>																																		";
                strtable += "                        </tr>																																			";
                strtable += "                        <tr>																																			";
                strtable += "                            <td>																																		";
                strtable += "                                Performance Measure 1																													";
                strtable += "                            </td>																																		";
                strtable += "                            <td>																																		";
                strtable += "                                " + obj.PerformanceMeasure1_Goal + "																												";
                strtable += "                            </td>																																		";
                strtable += "                            <td>																																		";
                strtable += "                                " + obj.PerformanceMeasure1_AgainstGoal + "																											";
                strtable += "                            </td>																																		";
                strtable += "                        </tr>																																			";
                strtable += "                        <tr>																																			";
                strtable += "                            <td>																																		";
                strtable += "                                Performance Measure 2																													";
                strtable += "                            </td>																																		";
                strtable += "                            <td>																																		";
                strtable += "                                " + obj.PerformanceMeasure2_Goal + "																												";
                strtable += "                            </td>																																		";
                strtable += "                            <td>																																		";
                strtable += "                                " + obj.PerformanceMeasure2_AgainstGoal + "																											";
                strtable += "                            </td>																																		";
                strtable += "                        </tr>																																			";
                strtable += "                        <tr>																																			";
                strtable += "                            <td>																																		";
                strtable += "                                Performance Measure 3																													";
                strtable += "                            </td>																																		";
                strtable += "                            <td>																																		";
                strtable += "                                " + obj.PerformanceMeasure3_Goal + "																												";
                strtable += "                            </td>																																		";
                strtable += "                            <td>																																		";
                strtable += "                                " + obj.PerformanceMeasure3_AgainstGoal + "																											";
                strtable += "                            </td>																																		";
                strtable += "                        </tr>																																			";
                strtable += "                        <tr>																																			";
                strtable += "                            <td>																																		";
                strtable += "                                Comments																																";
                strtable += "                            </td>																																		";
                strtable += "                            <td colspan='2'>																																		";
                strtable += "                                " + obj.Comments_Goal + "																															";
                strtable += "                            </td>																																		";
                strtable += "                        </tr>																																			";
                strtable += "                    </tbody>																																			";
                strtable += "                </table>																																				";
                strtable += "            </td>																																						";
                strtable += "        </tr>																																							";
            }
            strtable += "        <tr>																																							";
            strtable += "            <td colspan='6'>																																			";
            strtable += "                Comments<br>																																			";
            strtable += "                " + obj.DeveloperComments + "																																		";
            strtable += "            </td>																																						";
            strtable += "        </tr>																																							";

            strtable += "        <tr>																																							";
            strtable += "            <td colspan='6' style='text-align:center;'>																																			";
            strtable += "                <a href=" + encryptedUrl + " style='color:blue;' target='_blank'>Click here to take your action</a>                            						";
            strtable += "            </td>																																						";
            strtable += "        </tr>																																							";

            strtable += "    </tbody>																																							";
            strtable += "</table>																																								";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            if (!string.IsNullOrEmpty(MailId))
                strcc.Add(MailId);
            if (!string.IsNullOrEmpty(RepotManagerMailId))
                lstto.Add(RepotManagerMailId);
            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region OutTime Mail Report
        public static bool OutTimeMailReport(string Date, string Employee, string RepotManagerMailId, string AdminMailId, string EmpMailId,
            string Data_1, string Data_2, string Data_3, string Data_4, string Data_5, string Data_6, string Data_7, string Data_8, string Data_9, string Data_10, string Reviewer, string YetToStart)
        {

            string Subject = "Daily Report of " + Employee + ": " + Date;

            string strtable = "";
            strtable += "<table border='0' cellpadding='0' cellspacing='0' width='100%'>";
            strtable += "    <tbody>";
            strtable += "        <tr>";
            strtable += "            <td align='center'>";
            strtable += "                <div style='max-width: 600px; margin: 0 auto;'>";
            strtable += "                    <table border='0' cellpadding='0' cellspacing='0' width='100%'>";
            strtable += "                        <tbody>";
            strtable += "                            <tr>";
            strtable += "                                <td align='center' style='border: solid 1px #d7d7d7; background: #ffffff; background: #ffffff !important;'>";
            strtable += "                                    <table border='0' cellpadding='0' cellspacing='0' width='91%'>";
            strtable += "                                        <tbody>";
            strtable += "                                            <tr>";
            strtable += "                                                <td height='50' style='height: 50px;'>";
            strtable += "                                                    <div style='margin: 0; line-height: 1px;'>&nbsp;</div>";
            strtable += "                                                </td>";
            strtable += "                                            </tr>";
            strtable += "                                            <tr>";
            strtable += "                                                <td align='left'>";
            strtable += "                                                    <table border='1' cellpadding='0' cellspacing='0' class='MsoNormalTable' style='width:100.0%;border-collapse:collapse;' width='50%'>";
            strtable += "                                                        <tbody>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='width:20.0%;border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt' width='20%'>";
            strtable += "                                                                    <p><b>Task&nbsp;Completion<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='width:80.0%;border:solid black 1.0pt;border-left:none;padding:2.25pt 2.25pt 2.25pt 2.25pt' width='80%'>";
            strtable += "                                                                    <p>" + Data_1 + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Reason&nbsp;for&nbsp;non&nbsp;creation&nbsp;of&nbsp;task<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + Data_2 + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>%&nbsp;Performance&nbsp;/&nbsp;Required<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + Data_3 + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Reason&nbsp;for&nbsp;low&nbsp;performance<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + Data_4 + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Yet&nbsp;to&nbsp;Start<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + YetToStart + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Task&nbsp;In&nbsp;Progress<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + Data_5 + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Task&nbsp;Pending&nbsp;for&nbsp;Testing<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + Data_6 + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Task&nbsp;Pending&nbsp;for&nbsp;Live<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + Data_7 + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Task&nbsp;pending&nbsp;with&nbsp;reviewer<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + Reviewer + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>In&nbsp;Time<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + Data_8 + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Out&nbsp;Time<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + Data_9 + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Time&nbsp;Spent<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + Data_10 + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                        </tbody>";
            strtable += "                                                    </table>                                                   ";
            strtable += "                                                </td>";
            strtable += "                                            </tr>";
            strtable += "                                            <tr>";
            strtable += "                                                <td height='50' style='height: 50px;'>";
            strtable += "                                                    <div style='margin: 0; line-height: 1px;'>&nbsp;</div>";
            strtable += "                                                    <div style='margin: 20px 0; color: #232323; font-size: 12pt; line-height: 20px;font-style:italic;'>This is a system generated email. Please do not respond to it.</div>";
            strtable += "                                                </td>";
            strtable += "                                            </tr>";
            strtable += "                                        </tbody>";
            strtable += "                                    </table>";
            strtable += "                                </td>";
            strtable += "                            </tr>";
            strtable += "                        </tbody>";
            strtable += "                    </table>";
            strtable += "                </div>";
            strtable += "            </td>";
            strtable += "        </tr>";
            strtable += "    </tbody>";
            strtable += "</table>";





            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();

            if (RepotManagerMailId == AdminMailId)
            {
                lstto.Add(RepotManagerMailId);
                strcc.Add(EmpMailId);
            }
            else
            {
                lstto.Add(RepotManagerMailId);
                strcc.Add(EmpMailId);
                strcc.Add(AdminMailId);
            }

            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region page Name
        public static bool PageNameFormat_Employee(TaskDropDownPage obj, string AdminMailId, string EmpMailId)
        {

            string Subject = obj.PageName + " for Approval";
            string strtable = "";
            strtable += "<table border='0' cellpadding='0' cellspacing='0' width='100%'>";
            strtable += "    <tbody>";
            strtable += "        <tr>";
            strtable += "            <td align='center'>";
            strtable += "                <div style='max-width: 600px; margin: 0 auto;'>";
            strtable += "                    <table border='0' cellpadding='0' cellspacing='0' width='100%'>";
            strtable += "                        <tbody>";
            strtable += "                            <tr>";
            strtable += "                                <td align='center' style='border: solid 1px #d7d7d7; background: #ffffff; background: #ffffff !important;'>";
            strtable += "                                    <table border='0' cellpadding='0' cellspacing='0' width='91%'>";
            strtable += "                                        <tbody>";
            strtable += "                                            <tr>";
            strtable += "                                                <td height='50' style='height: 50px;'>";
            strtable += "                                                    <div style='margin: 0; line-height: 1px;'>&nbsp;</div>";
            strtable += "                                                </td>";
            strtable += "                                            </tr>";
            strtable += "                                            <tr>";
            strtable += "                                                <td align='left'>";
            strtable += "                                                    <table border='1' cellpadding='0' cellspacing='0' class='MsoNormalTable' style='width:100.0%;border-collapse:collapse;' width='50%'>";
            strtable += "                                                        <tbody>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='width:20.0%;border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt' width='20%'>";
            strtable += "                                                                    <p><b>Module<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='width:80.0%;border:solid black 1.0pt;border-left:none;padding:2.25pt 2.25pt 2.25pt 2.25pt' width='80%'>";
            strtable += "                                                                    <p>" + obj.ModuleName + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Sub&nbsp;Module<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.SubModuleName + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Page&nbsp;Name<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.PageName + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Drop&nbsp;Down<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfDropDown + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Text Box<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfTextbox + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>File&nbsp;Upload<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfFileUpload + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Radio&nbsp;Button<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfRadioButton + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Check&nbsp;Box<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfCheckBox + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Action&nbsp;Button<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfActionButton + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Popup<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.PopupName + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Page&nbsp;Image<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            if (!string.IsNullOrEmpty(obj.PageFileName))
            {
                strtable += "                                                               <p><a class='Pointer' style='color:blue;' href='" + obj.PageFileName + "' target='_blank'>View</a><o:p></o:p></p>";
            }
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Description<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.OtherNote + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                        </tbody>";
            strtable += "                                                    </table>                                                   ";
            strtable += "                                                </td>";
            strtable += "                                            </tr>";
            strtable += "                                            <tr>";
            strtable += "                                                <td height='50' style='height: 50px;'>";
            strtable += "                                                    <div style='margin: 0; line-height: 1px;'>&nbsp;</div>";
            strtable += "                                                    <div style='margin: 20px 0; color: #232323; font-size: 12pt; line-height: 20px;font-style:italic;'>This is a system generated email. Please do not respond to it.</div>";
            strtable += "                                                </td>";
            strtable += "                                            </tr>";
            strtable += "                                        </tbody>";
            strtable += "                                    </table>";
            strtable += "                                </td>";
            strtable += "                            </tr>";
            strtable += "                        </tbody>";
            strtable += "                    </table>";
            strtable += "                </div>";
            strtable += "            </td>";
            strtable += "        </tr>";
            strtable += "    </tbody>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            strcc.Add(EmpMailId);
            lstto.Add(AdminMailId);
            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        public static bool PageNameFormat_Admin(TaskDropDownPage obj, string AdminMailId, string EmpMailId, string Status, string Reason)
        {
            string Subject = obj.PageName + " - " + Status;
            string strtable = "";
            strtable += "<table border='0' cellpadding='0' cellspacing='0' width='100%'>";
            strtable += "    <tbody>";
            strtable += "        <tr>";
            strtable += "            <td align='center'>";
            strtable += "                <div style='max-width: 600px; margin: 0 auto;'>";
            strtable += "                    <table border='0' cellpadding='0' cellspacing='0' width='100%'>";
            strtable += "                        <tbody>";
            strtable += "                            <tr>";
            strtable += "                                <td align='center' style='border: solid 1px #d7d7d7; background: #ffffff; background: #ffffff !important;'>";
            strtable += "                                    <table border='0' cellpadding='0' cellspacing='0' width='91%'>";
            strtable += "                                        <tbody>";
            strtable += "                                            <tr>";
            strtable += "                                                <td height='50' style='height: 50px;'>";
            strtable += "                                                    <div style='margin: 0; line-height: 1px;'>&nbsp;</div>";
            strtable += "                                                </td>";
            strtable += "                                            </tr>";
            strtable += "                                            <tr>";
            strtable += "                                                <td align='left'>";
            strtable += "                                                    <table border='1' cellpadding='0' cellspacing='0' class='MsoNormalTable' style='width:100.0%;border-collapse:collapse;' width='50%'>";
            strtable += "                                                        <tbody>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='width:20.0%;border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt' width='20%'>";
            strtable += "                                                                    <p><b>Module<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='width:80.0%;border:solid black 1.0pt;border-left:none;padding:2.25pt 2.25pt 2.25pt 2.25pt' width='80%'>";
            strtable += "                                                                    <p>" + obj.ModuleName + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Sub&nbsp;Module<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.SubModuleName + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Page&nbsp;Name<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.PageName + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Drop&nbsp;Down<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfDropDown + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Text Box<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfTextbox + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>File&nbsp;Upload<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfFileUpload + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Radio&nbsp;Button<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfRadioButton + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Check&nbsp;Box<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfCheckBox + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Action&nbsp;Button<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.NoOfActionButton + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Popup<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.PopupName + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";
            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Page&nbsp;Image<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            if (!string.IsNullOrEmpty(obj.PageFileName))
            {
                strtable += "                                                               <p><a class='Pointer' style='color:blue;' href='" + obj.PageFileName + "' target='_blank'>View</a><o:p></o:p></p>";
            }
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";

            strtable += "                                                            <tr>";
            strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p><b>Description<o:p></o:p></b></p>";
            strtable += "                                                                </td>";
            strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
            strtable += "                                                                    <p>" + obj.OtherNote + "<o:p></o:p></p>";
            strtable += "                                                                </td>";
            strtable += "                                                            </tr>";

            if (!string.IsNullOrEmpty(Reason))
            {
                strtable += "                                                            <tr>";
                strtable += "                                                                <td style='border:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
                strtable += "                                                                    <p><b>Reason<o:p></o:p></b></p>";
                strtable += "                                                                </td>";
                strtable += "                                                                <td style='border-bottom:solid black 1.0pt;border-right:solid black 1.0pt;padding:2.25pt 2.25pt 2.25pt 2.25pt'>";
                strtable += "                                                                    <p>" + Reason + "<o:p></o:p></p>";
                strtable += "                                                                </td>";
                strtable += "                                                            </tr>";
            }


            strtable += "                                                        </tbody>";
            strtable += "                                                    </table>                                                   ";
            strtable += "                                                </td>";
            strtable += "                                            </tr>";
            strtable += "                                            <tr>";
            strtable += "                                                <td height='50' style='height: 50px;'>";
            strtable += "                                                    <div style='margin: 0; line-height: 1px;'>&nbsp;</div>";
            strtable += "                                                    <div style='margin: 20px 0; color: #232323; font-size: 12pt; line-height: 20px;font-style:italic;'>This is a system generated email. Please do not respond to it.</div>";
            strtable += "                                                </td>";
            strtable += "                                            </tr>";
            strtable += "                                        </tbody>";
            strtable += "                                    </table>";
            strtable += "                                </td>";
            strtable += "                            </tr>";
            strtable += "                        </tbody>";
            strtable += "                    </table>";
            strtable += "                </div>";
            strtable += "            </td>";
            strtable += "        </tr>";
            strtable += "    </tbody>";
            strtable += "</table>";



            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            strcc.Add(AdminMailId);
            lstto.Add(EmpMailId);
            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region Send Birthday By Mail
        public static bool SendBirthdayByMail(string EmpName, List<string> strTO, List<string> strCC, string FileName)
        {
            DateTime Today = System.DateTime.Now;
            IFormatProvider culture = new CultureInfo("en-GB", true);
            string Subject = "Happy Birthday!";
            string strtable = "";
            string File_Name = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_OtherDoc + @"\" + FileName;
            strtable += "<table border='0' cellpadding='0' cellspacing='0' style='width:100%;'>";
            strtable += "<tbody>";
            strtable += "    <tr>";
            strtable += "        <td style='padding:0cm 0cm 0cm 0cm;'>";
            strtable += "            <br>";
            strtable += "        </td>";
            strtable += "        <td style='width:375.0pt;padding:0cm 0cm 0cm 0cm;max-width:100%;' width='500'>";
            strtable += "            <table border='0' cellpadding='0' cellspacing='0' style='width:100%;border-collapse:collapse;'>";
            strtable += "                <tbody>";
            strtable += "                    <tr>";
            strtable += "                        <td style='border:inset #A41C2B 1.0pt;padding:0cm 0cm 0cm 0cm;'>";
            strtable += "                            <table border='0' cellpadding='0' cellspacing='0' style='width:100%;'>";
            strtable += "                                <tbody>";
            strtable += "                                   <tr>";
            strtable += "                                       <td style='padding:0cm 0cm 0cm 0cm;text-align:left;border-bottom: inset #A41C2B 1.0pt;'>";
            strtable += "                                           <p>";
            strtable += "                                               <img style='padding-left: 5px; width: 71px; height: 61px;' width='71' height='61' border='0' src='https://my.calibrewebsol.com/images/calibrelogo.png'>";
            strtable += "                                               <span style='font-size: 15px;font-style: italic;color: maroon;'>Calibre Websol Pvt. Ltd.</span>";
            strtable += "                                           </p>";
            strtable += "                                       </td>";
            strtable += "                                   </tr>";
            strtable += "                                    <tr>";
            strtable += "                                        <td style='padding:0cm 0cm 0cm 0cm;'>";
            strtable += "                                            <p>";
            strtable += "                                                <img style='width:700px;height:500px;' border='0' src='" + File_Name + "'>";
            strtable += "                                            </p>";
            strtable += "                                        </td>";
            strtable += "                                    </tr>";
            strtable += "                                    <tr>";
            strtable += "                                        <td style='background:#D5DCE4;padding:0cm 18.75pt 0cm 18.75pt;'>";
            strtable += "                                            <p>";
            strtable += "                                                <span style='color:black;'>&nbsp;</span>";
            strtable += "                                            </p>";
            strtable += "                                        </td>";
            strtable += "                                    </tr>";
            strtable += "                                    <tr>";
            strtable += "                                        <td style='background:#D5DCE4;padding:0cm 18.75pt 0cm 18.75pt;'>";
            strtable += "                                            <p style='text-align:justify;'>";
            strtable += "                                                <span style='font-size:10.5pt;color:black;'>";
            strtable += "                                                    Dear " + EmpName + ",";
            strtable += "                                                    <br><br>";
            strtable += "                                                     Here's wishing you a grand birthday and many more years of success, prosperity, health and happiness!";
            strtable += "                                                    <br><br>";
            strtable += "                                                    Regards,";
            strtable += "                                                    <br>";
            strtable += "                                                    Team Calibre Websol";
            strtable += "                                                </span>";
            strtable += "                                            </p>";
            strtable += "                                        </td>";
            strtable += "                                    </tr>";
            strtable += "                                    <tr>";
            strtable += "                                        <td style='background:#D5DCE4;padding:0cm 18.75pt 0cm 18.75pt;'>";
            strtable += "                                            <p>";
            strtable += "                                                <span style='color:black;'>&nbsp;</span>";
            strtable += "                                            </p>";
            strtable += "                                        </td>";
            strtable += "                                    </tr>";
            strtable += "                                </tbody>";
            strtable += "                            </table>";
            strtable += "                        </td>";
            strtable += "                    </tr>";
            strtable += "                </tbody>";
            strtable += "            </table>";
            strtable += "        </td>";
            strtable += "        <td style='padding:0cm 0cm 0cm 0cm;'><br></td>";
            strtable += "    </tr>";
            strtable += "</tbody>";
            strtable += "</table>";
            var MainSender = new MailingUtility();
            MainSender.Send(strTO, strCC, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region Send Salary Mail
        public static bool SendSalaryMail(string EmpName, string MonthName, string YearName, List<string> strTO, List<string> strCC, IList<string> FilePathList)
        {
            DateTime Today = System.DateTime.Now;
            IFormatProvider culture = new CultureInfo("en-GB", true);
            string Subject = "Salary Slip for the month of " + MonthName + " " + YearName + "";
            string strtable = "";

            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>Please find the attached file having Salary Slip for the month of " + MonthName + " " + YearName + ".</td></tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td><i>Tech Support Team</i></td></tr>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            MainSender.SendWithAttachment(strTO, strCC, Subject, strtable, FilePathList, null);
            return true;
        }
        #endregion
        

        #region Update Pending For Proposed For Live By Emp
        public static bool UpdatePendingForProposedForLiveByEmp(string AdminMailId, string VersionNo, string ModuleName, string EmpName, string EmpAdmin)
        {

            string Subject = "Submission for Live " + ModuleName + " V " + VersionNo;

            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpAdmin + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>A code of " + ModuleName + " having version number " + VersionNo + " is sent for live by " + EmpName + "." + "</td></tr>";
            strtable += "<tr><td><br />This is for your information and necessary action please.</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td>Tech Support</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>This is a system generated email.</td></tr>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            lstto.Add(AdminMailId);
            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region Update For Live Acceptance By mail Accept
        public static bool UpdateForLiveAcceptanceBymailAccept(string AdminMailId, string EmpMailId, string VersionNo_VersionNo, string ModuleName, string EmpName, string EmpAdmin)
        {
            string Subject = "Acceptance of Live for " + ModuleName + " V " + VersionNo_VersionNo;

            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>A code of " + ModuleName + " having version number " + VersionNo_VersionNo + " sent by you is accepted and live.</td></tr>";
            strtable += "<tr><td><br />This is for your information and necessary action please.</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td>Tech Support</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>This is a system generated email.</td></tr>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            lstto.Add(EmpMailId);
            strcc.Add(AdminMailId);

            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region Update For Live Acceptance By mail Reject
        public static bool UpdateForLiveAcceptanceBymailReject(string AdminMailId, string EmpMailId, string VersionNo_VersionNo, string ModuleName, string EmpName, string EmpAdmin)
        {
            string Subject = " Rejection for Live " + ModuleName + " V " + VersionNo_VersionNo;

            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>A code of " + ModuleName + " having version number " + VersionNo_VersionNo + " sent by you is rejected.</td></tr>";
            strtable += "<tr><td><br />This is for your information and necessary action please.</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td>Tech Support</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>This is a system generated email.</td></tr>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            lstto.Add(EmpMailId);
            strcc.Add(AdminMailId);

            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region Task Pending For Repository Emp
        public static bool PostTaskPendingForRepositoryEmp(string AdminMailId, string VersionNo, string ModuleName, string EmpName, string EmpAdmin)
        {

            string Subject = "Submission for Repository " + ModuleName + " V " + VersionNo;

            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpAdmin + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>A code of " + ModuleName + " having version number " + VersionNo + " is deposited in repository by " + EmpName + "." + "</td></tr>";
            strtable += "<tr><td><br />This is for your information and necessary action please.</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td>Tech Support</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>This is a system generated email.</td></tr>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            lstto.Add(AdminMailId);
            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region Update For Repository By mail Accept
        public static bool PostRepositoryAccept(string AdminMailId, string EmpMailId, string VersionNo_VersionNo, string ModuleName, string EmpName)
        {
            string Subject = "Acceptance of Repository for " + ModuleName + " V " + VersionNo_VersionNo;

            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>A code of " + ModuleName + " having version number " + VersionNo_VersionNo + " deposited by you in repository is found & accepted.</td></tr>";
            strtable += "<tr><td><br />This is for your information and necessary action please.</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td>Tech Support</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>This is a system generated email.</td></tr>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            lstto.Add(EmpMailId);
            strcc.Add(AdminMailId);

            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region Update For Repository By mail Reject
        public static bool PostRepositoryReject(string AdminMailId, string EmpMailId, string VersionNo_VersionNo, string ModuleName, string EmpName, string RejectReason)
        {
            string Subject = "Rejection for Repository " + ModuleName + " V " + VersionNo_VersionNo;

            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td></tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>A code of " + ModuleName + " having version number " + VersionNo_VersionNo + " deposited by you in repository is not accepted due to <i>" + RejectReason + "<i>. Please take corrective action and resubmit the same.</td></tr>";
            strtable += "<tr><td><br />This is for your information and necessary action please.</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td>Tech Support</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>This is a system generated email.</td></tr>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            lstto.Add(EmpMailId);
            strcc.Add(AdminMailId);

            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion



        #region Mail Fire On Task Fail L1
        public static bool MailFireOnTaskFail_L1(string AdminMailId, string EmpMailId, string EmpName, int TaskId, string Comment)
        {
            string Subject = "Testing Fail for Task Id " + TaskId + " Level 1";

            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>Task Id " + TaskId + " is failed during testing at Level 1 due to <i>" + Comment + "</i>. Please take corrective action accordingly and resubmit the same.</td></tr>";
            strtable += "<tr><td><br />This is for your information and necessary action please.</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td>Tech Support</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>This is a system generated email.</td></tr>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            lstto.Add(EmpMailId);
            strcc.Add(AdminMailId);

            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion

        #region Mail Fire On Task Fail L2
        public static bool MailFireOnTaskFail_L2(string AdminMailId, string EmpMailId, string EmpName, int TaskId, string Comment)
        {
            string Subject = "Testing Fail for Task Id " + TaskId + " Level 2";

            string strtable = "";
            strtable += "<table>";
            strtable += "<tr><td>Dear " + EmpName + "</td>  </tr>";
            strtable += "<tr><td><br /></td>  </tr>";
            strtable += "<tr><td>Task Id " + TaskId + " is failed during testing at Level 2 due to <i>" + Comment + "<i>. Please check it again.</td></tr>";
            strtable += "<tr><td><br />This is for your information and necessary action please.</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>Regards,<br /></td></tr>";
            strtable += "<tr><td>Tech Support</td></tr>";
            strtable += "<tr><td><br /></td></tr>";
            strtable += "<tr><td>This is a system generated email.</td></tr>";
            strtable += "</table>";

            var MainSender = new MailingUtility();
            List<string> strcc = new List<string>();
            List<string> lstto = new List<string>();
            lstto.Add(AdminMailId);
            strcc.Add(EmpMailId);

            MainSender.Send(lstto, strcc, Subject, strtable, true, null);
            return true;
        }
        #endregion
    }
}