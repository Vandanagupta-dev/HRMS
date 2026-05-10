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
using HRModel.Admin;

namespace HR.DBService.Repositories
{
    public class UserInfoRepository
    {
        IFormatProvider culture = new CultureInfo("en-GB", true);
        public List<EMpProfileList> GetEmpListtoAdmin(int userType, int Status, int EMpId, int RestrictCommunication)
        {
            List<EMpProfileList> emplist = new List<EMpProfileList>();
            using (var db = new HRDataEntities())
            {
                if (EMpId == 0)
                {
                    emplist = (from s in db.tbl_UserDetail.Where(x => x.UserType == userType && (Status == -1 || x.InJob == Status) && (RestrictCommunication == -1 || (x.RestrictCommunication == null ? 0 : x.RestrictCommunication) == RestrictCommunication)).OrderBy(x => x.EmpName).ToList()
                               select new EMpProfileList
                               {
                                   EmpId = s.EmpId,
                                   userType = Convert.ToInt32(s.UserType),
                                   EmpName = Convert.ToString(s.UserType) == "4" ? SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(s.Title)) : SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(s.Title)) + " " + s.EmpName,//+" (Emp Code: "+s.EmpCode+")",
                                   EmpCode = s.EmpCode,
                                   JoiningDate = s.JoiningDate != null ? Convert.ToDateTime(s.JoiningDate, culture).ToString("dd/MM/yyyy") : "",
                                   userTypeName = db.tbl_LoginUesrType.Where(x => x.LTId == s.UserType).FirstOrDefault().UserType,
                                   MobileNo = s.MobileNo,
                                   CurrentAddress = db.tbl_UserAddressDetail.Where(x => x.EmpId == s.EmpId && x.AddressType == "Current Address").Select(x => x.Address).FirstOrDefault(),
                                   PermanentAddress = db.tbl_UserAddressDetail.Where(x => x.EmpId == s.EmpId && x.AddressType == "Permanent Address").Select(x => x.Address).FirstOrDefault(),
                                   RelievingDate = db.tbl_EmpResignationDetail.Where(x => x.EmpId == s.EmpId).Select(x => x.RelievingDate).FirstOrDefault(),
                                   RestrictCommunication = (s.RestrictCommunication == null ? 0 : s.RestrictCommunication)
                               }).ToList();
                }
                else
                {
                    emplist = (from s in db.tbl_UserDetail.Where(x => x.UserType == userType && (Status == -1 || x.InJob == Status) && (RestrictCommunication == -1 || (x.RestrictCommunication == null ? 0 : x.RestrictCommunication) == RestrictCommunication) && x.EmpId == EMpId).OrderBy(x => x.EmpName).ToList()
                               select new EMpProfileList
                               {
                                   EmpId = s.EmpId,
                                   userType = Convert.ToInt32(s.UserType),
                                   EmpName = Convert.ToString(s.UserType) == "4" ? SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(s.Title)) : SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(s.Title)) + " " + s.EmpName,// + " (Emp Code: " + s.EmpCode + ")",
                                   EmpCode = s.EmpCode,
                                   JoiningDate = s.JoiningDate != null ? Convert.ToDateTime(s.JoiningDate, culture).ToString("dd/MM/yyyy") : "",
                                   userTypeName = db.tbl_LoginUesrType.Where(x => x.LTId == s.UserType).FirstOrDefault().UserType,
                                   MobileNo = s.MobileNo,
                                   CurrentAddress = db.tbl_UserAddressDetail.Where(x => x.EmpId == s.EmpId && x.AddressType == "Current Address").Select(x => x.Address).FirstOrDefault(),
                                   PermanentAddress = db.tbl_UserAddressDetail.Where(x => x.EmpId == s.EmpId && x.AddressType == "Permanent Address").Select(x => x.Address).FirstOrDefault(),
                                   RelievingDate = db.tbl_EmpResignationDetail.Where(x => x.EmpId == s.EmpId).Select(x => x.RelievingDate).FirstOrDefault(),
                                   RestrictCommunication = (s.RestrictCommunication == null ? 0 : s.RestrictCommunication)
                               }).ToList();
                }

            }
            return emplist;
        }
        #region Profile
        public ProfileModel GetUserCompleteData(int UserID)
        {
            ProfileModel obj = new ProfileModel();
            obj.CuserAddresLists = new List<CuserAddresList>();
            obj.CuserBankLists = new List<CuserBankList>();
            obj.CuserEducationLists = new List<CuserEducationList>();
            obj.CuserFamilyLists = new List<CuserFamilyList>();
            obj.CuserOtherLists = new List<CuserOtherList>();
            obj.CuserWorkExpLists = new List<CuserWorkExpList>();
            using (var db = new HRDataEntities())
            {
                #region user basic detail
                var Data = db.tbl_UserDetail.Where(x => x.EmpId == UserID).FirstOrDefault();
                obj.EmpId = Data.EmpId;
                obj.Title = Convert.ToInt32(Data.Title);
                obj.EmpCode = Data.EmpCode;
                obj.LoginId = db.tbl_LoginMaster.Where(x => x.EmpId == UserID).FirstOrDefault().LoginId;
                obj.Name = Data.EmpName;
                //obj.FatherName = Data.FatherName;
                //obj.MotherName = Data.MotherName;
                obj.DateOfBirth = Data.BirthDate == null ? null : Convert.ToDateTime(Data.BirthDate, culture).ToString("dd/MM/yyyy");
                obj.MaritalStatus = Convert.ToInt32(Data.MaritalStatus);
                obj.Gender = Convert.ToInt32(Data.Gender);
                obj.MobileNo = Data.MobileNo.ToString();
                obj.AltMobileNo = Data.AlternateMobileNo == null ? null : Data.AlternateMobileNo.ToString();
                obj.StdCode = Data.StdCode;
                obj.TeleNo = Data.TeleNo;
                obj.EmgConNo = Data.EmgConNo;
                obj.ParMailId = Data.PersonalEmailId;
                obj.CurAddress = Data.CurrentAddress;
                obj.PerAddress = Data.PermanentAddress;
                obj.Department = Convert.ToInt32(Data.DepartmentId);
                obj.Designation = Convert.ToInt32(Data.DesignationId);
                obj.DOJ = Data.JoiningDate == null ? null : Convert.ToDateTime(Data.JoiningDate, culture).ToString("dd/MM/yyyy");
                obj.AsPerLatterJoiningDate = Data.AsPerLatterJoiningDate == null ? null : Convert.ToDateTime(Data.AsPerLatterJoiningDate, culture).ToString("dd/MM/yyyy");
                obj.DesignationEffectDate = Data.EffectiveDesignationDate == null ? null : Convert.ToDateTime(Data.EffectiveDesignationDate, culture).ToString("dd/MM/yyyy");
                obj.OfficeMailId = Data.OfficialEmailId;
                obj.CommunicationEmailId = Data.CommunicationEmailId;
                //obj.BankName = Data.BankName;
                //obj.HusbandName = Data.HusbandName;
                //obj.AccountNo = Data.AccountNo;
                //obj.IfscCode = Data.IFSCcode;
                //obj.BankAddress = Data.BankAddress;
                //obj.UANNo = Data.UAN_NO;
                //obj.MemberId = Data.MemberId;
                //obj.ESICNo = Data.ESIC_No;
                //obj.PAN = Data.PanNo.ToUpper();
                //obj.AadhaarNo = Data.AadhaarNo;
                obj.Experience = Convert.ToInt32(Data.Experience);
                obj.ProfilePic = Data.UserImage;
                obj.ProfilePicLoc = (Data.UserImage == "" || Data.UserImage == null) ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_ProfileImage + "/" + Data.UserImage;
                obj.UniquePin = Data.UniquePin;

                obj.RelievingDate = db.tbl_EmpResignationDetail.Where(x => x.EmpId == Data.EmpId).Select(x => x.RelievingDate).FirstOrDefault();
                obj.RelievingDateAsPerLetter = db.tbl_EmpResignationDetail.Where(x => x.EmpId == Data.EmpId).Select(x => x.RelievingDateAsPerLetter).FirstOrDefault();
                #endregion
                #region user bank list
                var bankLists = db.tbl_UserBankDetail.Where(x => x.EmpId == UserID).ToList();
                if (bankLists != null && bankLists.Count > 0)
                {
                    foreach (var s in bankLists)
                    {
                        CuserBankList t = new CuserBankList()
                        {
                            AccountNo = s.AccountNo,
                            BankAddress = s.BankAddress,
                            BankName = s.BankName,
                            IFSCCode = s.IFSCCode,
                            ApprovedBy = (s.ApprovedBy != null && s.ApprovedBy > 0) ? db.tbl_UserDetail.Where(z => z.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                            ApproveDate = (s.ApproveDate != null) ? Convert.ToDateTime(s.ApproveDate, culture).ToString("dd/MM/yyyy") : "",
                            RefDocument = s.RefDocument == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Bank + "/" + s.RefDocument,
                        };
                        obj.CuserBankLists.Add(t);
                    }
                }
                #endregion
                #region user Address list
                var AddressLists = db.tbl_UserAddressDetail.Where(x => x.EmpId == UserID).ToList();
                if (AddressLists != null && AddressLists.Count > 0)
                {
                    foreach (var s in AddressLists)
                    {
                        CuserAddresList t = new CuserAddresList()
                        {
                            AddressType = s.AddressType,
                            Address = s.Address,
                            ApprovedBy = (s.ApprovedBy != null && s.ApprovedBy > 0) ? db.tbl_UserDetail.Where(z => z.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                            ApproveDate = (s.ApproveDate != null) ? Convert.ToDateTime(s.ApproveDate, culture).ToString("dd/MM/yyyy") : "",
                            RefDocument = s.RefDocument == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.RefDocument,
                        };
                        obj.CuserAddresLists.Add(t);
                    }
                }
                #endregion
                #region user Other list
                var OtherLists = db.tbl_UserOtherDetail.Where(x => x.EmpId == UserID).ToList();
                if (OtherLists != null && OtherLists.Count > 0)
                {
                    foreach (var s in OtherLists)
                    {
                        CuserOtherList t = new CuserOtherList()
                        {
                            DetailTypeId = Convert.ToInt32(s.DetailTypeId),
                            DetailType = s.DetailType,
                            DetailTypeName = db.tbl_OtherDetailType.Where(z => z.Id == s.DetailTypeId).FirstOrDefault().TypeName,
                            ApprovedBy = (s.ApprovedBy != null && s.ApprovedBy > 0) ? db.tbl_UserDetail.Where(z => z.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                            ApproveDate = (s.ApproveDate != null) ? Convert.ToDateTime(s.ApproveDate, culture).ToString("dd/MM/yyyy") : "",
                            RefDocument = s.RefDocument == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.RefDocument,
                        };
                        obj.CuserOtherLists.Add(t);
                    }
                }
                #endregion
                #region user Family list
                var familyLists = db.tbl_UserFamilyDetail.Where(x => x.EmpId == UserID).ToList();
                if (familyLists != null && familyLists.Count > 0)
                {
                    foreach (var s in familyLists)
                    {
                        CuserFamilyList t = new CuserFamilyList()
                        {
                            Relation = s.Relation,
                            Name = s.Name,
                            MobileNo = s.MobileNo,
                            AdharNo = s.AdharNo,
                        };
                        obj.CuserFamilyLists.Add(t);
                    }
                }
                #endregion
                #region user Education list
                var EduLists = db.tbl_EducationDetail.Where(x => x.EmpId == UserID).ToList();
                if (EduLists != null && EduLists.Count > 0)
                {
                    foreach (var s in EduLists)
                    {
                        CuserEducationList t = new CuserEducationList()
                        {
                            EducationType = Convert.ToInt32(s.EducationType),
                            EducationTypeName = db.tbl_EducationTypeMaster.Where(z => z.ETId == s.EducationType).FirstOrDefault().EducationType,
                            Qualification = Convert.ToInt32(s.Qualification),
                            QualificationName = db.tbl_QualificationMaster.Where(z => z.QId == s.Qualification).FirstOrDefault().Qualification,
                            Stream = s.Stream,
                            Marks = s.Marks.ToString(),
                            PassingYear = Convert.ToInt32(s.PassingYear),
                            InstituteName = s.InstituteName,
                            FullMarks = s.FullMarks,
                            Document = s.Document == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.Document,
                        };
                        obj.CuserEducationLists.Add(t);
                    }
                }
                #endregion
                #region user Work Exp. list
                var expists = db.tbl_EmployeeEmploymentService.Where(x => x.EmpId == UserID).ToList();
                if (expists != null && expists.Count > 0)
                {
                    foreach (var s in expists)
                    {
                        CuserWorkExpList t = new CuserWorkExpList()
                        {
                            CompanyName = s.CompanyName,
                            Comments = s.Comments,
                            Designation = s.Designation,
                            FromDate = s.FromDate != null ? Convert.ToDateTime(s.FromDate, culture).ToString("dd/MM/yyyy") : "",
                            ToDate = s.ToDate != null ? Convert.ToDateTime(s.ToDate, culture).ToString("dd/MM/yyyy") : "",
                            CompanyAddress = s.CompanyAddress,
                            CompanyContactNo = s.CompanyContactNo,
                            ReasonToLeave = s.ReasonToLeave,
                            AnnualCTC = s.AnnualCTC,
                            GrossMonthlySalary = s.GrossMonthlySalary,
                            NetMonthlySalary = s.NetMonthlySalary,
                            ExprienceLatter = s.ExprienceLatter != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.ExprienceLatter : "",
                            OfferLater = s.ExprienceLatter != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.OfferLater : "",
                            LastMonthSalarySlip = s.ExprienceLatter != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.LastMonthSalarySlip : "",
                            ReleavingLatter = s.ExprienceLatter != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.ReleavingLatter : "",
                            NoDocReason = s.NoDocReason,
                            ApprovedBy = (s.ApprovedBy != null && s.ApprovedBy > 0) ? db.tbl_UserDetail.Where(z => z.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                            ApproveDate = (s.ApproveDate != null) ? Convert.ToDateTime(s.ApproveDate, culture).ToString("dd/MM/yyyy") : "",
                            Duration = db.GetDateDiffINYearMonth(s.FromDate, s.ToDate).Select(x => x.Diff).FirstOrDefault(),
                        };
                        obj.CuserWorkExpLists.Add(t);
                    }

                }
                #endregion
                return obj;
            }
        }


        public void UpdateProfilePics(int EmpId)
        {
            using (var db = new HRDataEntities())
            {
                var Profile = db.tbl_EmployeeDocumetCheck.Where(x => x.EmpId == EmpId && x.DocFile == 10).FirstOrDefault();
                if (Profile != null)
                {
                    Profile.DocUploaded = "Yes";
                    db.Entry(Profile).State = EntityState.Modified;
                    db.SaveChanges();
                }
            }

        }

        public int UpdateUserProfile(ProfileModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            try
            {
                using (var db = new HRDataEntities())
                {
                    var Data = db.tbl_UserDetail.Where(x => x.EmpId == UserID).FirstOrDefault();
                    var Data1 = db.tbl_LoginMaster.Where(x => x.EmpId == UserID).FirstOrDefault();
                    tbl_UserDetail Update = new tbl_UserDetail();
                    tbl_ProfileChangeHistory History = new tbl_ProfileChangeHistory();
                    #region LoginId Change
                    if (obj.LoginId != Data1.LoginId)
                    {
                        var D1 = db.tbl_LoginMaster.Where(x => x.LoginId == obj.LoginId).FirstOrDefault();
                        if (D1 != null)
                        {
                            Id = 1;
                            //TempData["Msg"] = "Login Id already exist";
                            //return RedirectToAction("ProfileUpdate", "Common");
                        }
                        else
                        {
                            var D2 = db.tbl_LoginMaster.Where(x => x.EmpId == UserID).FirstOrDefault();



                            D2.LoginId = obj.LoginId;
                            D2.UpdateBy = UserID;
                            D2.UpdateDate = DateTime.Now;
                            D2.IpAddress = IpAddress;

                            History.EmpId = UserID;
                            History.ChnageName = "LoginId";
                            History.ChangeValue = Data1.LoginId;
                            History.CreateBy = UserID;
                            History.CreateDate = DateTime.Now;
                            History.IpAddress = IpAddress;
                            db.tbl_ProfileChangeHistory.Add(History);

                            db.SaveChanges();
                        }
                    }
                    #endregion
                    #region Other Data Update
                    if (Id != 1)
                    {
                        if (obj.Title != Data.Title)
                            Data.Title = obj.Title;
                        if (obj.Name != Data.EmpName)
                            Data.EmpName = obj.Name;
                        if (Convert.ToDateTime(obj.DateOfBirth, culture).ToString("dd/MM/yyyy") != Convert.ToDateTime(Data.BirthDate, culture).ToString("dd/MM/yyyy"))
                            Data.BirthDate = Convert.ToDateTime(obj.DateOfBirth, culture);
                        if (obj.MaritalStatus != Data.MaritalStatus)
                            Data.MaritalStatus = obj.MaritalStatus;
                        if (obj.Gender != Data.Gender)
                            Data.Gender = obj.Gender;
                        if (Data.MobileNo != Convert.ToInt64(obj.MobileNo))
                        {
                            History.ChnageName = "MobileNo";
                            History.ChangeValue = obj.MobileNo;
                            History.CreateBy = UserID;
                            History.CreateDate = DateTime.Now;
                            History.IpAddress = IpAddress;
                            History.EmpId = RandomCreation.ChnageNullableToInt(UserID);
                            db.tbl_ProfileChangeHistory.Add(History);
                            db.SaveChanges();
                            Data.MobileNo = Convert.ToInt64(obj.MobileNo);
                        }
                        if (obj.AltMobileNo != Data.AlternateMobileNo)
                        {
                            History.ChnageName = "AltMobileNo";
                            History.ChangeValue = obj.AltMobileNo;
                            History.EmpId = RandomCreation.ChnageNullableToInt(UserID);
                            History.CreateBy = UserID;
                            History.CreateDate = DateTime.Now;
                            History.IpAddress = IpAddress;
                            db.tbl_ProfileChangeHistory.Add(History);
                            db.SaveChanges();
                            Data.AlternateMobileNo = obj.AltMobileNo;
                        }
                        if (obj.StdCode != Data.StdCode)
                            Data.StdCode = obj.StdCode;
                        if (obj.TeleNo != Data.TeleNo)
                            Data.TeleNo = obj.TeleNo;
                        if (obj.EmgConNo != Data.EmgConNo)
                            Data.EmgConNo = obj.EmgConNo;
                        if (obj.ParMailId != Data.PersonalEmailId)
                            Data.PersonalEmailId = obj.ParMailId;
                        if (obj.CurAddress != Data.CurrentAddress)
                            Data.CurrentAddress = obj.CurAddress;
                        if (obj.PerAddress != Data.PermanentAddress)
                            Data.PermanentAddress = obj.PerAddress;
                        if (Convert.ToDateTime(obj.DOJ, culture).ToString("dd/MM/yyyy") != Convert.ToDateTime(Data.JoiningDate, culture).ToString("dd/MM/yyyy"))
                            Data.JoiningDate = Convert.ToDateTime(obj.DOJ, culture);
                        if (Convert.ToDateTime(obj.AsPerLatterJoiningDate, culture).ToString("dd/MM/yyyy") != Convert.ToDateTime(Data.AsPerLatterJoiningDate, culture).ToString("dd/MM/yyyy"))
                            Data.AsPerLatterJoiningDate = Convert.ToDateTime(obj.AsPerLatterJoiningDate, culture);
                        if (Convert.ToDateTime(obj.DesignationEffectDate, culture).ToString("dd/MM/yyyy") != Convert.ToDateTime(Data.EffectiveDesignationDate, culture).ToString("dd/MM/yyyy"))
                            Data.EffectiveDesignationDate = Convert.ToDateTime(obj.DesignationEffectDate, culture);
                        if (obj.OfficeMailId != Data.OfficialEmailId)
                            Data.OfficialEmailId = obj.OfficeMailId;
                        if (obj.CommunicationEmailId != Data.CommunicationEmailId)
                            Data.CommunicationEmailId = obj.CommunicationEmailId;
                        //if (obj.BankName != Data.BankName)
                        //    Data.BankName = obj.BankName;
                        //if (obj.AccountNo != Data.AccountNo)
                        //    Data.AccountNo = obj.AccountNo;
                        //if (obj.IfscCode != Data.IFSCcode)
                        //    Data.IFSCcode = obj.IfscCode;
                        //if (obj.BankAddress != Data.BankAddress)
                        //    Data.BankAddress = obj.BankAddress;
                        //if (obj.UANNo != Update.UAN_NO)
                        //    Update.UAN_NO = obj.UANNo;
                        //if (obj.PAN != Data.PanNo)
                        //    Data.PanNo = obj.PAN;
                        //if (obj.MemberId != Data.MemberId)
                        //    Data.MemberId = obj.MemberId;
                        //if (obj.ESICNo != Data.ESIC_No)
                        //    Data.ESIC_No = obj.ESICNo;
                        if (obj.Experience != Data.Experience)
                            Data.Experience = obj.Experience;
                        if (obj.ProfilePic != null)
                            Data.UserImage = obj.ProfilePic;
                        //if (obj.AadhaarNo != Data.AadhaarNo)
                        //{
                        //    History.ChnageName = "AadhaarNo";
                        //    History.ChangeValue = obj.AadhaarNo;
                        //    History.EmpId = RandomCreation.ChnageNullableToInt(UserID);
                        //    History.CreateBy = UserID;
                        //    History.CreateDate = DateTime.Now;
                        //    History.IpAddress = IpAddress;
                        //    db.tbl_ProfileChangeHistory.Add(History);
                        //    db.SaveChanges();
                        //    Data.AadhaarNo = obj.AadhaarNo;
                        //}
                        db.Entry(Data).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                    #endregion

                }
            }
            catch
            {
                Id = 2;

            }
            return Id;
        }
        public int UpdateUserProfileAdmin(ProfileModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            try
            {
                using (var db = new HRDataEntities())
                {
                    var Data = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId).FirstOrDefault();
                    var Data1 = db.tbl_LoginMaster.Where(x => x.EmpId == obj.EmpId).FirstOrDefault();
                    tbl_UserDetail Update = new tbl_UserDetail();
                    tbl_ProfileChangeHistory History = new tbl_ProfileChangeHistory();
                    #region LoginId Change
                    if (obj.LoginId != Data1.LoginId)
                    {
                        var D1 = db.tbl_LoginMaster.Where(x => x.LoginId == obj.LoginId).FirstOrDefault();
                        if (D1 != null)
                        {
                            Id = 1;
                            //TempData["Msg"] = "Login Id already exist";
                            //return RedirectToAction("ProfileUpdate", "Common");
                        }
                        else
                        {
                            var D2 = db.tbl_LoginMaster.Where(x => x.EmpId == obj.EmpId).FirstOrDefault();



                            D2.LoginId = obj.LoginId;
                            D2.UpdateBy = UserID;
                            D2.UpdateDate = DateTime.Now;
                            D2.IpAddress = IpAddress;

                            History.EmpId = obj.EmpId;
                            History.ChnageName = "LoginId";
                            History.ChangeValue = Data1.LoginId;
                            History.CreateBy = UserID;
                            History.CreateDate = DateTime.Now;
                            History.IpAddress = IpAddress;
                            db.tbl_ProfileChangeHistory.Add(History);

                            db.SaveChanges();
                        }
                    }
                    #endregion
                    #region Other Data Update
                    if (Id != 1)
                    {
                        if (obj.Title != Data.Title)
                            Data.Title = obj.Title;
                        if (obj.Name != Data.EmpName)
                            Data.EmpName = obj.Name;
                        if (Convert.ToDateTime(obj.DateOfBirth, culture).ToString("dd/MM/yyyy") != Convert.ToDateTime(Data.BirthDate, culture).ToString("dd/MM/yyyy"))
                            Data.BirthDate = Convert.ToDateTime(obj.DateOfBirth, culture);
                        if (obj.MaritalStatus != Data.MaritalStatus)
                            Data.MaritalStatus = obj.MaritalStatus;
                        if (obj.Gender != Data.Gender)
                            Data.Gender = obj.Gender;
                        if (Data.MobileNo != Convert.ToInt64(obj.MobileNo))
                        {
                            History.ChnageName = "MobileNo";
                            History.ChangeValue = obj.MobileNo;
                            History.CreateBy = UserID;
                            History.CreateDate = DateTime.Now;
                            History.IpAddress = IpAddress;
                            History.EmpId = RandomCreation.ChnageNullableToInt(obj.EmpId);
                            db.tbl_ProfileChangeHistory.Add(History);
                            db.SaveChanges();
                            Data.MobileNo = Convert.ToInt64(obj.MobileNo);
                        }
                        if (obj.AltMobileNo != Data.AlternateMobileNo)
                        {
                            History.ChnageName = "AltMobileNo";
                            History.ChangeValue = obj.AltMobileNo;
                            History.EmpId = RandomCreation.ChnageNullableToInt(obj.EmpId);
                            History.CreateBy = UserID;
                            History.CreateDate = DateTime.Now;
                            History.IpAddress = IpAddress;
                            db.tbl_ProfileChangeHistory.Add(History);
                            db.SaveChanges();
                            Data.AlternateMobileNo = obj.AltMobileNo;
                        }
                        if (obj.StdCode != Data.StdCode)
                            Data.StdCode = obj.StdCode;
                        if (obj.TeleNo != Data.TeleNo)
                            Data.TeleNo = obj.TeleNo;
                        if (obj.EmgConNo != Data.EmgConNo)
                            Data.EmgConNo = obj.EmgConNo;
                        if (obj.ParMailId != Data.PersonalEmailId)
                            Data.PersonalEmailId = obj.ParMailId;
                        if (obj.CurAddress != Data.CurrentAddress)
                            Data.CurrentAddress = obj.CurAddress;
                        if (obj.PerAddress != Data.PermanentAddress)
                            Data.PermanentAddress = obj.PerAddress;
                        if (Convert.ToDateTime(obj.DOJ, culture).ToString("dd/MM/yyyy") != Convert.ToDateTime(Data.JoiningDate, culture).ToString("dd/MM/yyyy"))
                            Data.JoiningDate = Convert.ToDateTime(obj.DOJ, culture);
                        if (Convert.ToDateTime(obj.AsPerLatterJoiningDate, culture).ToString("dd/MM/yyyy") != Convert.ToDateTime(Data.AsPerLatterJoiningDate, culture).ToString("dd/MM/yyyy"))
                            Data.AsPerLatterJoiningDate = Convert.ToDateTime(obj.AsPerLatterJoiningDate, culture);
                        if (Convert.ToDateTime(obj.DesignationEffectDate, culture).ToString("dd/MM/yyyy") != Convert.ToDateTime(Data.EffectiveDesignationDate, culture).ToString("dd/MM/yyyy"))
                            Data.EffectiveDesignationDate = Convert.ToDateTime(obj.DesignationEffectDate, culture);
                        if (obj.OfficeMailId != Data.OfficialEmailId)
                            Data.OfficialEmailId = obj.OfficeMailId;

                        if (obj.CommunicationEmailId != Data.CommunicationEmailId)
                            Data.CommunicationEmailId = obj.CommunicationEmailId;

                        if (obj.Department != Data.DepartmentId)
                            Data.DepartmentId = obj.Department;

                        if (obj.Designation != Data.DesignationId)
                            Data.DesignationId = obj.Designation;

                        //if (obj.BankName != Data.BankName)
                        //    Data.BankName = obj.BankName;
                        //if (obj.AccountNo != Data.AccountNo)
                        //    Data.AccountNo = obj.AccountNo;
                        //if (obj.IfscCode != Data.IFSCcode)
                        //    Data.IFSCcode = obj.IfscCode;
                        //if (obj.BankAddress != Data.BankAddress)
                        //    Data.BankAddress = obj.BankAddress;
                        //if (obj.UANNo != Update.UAN_NO)
                        //    Update.UAN_NO = obj.UANNo;
                        //if (obj.PAN != Data.PanNo)
                        //    Data.PanNo = obj.PAN;
                        //if (obj.MemberId != Data.MemberId)
                        //    Data.MemberId = obj.MemberId;
                        //if (obj.ESICNo != Data.ESIC_No)
                        //    Data.ESIC_No = obj.ESICNo;
                        if (obj.Experience != Data.Experience)
                            Data.Experience = obj.Experience;
                        if (obj.ProfilePic != null)
                            Data.UserImage = obj.ProfilePic;
                        //if (obj.AadhaarNo != Data.AadhaarNo)
                        //{
                        //    History.ChnageName = "AadhaarNo";
                        //    History.ChangeValue = obj.AadhaarNo;
                        //    History.EmpId = RandomCreation.ChnageNullableToInt(obj.EmpId);
                        //    History.CreateBy = UserID;
                        //    History.CreateDate = DateTime.Now;
                        //    History.IpAddress = IpAddress;
                        //    db.tbl_ProfileChangeHistory.Add(History);
                        //    db.SaveChanges();
                        //    Data.AadhaarNo = obj.AadhaarNo;
                        //}
                        db.Entry(Data).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                    #endregion

                }
            }
            catch
            {
                Id = 2;
            }
            return Id;
        }
        #endregion
        #region Change Password
        public int ChangePassword(int UserID, string Password, string OldPass, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Data = db.tbl_LoginMaster.Where(x => x.EmpId == UserID && x.Password == OldPass).FirstOrDefault();
                if (Data != null)
                {
                    tbl_PasswordChangedHistory PC = new tbl_PasswordChangedHistory();
                    Data.Password = Password;
                    Data.UpdateBy = UserID;
                    Data.IpAddress = IpAddress;
                    db.Entry(Data).State = EntityState.Modified;

                    PC.EmpId = UserID;
                    PC.OldPassword = OldPass;
                    PC.NewPassword = Password;
                    PC.CreateBy = UserID;
                    PC.CreateOn = DateTime.Now;
                    PC.IpAddress = IpAddress;

                    db.tbl_PasswordChangedHistory.Add(PC);
                    db.SaveChanges();
                    Id = 1;
                }
            }
            return Id;
        }
        #endregion
        #region User Education Detail
        public List<EducationData> GetUserEducationDetail(int UserId)
        {
            List<EducationData> obj = new List<EducationData>();
            using (var db = new HRDataEntities())
            {
                obj = (from s in db.Sp_GetUserEducationDetail(UserId)
                       select new EducationData
                       {
                           EducationTypeId = s.EducationTypeId,
                           QualificationId = s.QualificationId,
                           EDId = s.EDId,
                           EducationType = s.EducationType,
                           Qualification = s.Qualification,
                           Stream = s.Stream,
                           Marks = s.Marks,
                           PassingYear = s.PassingYear,
                           Document = s.Document,
                           InstituteName = s.InstitueName,
                           FullMarks = s.FullMarks,
                           EmPid = Convert.ToInt32(db.tbl_EducationDetail.Where(x => x.EDId == s.EDId).FirstOrDefault().EmpId),
                           DocumentLoc = (s.Document == null ? "" : s.Document == "" ? "" : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.Document),
                       }).ToList();
            }
            return obj;
        }
        public List<tbl_QualificationMaster> GetQulaficationList(int EId)
        {
            List<tbl_QualificationMaster> ql = new List<tbl_QualificationMaster>();
            using (var db = new HRDataEntities())
            {
                ql = db.tbl_QualificationMaster.Where(x => x.EducationTypeId == EId).ToList();
            }
            return ql;
        }

        public tbl_EducationDetail CheckUserEducationData(int PassingYear, int UserId)
        {
            tbl_EducationDetail obj = new tbl_EducationDetail();
            using (var db = new HRDataEntities())
            {
                obj = db.tbl_EducationDetail.Where(x => x.PassingYear == obj.PassingYear && x.EmpId == UserId).FirstOrDefault();
            }
            return obj;
        }
        public tbl_EducationDetail CheckUserEducationData(int PassingYear, int UserId, int EducationType, int Qualification, string Stream)
        {
            tbl_EducationDetail obj = new tbl_EducationDetail();
            using (var db = new HRDataEntities())
            {
                obj = db.tbl_EducationDetail.Where(x => x.EducationType == EducationType && x.Qualification == Qualification && x.Stream == Stream && x.PassingYear == PassingYear && x.EmpId == UserId).FirstOrDefault();
            }
            return obj;
        }
        public tbl_EducationDetail CheckUserEducationData(int PassingYear, int UserId, int UpdateEduId)
        {
            tbl_EducationDetail obj = new tbl_EducationDetail();
            using (var db = new HRDataEntities())
            {
                obj = db.tbl_EducationDetail.Where(x => x.PassingYear == PassingYear && x.EmpId == UserId && x.EDId != UpdateEduId).FirstOrDefault();
            }
            return obj;
        }
        public int UpdateUserEducationDocument(int DocId, int UserId)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var D1 = db.tbl_UserDocumetCheck.Where(x => x.EmpId == UserId && x.DocFile == DocId).FirstOrDefault();
                if (D1 != null)
                {
                    D1.DocUploaded = "Yes";
                    db.Entry(D1).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
            }
            return Id;
        }
        public int InsertEducationData(EducationModel obj, int UserId, string Ipaddress)
        {
            int Id = 0;
            try
            {
                using (var db = new HRDataEntities())
                {
                    tbl_EducationDetail Insert = new tbl_EducationDetail();
                    Insert.EducationType = obj.EducationType;
                    Insert.Qualification = obj.Qualification;
                    Insert.Stream = obj.Stream;
                    Insert.Marks = obj.Marks;
                    Insert.PassingYear = obj.PassingYear;
                    Insert.Document = obj.Document;
                    Insert.InstituteName = obj.InstituteName;
                    Insert.CreateBy = UserId;
                    Insert.CreateDate = System.DateTime.Now;
                    Insert.IpAddress = Ipaddress;
                    Insert.EmpId = UserId;
                    Insert.FullMarks = obj.FullMarks;
                    db.tbl_EducationDetail.Add(Insert);
                    db.SaveChanges();
                    Id = 1;
                }
            }
            catch
            {

            }

            return Id;
        }
        public int InsertEducationDataA(EducationModel obj, int UserId, string Ipaddress)
        {
            int Id = 0;
            try
            {
                using (var db = new HRDataEntities())
                {
                    tbl_EducationDetail Insert = new tbl_EducationDetail();
                    Insert.EducationType = obj.EducationType;
                    Insert.Qualification = obj.Qualification;
                    Insert.Stream = obj.Stream;
                    Insert.Marks = obj.Marks;
                    Insert.PassingYear = obj.PassingYear;
                    Insert.Document = obj.Document;
                    Insert.InstituteName = obj.InstituteName;
                    Insert.CreateBy = UserId;
                    Insert.CreateDate = System.DateTime.Now;
                    Insert.IpAddress = Ipaddress;
                    Insert.EmpId = obj.UEmpId;
                    Insert.FullMarks = obj.FullMarks;
                    db.tbl_EducationDetail.Add(Insert);
                    db.SaveChanges();
                    Id = 1;
                }
            }
            catch
            {

            }

            return Id;
        }
        public int UpdateEducationData(EducationModel obj, int UserId, string IpAddress)
        {
            int Id = 0;
            try
            {
                using (var db = new HRDataEntities())
                {
                    var s = db.tbl_EducationDetail.Where(x => x.EDId == obj.UpdateEduId).FirstOrDefault();
                    tbl_EducationDetailHistory h = new tbl_EducationDetailHistory()
                    {
                        CreateBy = s.CreateBy,
                        CreateDate = s.CreateDate,
                        Document = s.Document,
                        EDId = s.EDId,
                        EducationType = s.EducationType,
                        EmpId = s.EmpId,
                        FullMarks = s.FullMarks,
                        InstituteName = s.InstituteName,
                        IpAddress = s.IpAddress,
                        Marks = s.Marks,
                        PassingYear = s.PassingYear,
                        Qualification = s.Qualification,
                        Stream = s.Stream,
                        UpdateBy = s.UpdateBy,
                        UpdateOn = s.UpdateOn
                    };
                    db.tbl_EducationDetailHistory.Add(h);
                    s.EducationType = obj.EducationType;
                    s.Qualification = obj.Qualification;
                    s.Stream = obj.Stream;
                    s.Document = obj.Document;
                    s.Marks = obj.Marks;
                    s.FullMarks = obj.FullMarks;
                    s.PassingYear = obj.PassingYear;
                    s.InstituteName = obj.InstituteName;
                    s.UpdateBy = UserId;
                    s.UpdateOn = System.DateTime.Now;
                    s.IpAddress = IpAddress;
                    db.Entry(s).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
            }
            catch
            {

            }
            return Id;
        }

        public int UpdateEducationDocument(EducationModel obj, int UserId, string IpAddress)
        {
            int Id = 0;
            try
            {
                using (var db = new HRDataEntities())
                {
                    var s = db.tbl_EducationDetail.Where(x => x.EDId == obj.EduId).FirstOrDefault();
                    tbl_EducationDetailHistory h = new tbl_EducationDetailHistory()
                    {
                        CreateBy = s.CreateBy,
                        CreateDate = s.CreateDate,
                        Document = s.Document,
                        EDId = s.EDId,
                        EducationType = s.EducationType,
                        EmpId = s.EmpId,
                        FullMarks = s.FullMarks,
                        InstituteName = s.InstituteName,
                        IpAddress = s.IpAddress,
                        Marks = s.Marks,
                        PassingYear = s.PassingYear,
                        Qualification = s.Qualification,
                        Stream = s.Stream,
                        UpdateBy = s.UpdateBy,
                        UpdateOn = s.UpdateOn
                    };
                    db.tbl_EducationDetailHistory.Add(h);
                    s.Document = obj.Document;
                    s.UpdateBy = UserId;
                    s.UpdateOn = System.DateTime.Now;
                    s.IpAddress = IpAddress;
                    db.Entry(s).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
            }
            catch
            {

            }
            return Id;
        }
        #endregion
        #region User family detail
        public List<FamilyData> GetUserFamilyDetail(int UserId)
        {
            List<FamilyData> obj = new List<FamilyData>();
            using (var db = new HRDataEntities())
            {
                obj = (from s in db.tbl_UserFamilyDetail.Where(x => x.EmpId == UserId).ToList()
                       select new FamilyData
                       {
                           FamilyId = s.FamilyId,
                           EmpId = s.EmpId,
                           FamilyName = s.Name,
                           Relation = s.Relation,
                           MobileNo = s.MobileNo,
                           AdharNo = s.AdharNo
                       }).ToList();
            }
            return obj;
        }
        public tbl_UserFamilyDetail CheckUserFamilyData(string FamilyType, int UserId, int FamilyId)
        {
            tbl_UserFamilyDetail obj = new tbl_UserFamilyDetail();
            using (var db = new HRDataEntities())
            {
                obj = db.tbl_UserFamilyDetail.Where(x => x.EmpId == UserId && x.Relation == FamilyType && (FamilyId == 0 || x.FamilyId != FamilyId)).FirstOrDefault();
            }
            return obj;
        }
        public int insertUserFamilyData(FamilyDetail obj, string FamilyType, int UserId, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_UserFamilyDetail Insert = new tbl_UserFamilyDetail();
                Insert.EmpId = obj.EmpId;
                Insert.Relation = FamilyType;
                Insert.Name = obj.FamilyMemberName;
                Insert.MobileNo = obj.FamilyMemberMobile;
                Insert.AdharNo = obj.FamilyMemberAdhar;
                Insert.CreateBy = UserId;
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = IpAddress;
                db.tbl_UserFamilyDetail.Add(Insert);
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public int UpdateUserFamilyData(FamilyDetail obj, string FamilyType, int UserId, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var objdata = db.tbl_UserFamilyDetail.Where(x => x.EmpId == obj.EmpId && x.FamilyId == obj.FamilyId).FirstOrDefault();

                tbl_UserFamilyDetailHistory h = new tbl_UserFamilyDetailHistory();
                h.FamilyId = objdata.FamilyId;
                h.EmpId = objdata.EmpId;
                h.Relation = objdata.Relation;
                h.Name = objdata.Name;
                h.MobileNo = objdata.MobileNo;
                h.AdharNo = objdata.AdharNo;
                h.CreateBy = objdata.CreateBy;
                h.CreateDate = objdata.CreateDate;
                h.UpdateBy = objdata.UpdateBy;
                h.UpdateOn = objdata.UpdateOn;
                h.IpAddress = objdata.IpAddress;
                db.tbl_UserFamilyDetailHistory.Add(h);

                objdata.Relation = FamilyType;
                objdata.Name = obj.FamilyMemberName;
                objdata.MobileNo = obj.FamilyMemberMobile;
                objdata.AdharNo = obj.FamilyMemberAdhar;
                objdata.UpdateBy = UserId;
                objdata.UpdateOn = DateTime.Now;
                objdata.IpAddress = IpAddress;

                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        #endregion
        #region Employment Service Detail
        public List<EmploymentData> GetEmploymentServiceDetail(int UserId)
        {
            List<EmploymentData> obj = new List<EmploymentData>();
            using (var db = new HRDataEntities())
            {
                var Data = db.tbl_EmployeeEmploymentService.Where(x => x.EmpId == UserId).ToList();
                obj = (from s in Data
                       select new EmploymentData
                       {
                           EmpId = Convert.ToInt32(s.EmpId),
                           EmploymentId = s.EmploymentId,
                           CompanyName = s.CompanyName,
                           Designation = s.Designation,
                           FromDate = Convert.ToDateTime(s.FromDate, culture).ToString("dd/MM/yyyy"),
                           ToDate = Convert.ToDateTime(s.ToDate, culture).ToString("dd/MM/yyyy"),
                           CompanyAddress = s.CompanyAddress,
                           CompanyContactNo = s.CompanyContactNo,
                           Comments = s.Comments,
                           ReasonToLeave = s.ReasonToLeave,
                           AnnualCTC = s.AnnualCTC,
                           GrossMonthlySalary = s.GrossMonthlySalary,
                           NetMonthlySalary = s.NetMonthlySalary,
                           NoDocReason = s.NoDocReason,
                           OfferLater = s.OfferLater,
                           ExprienceLatter = s.ExprienceLatter,
                           LastMonthSalarySlip = s.LastMonthSalarySlip,
                           ReleavingLatter = s.ReleavingLatter,
                           OfferLaterLoc = s.OfferLater == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.OfferLater,
                           ExprienceLatterLoc = s.ExprienceLatter == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.ExprienceLatter,
                           LastMonthSalarySlipLoc = s.LastMonthSalarySlip == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.LastMonthSalarySlip,
                           ReleavingLatterLoc = s.ReleavingLatter == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.ReleavingLatter,
                           //DocumentLocation = s.Document == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_EmploymentService + "/" + s.Document,
                           Duration = db.GetDateDiffINYearMonth(s.FromDate, s.ToDate).Select(x => x.Diff).FirstOrDefault(),
                       }).ToList();

            }
            return obj;
        }
        public int InsertEmploymentServiceDetail(EmploymentServiceModel obj, int UserId, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_EmployeeEmploymentService Insert = new tbl_EmployeeEmploymentService();
                Insert.EmpId = obj.EmpId == 0 ? UserId : obj.EmpId;
                Insert.CompanyName = obj.CompanyName;
                Insert.Designation = obj.Designation;
                Insert.FromDate = Convert.ToDateTime(obj.FromDate, culture);
                Insert.ToDate = Convert.ToDateTime(obj.ToDate, culture);
                Insert.CompanyAddress = obj.CompanyAddress;
                Insert.CompanyContactNo = obj.CompanyContactNo;
                //Insert.Document = obj.Document;
                Insert.Comments = obj.Comments;
                Insert.CreateDate = DateTime.Now;
                Insert.CreateBy = UserId;
                Insert.IpAddress = IpAddress;
                Insert.ReasonToLeave = obj.ReasonToLeave;
                Insert.AnnualCTC = obj.AnnualCTC;
                Insert.GrossMonthlySalary = obj.GrossMonthlySalary;
                Insert.NetMonthlySalary = obj.NetMonthlySalary;
                Insert.ExprienceLatter = obj.ExprienceLatter;
                Insert.OfferLater = obj.OfferLater;
                Insert.LastMonthSalarySlip = obj.SalarySlip;
                Insert.ReleavingLatter = obj.ReleavingLatter;
                Insert.NoDocReason = obj.ReasonForNoDoc;
                if (obj.EmpId > 0)
                {
                    Insert.ApprovedBy = UserId;
                    Insert.ApproveDate = System.DateTime.Now;
                }

                db.tbl_EmployeeEmploymentService.Add(Insert);
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public int UpdateEmploymentServiceDetail(EmploymentServiceModel obj, int UserId, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Update = db.tbl_EmployeeEmploymentService.Where(x => x.EmploymentId == obj.EmploymentId).FirstOrDefault();
                tbl_EmployeeEmploymentServiceHistory History = new tbl_EmployeeEmploymentServiceHistory();
                History.EmploymentId = Update.EmploymentId;
                History.EmpId = Update.EmpId;
                History.CompanyName = Update.CompanyName;
                History.Designation = Update.Designation;
                History.FromDate = Update.FromDate;
                History.ToDate = Update.ToDate;
                History.CompanyAddress = Update.CompanyAddress;
                History.CompanyContactNo = Update.CompanyContactNo;
                //History.Document = Update.Document;
                History.Comments = Update.Comments;
                History.CreateBy = Update.CreateBy;
                History.CreateDate = Update.CreateDate;
                History.UpdateBy = UserId;
                History.UpdateOn = DateTime.Now;
                History.IpAddress = Update.IpAddress;
                History.ApprovedBy = Update.ApprovedBy;
                History.ApproveDate = Update.ApproveDate;

                db.tbl_EmployeeEmploymentServiceHistory.Add(History);


                Update.CompanyName = obj.CompanyName;
                Update.Designation = obj.Designation;
                Update.FromDate = Convert.ToDateTime(obj.FromDate, culture);
                Update.ToDate = Convert.ToDateTime(obj.ToDate, culture);
                Update.CompanyAddress = obj.CompanyAddress;
                Update.CompanyContactNo = obj.CompanyContactNo;
                //Update.Document = obj.Document;
                Update.Comments = obj.Comments;
                Update.UpdateBy = UserId;
                if (Update.EmpId != UserId && Convert.ToInt32(Update.ApprovedBy) == 0)
                {
                    Update.ApprovedBy = UserId;
                    Update.ApproveDate = System.DateTime.Now;
                }
                Update.UpdateOn = DateTime.Now;
                Update.IpAddress = IpAddress;
                db.Entry(Update).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public int UpdateEmployeementDocument(EmploymentServiceModel obj, int UserId, string IpAddress)
        {
            int Id = 0;

            using (var db = new HRDataEntities())
            {
                var Update = db.tbl_EmployeeEmploymentService.Where(x => x.EmploymentId == obj.Update_EmployementId).FirstOrDefault();
                tbl_EmployeeEmploymentServiceHistory History = new tbl_EmployeeEmploymentServiceHistory();
                History.EmploymentId = Update.EmploymentId;
                History.EmpId = Update.EmpId;
                History.CompanyName = Update.CompanyName;
                History.Designation = Update.Designation;
                History.FromDate = Update.FromDate;
                History.ToDate = Update.ToDate;
                History.CompanyAddress = Update.CompanyAddress;
                History.CompanyContactNo = Update.CompanyContactNo;

                History.Comments = Update.Comments;
                History.CreateBy = Update.CreateBy;
                History.CreateDate = Update.CreateDate;
                History.UpdateBy = UserId;
                History.UpdateOn = DateTime.Now;
                History.IpAddress = Update.IpAddress;
                History.ApprovedBy = Update.ApprovedBy;
                History.ApproveDate = Update.ApproveDate;
                db.tbl_EmployeeEmploymentServiceHistory.Add(History);

                Update.ReleavingLatter = obj.ReleavingLatter;
                Update.ExprienceLatter = obj.ExprienceLatter;
                Update.OfferLater = obj.OfferLater;
                Update.LastMonthSalarySlip = obj.SalarySlip;
                if (Update.EmpId != UserId && Convert.ToInt32(Update.ApprovedBy) == 0)
                {
                    Update.ApprovedBy = UserId;
                    Update.ApproveDate = System.DateTime.Now;
                }
                Update.UpdateBy = UserId;
                Update.UpdateOn = DateTime.Now;
                Update.IpAddress = IpAddress;
                db.Entry(Update).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;
            }

            return Id;
        }
        #endregion

        #region Add / Update User by Admin
        #region Get Company Dropdown
        public List<CompanylIstdrp> GetcompanyListDrp()
        {
            List<CompanylIstdrp> cs = new List<CompanylIstdrp>();
            using (var db = new HRDataEntities())
            {
                var rs = db.tbl_CompanyDetail.Where(x => x.IsActive == 1).OrderBy(x => x.CompanyName).ToList();
                cs = (from s in rs
                      select new CompanylIstdrp
                      {
                          Value = Convert.ToString(s.Id),
                          Text = SharedDropDown.MyTitleName.getVTitleName(Convert.ToInt32(s.Title)) + " " + s.CompanyName,
                      }).ToList();
            }
            return cs;
        }
        #endregion
        public List<UserList> GetUserListForAdmin(AddUserModel obj)
        {
            List<UserList> objlist = new List<UserList>();
            using (var db = new HRDataEntities())
            {
                List<tbl_UserDetail> Data = new List<tbl_UserDetail>();

                if (obj.UserIdSearch != null && obj.JobStatus != null)
                    Data = db.tbl_UserDetail.Where(x => x.EmpId == obj.UserIdSearch && x.InJob == obj.JobStatus).ToList();
                else if (obj.UserIdSearch != null && obj.JobStatus == null)
                    Data = db.tbl_UserDetail.Where(x => x.EmpId == obj.UserIdSearch).ToList();
                else if (obj.UserIdSearch == null && obj.JobStatus != null)
                    Data = db.tbl_UserDetail.Where(x => x.InJob == obj.JobStatus).ToList();
                else
                    Data = db.tbl_UserDetail.ToList();
                objlist = (from s in Data
                           select new UserList
                           {
                               EmpId = s.EmpId,
                               EmpCode = (s.EmpCode != null && s.EmpCode != "") ? s.EmpCode : "",
                               Title = Convert.ToInt32(s.Title),
                               EmpName = s.EmpName,
                               BirthDate = s.BirthDate == null ? null : Convert.ToDateTime(s.BirthDate, culture).ToString("dd/MM/yyyy"),
                               MaritalStatus = Convert.ToInt32(s.MaritalStatus),
                               Gender = Convert.ToInt32(s.Gender),
                               MobileNo = s.MobileNo.ToString(),
                               LoginId = db.tbl_LoginMaster.Where(x => x.EmpId == s.EmpId).FirstOrDefault().LoginId,
                               Password = db.tbl_LoginMaster.Where(x => x.EmpId == s.EmpId).FirstOrDefault().Password,
                               DepartmentId = Convert.ToInt32(s.DepartmentId),
                               DesignationId = Convert.ToInt32(s.DesignationId),
                               IsActive = Convert.ToInt32(s.IsActive),
                               CreateBy = Convert.ToInt32(s.CreateBy),
                               CreateDate = Convert.ToDateTime(s.CreateDate, culture).ToString("dd/MM/yyyy"),
                               PersonalEmailId = s.PersonalEmailId,
                               AlternateEmailId = s.AlternateEmailId,
                               ReportingManager = Convert.ToInt32(s.ReportingManager),
                               OfficialEmailId = s.OfficialEmailId,
                               Status = s.IsActive == 1 ? "Active" : "InActive",
                               JoiningDate = s.JoiningDate == null ? null : Convert.ToDateTime(s.JoiningDate, culture).ToString("dd/MM/yyyy"),
                               AsPerLatterJoiningDate = s.AsPerLatterJoiningDate == null ? null : Convert.ToDateTime(s.AsPerLatterJoiningDate, culture).ToString("dd/MM/yyyy"),
                               Experience = Convert.ToInt32(s.Experience),
                               AlternateMobileNo = s.AlternateMobileNo,
                               CurrentAddress = s.CurrentAddress,
                               PermanentAddress = s.PermanentAddress,
                               EffectiveDesignationDate = s.EffectiveDesignationDate == null ? null : Convert.ToDateTime(s.EffectiveDesignationDate, culture).ToString("dd/MM/yyyy"),
                               UserImage = s.UserImage,
                               ESIC_No = s.ESIC_No,
                               UAN_NO = s.UAN_NO == null ? null : s.UAN_NO,
                               PanNo = s.PanNo,
                               BankName = s.BankName,
                               AccountNo = s.AccountNo,
                               BankAddress = s.BankAddress,
                               IFSCcode = s.IFSCcode,
                               MemberId = s.MemberId,
                               OnRoll = Convert.ToInt32(s.OnRoll),
                               InJob = Convert.ToInt32(s.InJob),
                               UserImageLoc = (s.UserImage == "" || s.UserImage == null) ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_ProfileImage + "/" + s.UserImage,
                               AadhaarNo = s.AadhaarNo,
                               UserType = Convert.ToInt32(s.UserType),
                               UserTypeName = Convert.ToInt32(s.UserType) != 0 ? db.tbl_LoginUesrType.Where(x => x.LTId == s.UserType).FirstOrDefault().UserType : "",
                           }).ToList();
            }
            return objlist;
        }


        //public List<UserList> GetRestrictListFor(RestrictINTIME OBJT)
        //{
        //    List<RestrictINTIMEList> objlist = new List<RestrictINTIMEList>();
        //    using (var db = new HRDataEntities())
        //    {
        //        List<tbl_UserDetail> Data = new List<tbl_UserDetail>();

        //        if (OBJT.UserIdSearch != null && OBJT.JobStatus != null)
        //            Data = db.tbl_UserDetail.Where(x => x.EmpId == obj.UserIdSearch && x.InJob == obj.JobStatus).ToList();
        //        else if (obj.UserIdSearch != null && obj.JobStatus == null)
        //            Data = db.tbl_UserDetail.Where(x => x.EmpId == obj.UserIdSearch).ToList();
        //        else if (obj.UserIdSearch == null && obj.JobStatus != null)
        //            Data = db.tbl_UserDetail.Where(x => x.InJob == obj.JobStatus).ToList();
        //        else
        //            Data = db.tbl_UserDetail.ToList();
        //        objlist = (from s in Data
        //                   select new UserList
        //                   {
        //                       EmpId = s.EmpId,
        //                       EmpCode = (s.EmpCode != null && s.EmpCode != "") ? s.EmpCode : "",
        //                       Title = Convert.ToInt32(s.Title),
        //                       EmpName = s.EmpName,
        //                       BirthDate = s.BirthDate == null ? null : Convert.ToDateTime(s.BirthDate, culture).ToString("dd/MM/yyyy"),
        //                       MaritalStatus = Convert.ToInt32(s.MaritalStatus),
        //                       Gender = Convert.ToInt32(s.Gender),
        //                       MobileNo = s.MobileNo.ToString(),
        //                       LoginId = db.tbl_LoginMaster.Where(x => x.EmpId == s.EmpId).FirstOrDefault().LoginId,
        //                       Password = db.tbl_LoginMaster.Where(x => x.EmpId == s.EmpId).FirstOrDefault().Password,
        //                       DepartmentId = Convert.ToInt32(s.DepartmentId),
        //                       DesignationId = Convert.ToInt32(s.DesignationId),
        //                       IsActive = Convert.ToInt32(s.IsActive),
        //                       CreateBy = Convert.ToInt32(s.CreateBy),
        //                       CreateDate = Convert.ToDateTime(s.CreateDate, culture).ToString("dd/MM/yyyy"),
        //                       PersonalEmailId = s.PersonalEmailId,
        //                       AlternateEmailId = s.AlternateEmailId,
        //                       ReportingManager = Convert.ToInt32(s.ReportingManager),
        //                       OfficialEmailId = s.OfficialEmailId,
        //                       Status = s.IsActive == 1 ? "Active" : "InActive",
        //                       JoiningDate = s.JoiningDate == null ? null : Convert.ToDateTime(s.JoiningDate, culture).ToString("dd/MM/yyyy"),
        //                       AsPerLatterJoiningDate = s.AsPerLatterJoiningDate == null ? null : Convert.ToDateTime(s.AsPerLatterJoiningDate, culture).ToString("dd/MM/yyyy"),
        //                       Experience = Convert.ToInt32(s.Experience),
        //                       AlternateMobileNo = s.AlternateMobileNo,
        //                       CurrentAddress = s.CurrentAddress,
        //                       PermanentAddress = s.PermanentAddress,
        //                       EffectiveDesignationDate = s.EffectiveDesignationDate == null ? null : Convert.ToDateTime(s.EffectiveDesignationDate, culture).ToString("dd/MM/yyyy"),
        //                       UserImage = s.UserImage,
        //                       ESIC_No = s.ESIC_No,
        //                       UAN_NO = s.UAN_NO == null ? null : s.UAN_NO,
        //                       PanNo = s.PanNo,
        //                       BankName = s.BankName,
        //                       AccountNo = s.AccountNo,
        //                       BankAddress = s.BankAddress,
        //                       IFSCcode = s.IFSCcode,
        //                       MemberId = s.MemberId,
        //                       OnRoll = Convert.ToInt32(s.OnRoll),
        //                       InJob = Convert.ToInt32(s.InJob),
        //                       UserImageLoc = (s.UserImage == "" || s.UserImage == null) ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_ProfileImage + "/" + s.UserImage,
        //                       AadhaarNo = s.AadhaarNo,
        //                       UserType = Convert.ToInt32(s.UserType),
        //                       UserTypeName = Convert.ToInt32(s.UserType) != 0 ? db.tbl_LoginUesrType.Where(x => x.LTId == s.UserType).FirstOrDefault().UserType : "",
        //                   }).ToList();
        //    }
        //    return objlist;
        //}
        public int AddUserDetail(AddUserModel obj, string AddType, int UserID, string IpAddress, string Pass, string LoginId, string UniquePin)
        {
            UniquePin = RandomCreation.Encrypt(UniquePin);
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                string Designation = db.tbl_DesignationMaster.Where(x => x.DepartmentId == obj.P_Designation).Select(x => x.Designation).FirstOrDefault();
                tbl_UserDetail Insert = new tbl_UserDetail();
                tbl_LoginMaster LInsert = new tbl_LoginMaster();
                if (obj.UserType == 1 || obj.UserType == 2 || obj.UserType == 3)
                {
                    #region Add user only Employee or admin
                    if (AddType == "Partial")
                    {
                        #region Partial
                        LInsert.LoginId = LoginId;
                        LInsert.Password = RandomCreation.Encrypt(Pass);
                        LInsert.CreateBy = UserID;
                        LInsert.IpAddress = IpAddress;
                        LInsert.CreateDate = System.DateTime.Now;
                        LInsert.IsActive = 1;
                        LInsert.UserType = obj.UserType;
                        db.tbl_LoginMaster.Add(LInsert);
                        db.SaveChanges();

                        Insert.UniquePin = UniquePin;
                        Insert.EmpName = obj.P_Name;
                        Insert.PersonalEmailId = obj.P_Emial;
                        Insert.CreateBy = UserID;
                        Insert.IpAddress = IpAddress;
                        Insert.DepartmentId = obj.P_Department;
                        Insert.DesignationId = obj.P_Designation;
                        Insert.ReportingManager = obj.P_ReportingManager;
                        Insert.JoiningDate = Convert.ToDateTime(obj.P_DOJ, culture);
                        Insert.AsPerLatterJoiningDate = Convert.ToDateTime(obj.P_DOJ, culture);
                        Insert.IsActive = 1;
                        Insert.UserType = obj.UserType;
                        Insert.OnRoll = 1; // OnRoll Means calibreEmployee Or Contract
                        Insert.InJob = 1;
                        Insert.EmpId = LInsert.EmpId;
                        Insert.CreateDate = DateTime.Now;

                        db.tbl_UserDetail.Add(Insert);
                        db.SaveChanges();
                        tbl_RoleMapping Role = new tbl_RoleMapping();
                        Role.UserId = LInsert.EmpId;
                        Role.RoleId = 6;
                        Role.CreateBy = UserID;
                        Role.CreateDate = DateTime.Now;
                        Role.IpAddress = IpAddress;
                        db.tbl_RoleMapping.Add(Role);
                        db.SaveChanges();
                        #endregion
                    }
                    else if (AddType == "Full")
                    {
                        #region Partial
                        LInsert.LoginId = obj.LoginId;
                        LInsert.Password = RandomCreation.Encrypt(Pass);
                        LInsert.CreateBy = UserID;
                        LInsert.IpAddress = IpAddress;
                        LInsert.CreateDate = System.DateTime.Now;
                        LInsert.IsActive = 1;
                        LInsert.UserType = obj.UserType;
                        LInsert.MobileNo = Convert.ToInt64(obj.MobileNo);
                        LInsert.EmailId = obj.ParMailId;
                        LInsert.CompanyTypeId = 1;
                        db.tbl_LoginMaster.Add(LInsert);
                        db.SaveChanges();

                        Insert.UniquePin = UniquePin;
                        Insert.Title = obj.Title;
                        Insert.EmpName = obj.EmpName;
                        Insert.BirthDate = Convert.ToDateTime(obj.DateOfBirth, culture);
                        Insert.MaritalStatus = obj.MaritalStatus;
                        Insert.Gender = obj.Gender;
                        Insert.MobileNo = Convert.ToInt64(obj.MobileNo);
                        Insert.DepartmentId = obj.Department;
                        Insert.DesignationId = obj.Designation;
                        Insert.IsActive = 1;
                        Insert.CreateBy = UserID;
                        Insert.CreateDate = DateTime.Now;
                        Insert.IpAddress = IpAddress;
                        Insert.PersonalEmailId = obj.ParMailId;
                        Insert.AlternateEmailId = obj.EmailId;
                        Insert.ReportingManager = obj.ReportingManager;
                        Insert.OfficialEmailId = obj.OfficeMailId;
                        Insert.JoiningDate = Convert.ToDateTime(obj.DOJ, culture);
                        Insert.AsPerLatterJoiningDate = Convert.ToDateTime(obj.AsPerLatterJoiningDate, culture);
                        Insert.EffectiveDesignationDate = Convert.ToDateTime(obj.EffectiveDesignationDate, culture);
                        Insert.UserImage = obj.UserImage;
                        Insert.OnRoll = 1;
                        Insert.InJob = 1;
                        Insert.UserType = obj.UserType;
                        Insert.EmpId = LInsert.EmpId;
                        db.tbl_UserDetail.Add(Insert);
                        db.SaveChanges();
                        tbl_RoleMapping Role = new tbl_RoleMapping();
                        Role.UserId = LInsert.EmpId;
                        Role.RoleId = 6;
                        Role.CreateBy = UserID;
                        Role.CreateDate = DateTime.Now;
                        Role.IpAddress = IpAddress;
                        db.tbl_RoleMapping.Add(Role);
                        int id = LInsert.EmpId;
                        string NId = id.ToString();
                        var EmpCode = Convert.ToDateTime(obj.DOJ, culture).Year.ToString() + (Convert.ToDateTime(obj.DOJ, culture).Month.ToString().Length == 1 ? "0" + Convert.ToDateTime(obj.DOJ, culture).Month.ToString() : Convert.ToDateTime(obj.DOJ, culture).Month.ToString()) + (NId.Length == 1 ? "000" + NId : NId.Length == 2 ? "00" + NId : NId.Length == 3 ? "0" + NId : NId);
                        var Data = db.tbl_UserDetail.Where(x => x.EmpId == id).FirstOrDefault();
                        var DataL = db.tbl_LoginMaster.Where(x => x.EmpId == id).FirstOrDefault();
                        DataL.EmpCode = EmpCode;
                        db.Entry(DataL).State = EntityState.Modified;
                        db.SaveChanges();
                        Data.EmpCode = EmpCode;
                        db.Entry(Data).State = EntityState.Modified;
                        db.SaveChanges();

                        #endregion
                    }
                    #endregion
                }
                else
                {
                    #region Add user not Employee and admin like vender etc.
                    if (AddType == "Partial")
                    {
                        #region Partial
                        LInsert.LoginId = LoginId;
                        LInsert.Password = RandomCreation.Encrypt(Pass);
                        LInsert.CreateBy = UserID;
                        LInsert.IpAddress = IpAddress;
                        LInsert.CreateDate = System.DateTime.Now;
                        LInsert.IsActive = 1;
                        LInsert.UserType = obj.UserType;
                        LInsert.MobileNo = Convert.ToInt64(obj.P_Mobile1);
                        LInsert.EmpCode = obj.P_Emial1;
                        LInsert.Address = obj.CurrentAddress1;
                        LInsert.CompanyTypeId = obj.CompanyId1;
                        db.tbl_LoginMaster.Add(LInsert);
                        db.SaveChanges();
                        Insert.EmpId = LInsert.EmpId;
                        Insert.UniquePin = UniquePin;
                        Insert.Title = Convert.ToInt32(obj.Title1);
                        Insert.EmpName = obj.P_Name1;
                        Insert.PersonalEmailId = obj.P_Emial1;
                        Insert.CreateBy = UserID;
                        Insert.IpAddress = IpAddress;
                        Insert.MobileNo = Convert.ToInt64(obj.P_Mobile1);
                        Insert.StdCode = obj.P_StdCode;
                        Insert.TeleNo = obj.P_landLine;
                        Insert.IsActive = 1;
                        Insert.UserType = obj.UserType;
                        Insert.OnRoll = 1; // OnRoll Means calibreEmployee Or Contract
                        Insert.InJob = 1;
                        Insert.CreateDate = DateTime.Now;

                        db.tbl_UserDetail.Add(Insert);
                        db.SaveChanges();
                        tbl_RoleMapping Role = new tbl_RoleMapping();
                        Role.UserId = LInsert.EmpId;
                        Role.RoleId = 6;
                        Role.CreateBy = UserID;
                        Role.CreateDate = DateTime.Now;
                        Role.IpAddress = IpAddress;
                        db.tbl_RoleMapping.Add(Role);
                        db.SaveChanges();
                        #endregion
                    }
                    else if (AddType == "Full")
                    {
                        #region Full vender or other client user
                        LInsert.LoginId = obj.P_LoginId;
                        LInsert.Password = RandomCreation.Encrypt(Pass);
                        LInsert.CreateBy = UserID;
                        LInsert.IpAddress = IpAddress;
                        LInsert.CreateDate = DateTime.Now;
                        LInsert.IsActive = 1;
                        LInsert.UserType = obj.UserType;
                        LInsert.MobileNo = Convert.ToInt64(obj.P_Mobile1);
                        LInsert.EmpCode = obj.P_Emial1;
                        LInsert.Address = obj.CurrentAddress1;
                        LInsert.CompanyTypeId = obj.CompanyId1;
                        db.tbl_LoginMaster.Add(LInsert);
                        db.SaveChanges();
                        Insert.UniquePin = UniquePin;
                        Insert.Title = Convert.ToInt32(obj.Title11);
                        Insert.EmpName = obj.P_Name11;
                        Insert.PersonalEmailId = obj.P_Emial11;
                        Insert.CreateBy = UserID;
                        Insert.IpAddress = IpAddress;
                        Insert.MobileNo = Convert.ToInt64(obj.P_Mobile11);
                        Insert.StdCode = obj.P_StdCode1;
                        Insert.TeleNo = obj.P_landLine1;
                        Insert.IsActive = 1;
                        Insert.UserType = obj.UserType;
                        Insert.OnRoll = 1; // OnRoll Means calibreEmployee Or Contract
                        Insert.InJob = 1;
                        Insert.CreateDate = DateTime.Now;
                        Insert.EmpId = LInsert.EmpId;
                        db.tbl_UserDetail.Add(Insert);
                        db.SaveChanges();
                        tbl_RoleMapping Role = new tbl_RoleMapping();
                        Role.UserId = LInsert.EmpId;
                        Role.RoleId = 6;
                        Role.CreateBy = UserID;
                        Role.CreateDate = DateTime.Now;
                        Role.IpAddress = IpAddress;
                        db.tbl_RoleMapping.Add(Role);
                        int id = Insert.EmpId;
                        string NId = id.ToString();
                        //var EmpCode = Convert.ToDateTime(obj.DOJ, culture).Year.ToString() + (Convert.ToDateTime(obj.DOJ, culture).Month.ToString().Length == 1 ? "0" + Convert.ToDateTime(obj.DOJ, culture).Month.ToString() : Convert.ToDateTime(obj.DOJ, culture).Month.ToString()) + (NId.Length == 1 ? "000" + NId : NId.Length == 2 ? "00" + NId : NId.Length == 3 ? "0" + NId : NId);
                        var EmpCode = DateTime.Now.Year.ToString() + (DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString()) + (NId.Length == 1 ? "000" + NId : NId.Length == 2 ? "00" + NId : NId.Length == 3 ? "0" + NId : NId);
                        var Data = db.tbl_UserDetail.Where(x => x.EmpId == id).FirstOrDefault();
                        Data.EmpCode = EmpCode;
                        db.Entry(Data).State = EntityState.Modified;
                        db.SaveChanges();

                        var DataL = db.tbl_LoginMaster.Where(x => x.EmpId == id).FirstOrDefault();
                        DataL.EmpCode = EmpCode;
                        db.Entry(DataL).State = EntityState.Modified;
                        db.SaveChanges();


                        #endregion
                    }
                    #endregion
                }

            }
            return Id;
        }
        public int UpdateUserDetail(AddUserModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_ProfileChangeHistory His = new tbl_ProfileChangeHistory();
                var Update = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpIdUpdate).FirstOrDefault();
                var UpdateL = db.tbl_LoginMaster.Where(x => x.EmpId == obj.EmpIdUpdate).FirstOrDefault();
                #region update Login Id
                if (UpdateL.LoginId != obj.LoginId)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "LoginId";
                    His.ChangeValue = UpdateL.LoginId;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;

                    tbl_LoginMasterHistory LH = new tbl_LoginMasterHistory();
                    LH.CreateBy = UpdateL.CreateBy;
                    LH.CreateDate = UpdateL.CreateDate;
                    LH.EmpCode = UpdateL.EmpCode;
                    LH.EmpId = UpdateL.EmpId;
                    LH.IpAddress = UpdateL.IpAddress;
                    LH.IsActive = UpdateL.IsActive;
                    LH.LoginId = UpdateL.LoginId;
                    LH.Password = UpdateL.Password;
                    LH.UpdateBy = UpdateL.UpdateBy;
                    LH.UpdateDate = UpdateL.UpdateDate;
                    LH.UserType = UpdateL.UserType;

                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();

                    db.tbl_LoginMasterHistory.Add(LH);
                    db.SaveChanges();
                    UpdateL.LoginId = obj.LoginId;
                    UpdateL.UpdateBy = UserID;
                    UpdateL.UpdateDate = System.DateTime.Now;
                    UpdateL.IpAddress = IpAddress;
                    db.Entry(UpdateL).State = EntityState.Modified;
                }
                #endregion

                #region update BirthDate
                if (Convert.ToDateTime(Update.BirthDate, culture).ToString("dd/MM/yyyy") != Convert.ToDateTime(obj.DateOfBirth, culture).ToString("dd/MM/yyyy"))
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "BirthDate";
                    His.ChangeValue = Update.BirthDate.ToString();
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.BirthDate = Convert.ToDateTime(obj.DateOfBirth, culture);
                }
                #endregion

                #region update Title
                if (Update.Title != obj.Title)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "Title";
                    His.ChangeValue = Update.Title.ToString();
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();

                    Update.Title = obj.Title;
                }
                #endregion

                #region update EMpName
                if (Update.EmpName != obj.EmpName)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "EmpName";
                    His.ChangeValue = Update.EmpName;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.EmpName = obj.EmpName;
                }
                #endregion

                #region update Gender
                if (Update.Gender != obj.Gender)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "Gender";
                    His.ChangeValue = Update.Gender.ToString();
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.Gender = obj.Gender;
                }
                #endregion

                #region update MaritalStatus
                if (Update.MaritalStatus != obj.MaritalStatus)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "MaritalStatus";
                    His.ChangeValue = Update.MaritalStatus.ToString();
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.MaritalStatus = obj.MaritalStatus;
                }
                #endregion

                #region update Mobile No
                if (Update.MobileNo != Convert.ToInt64(obj.MobileNo))
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "MobileNo";
                    His.ChangeValue = Update.MobileNo.ToString();
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.MobileNo = Convert.ToInt64(obj.MobileNo);
                }
                #endregion

                #region update Alternative mObile no
                if (Update.AlternateMobileNo != obj.AlternateMobileNo)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "AlternateMobileNo";
                    His.ChangeValue = Update.AlternateMobileNo;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.AlternateMobileNo = obj.AlternateMobileNo;
                }
                #endregion

                #region update Office Email Id
                if (Update.OfficialEmailId != obj.OfficeMailId)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "OfficialEmailId";
                    His.ChangeValue = Update.OfficialEmailId;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.OfficialEmailId = obj.OfficeMailId;
                }
                #endregion

                #region update personal Email Id
                if (Update.PersonalEmailId != obj.ParMailId)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "PersonalEmailId";
                    His.ChangeValue = Update.PersonalEmailId;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.PersonalEmailId = obj.ParMailId;
                }
                #endregion

                #region update Department Id
                if (Update.DepartmentId != obj.Department)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "DepartmentId";
                    His.ChangeValue = Update.DepartmentId.ToString(); ;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.DepartmentId = obj.Department;
                }
                #endregion

                #region update Designation Id
                if (Update.DesignationId != obj.Designation)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "DesignationId";
                    His.ChangeValue = Update.DesignationId.ToString();
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.DesignationId = obj.Designation;
                }
                #endregion

                #region update JoiningDate
                if (Convert.ToDateTime(Update.JoiningDate, culture).ToString("dd/MM/yyyy") != Convert.ToDateTime(obj.DOJ, culture).ToString("dd/MM/yyyy"))
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "JoiningDate";
                    His.ChangeValue = Update.JoiningDate.ToString();
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.JoiningDate = Convert.ToDateTime(obj.DOJ, culture);
                }
                #endregion

                #region update AsPerLatterJoiningDate
                if (Convert.ToDateTime(Update.AsPerLatterJoiningDate, culture).ToString("dd/MM/yyyy") != Convert.ToDateTime(obj.AsPerLatterJoiningDate, culture).ToString("dd/MM/yyyy"))
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "AsPerLatterJoiningDate";
                    His.ChangeValue = Update.AsPerLatterJoiningDate.ToString();
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.AsPerLatterJoiningDate = Convert.ToDateTime(obj.AsPerLatterJoiningDate, culture);
                }
                #endregion

                #region update ReportingManager Id
                if (Update.ReportingManager != obj.ReportingManager)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "ReportingManager";
                    His.ChangeValue = Update.ReportingManager.ToString();
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.ReportingManager = obj.ReportingManager;
                }
                #endregion

                #region update Experience
                if (Update.Experience != obj.Experience)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "Experience";
                    His.ChangeValue = Update.Experience.ToString();
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.Experience = obj.Experience;
                }
                #endregion

                #region update CurrentAddress
                if (Update.CurrentAddress != obj.CurrentAddress)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "CurrentAddress";
                    His.ChangeValue = Update.CurrentAddress;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.CurrentAddress = obj.CurrentAddress;
                }
                #endregion

                #region update PermanentAddress
                if (Update.PermanentAddress != obj.PermanentAddress)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "PermanentAddress";
                    His.ChangeValue = Update.PermanentAddress;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.PermanentAddress = obj.PermanentAddress;
                }
                #endregion

                #region update EffectiveDesignationDate
                if (Convert.ToDateTime(Update.EffectiveDesignationDate).ToString("dd/MM/yyyy") != Convert.ToDateTime(obj.EffectiveDesignationDate, culture).ToString("dd/MM/yyyy"))
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "EffectiveDesignationDate";
                    His.ChangeValue = Update.EffectiveDesignationDate.ToString();
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.EffectiveDesignationDate = Convert.ToDateTime(obj.EffectiveDesignationDate, culture);
                }
                #endregion

                #region update ESIC_No
                if (Update.ESIC_No != obj.ESIC_No)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "ESIC_No";
                    His.ChangeValue = Update.ESIC_No;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.ESIC_No = obj.ESIC_No;
                }
                #endregion

                #region update UAN No
                if (Update.UAN_NO != obj.UAN_NO)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "UAN_NO";
                    His.ChangeValue = Update.UAN_NO;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.UAN_NO = obj.UAN_NO;
                }
                #endregion

                #region update PAN 
                if (Update.PanNo != obj.PanNo)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "PanNo";
                    His.ChangeValue = Update.PanNo;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.PanNo = obj.PanNo;
                }
                #endregion

                #region update Bank Name
                if (Update.BankName != obj.BankName)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "BankName";
                    His.ChangeValue = Update.BankName;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.BankName = obj.BankName;
                }
                #endregion

                #region update Account No
                if (Update.AccountNo != obj.AccountNo)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "AccountNo";
                    His.ChangeValue = Update.AccountNo;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.AccountNo = obj.AccountNo;
                }
                #endregion

                #region update Bank Address
                if (Update.BankAddress != obj.BankAddress)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "BankAddress";
                    His.ChangeValue = Update.BankAddress;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.BankAddress = obj.BankAddress;
                }
                #endregion

                #region update Addhar No
                if (Update.AadhaarNo != obj.AadhaarNo)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "AdhaarNo";
                    His.ChangeValue = Update.AadhaarNo;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.AadhaarNo = obj.AadhaarNo;
                }
                #endregion

                #region update IFSC Code
                if (Update.IFSCcode != obj.IFSCcode)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "IFSCcode";
                    His.ChangeValue = Update.IFSCcode;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.IFSCcode = obj.IFSCcode;
                }
                #endregion

                #region update member Id
                if (Update.MemberId != obj.MemberId)
                {
                    His.EmpId = obj.EmpIdUpdate;
                    His.ChnageName = "MemberId";
                    His.ChangeValue = Update.MemberId;
                    His.CreateBy = UserID;
                    His.CreateDate = DateTime.Now;
                    His.IpAddress = IpAddress;
                    db.tbl_ProfileChangeHistory.Add(His);
                    db.SaveChanges();
                    Update.MemberId = obj.MemberId;
                }
                #endregion

                if (obj.UserImage != null)
                    Update.UserImage = obj.UserImage;
                db.Entry(Update).State = EntityState.Modified;
                db.SaveChanges();
            }
            return Id;
        }
        public int StatusChangeEmployee(int Id, int UserID, string IpAddress)
        {
            int Ids = 0;
            int Update = 1;
            using (var db = new HRDataEntities())
            {
                var ch = db.tbl_UserDetail.Where(x => x.EmpId == Id).FirstOrDefault();
                var UpdateL = db.tbl_LoginMaster.Where(x => x.EmpId == Id).FirstOrDefault();

                if (ch.IsActive == 1)
                    Update = 0;
                else
                    Update = 1;
                ch.IsActive = Update;
                tbl_LoginMasterHistory LH = new tbl_LoginMasterHistory();
                LH.CreateBy = UpdateL.CreateBy;
                LH.CreateDate = UpdateL.CreateDate;
                LH.EmpCode = UpdateL.EmpCode;
                LH.EmpId = UpdateL.EmpId;
                LH.IpAddress = UpdateL.IpAddress;
                LH.IsActive = UpdateL.IsActive;
                LH.LoginId = UpdateL.LoginId;
                LH.Password = UpdateL.Password;
                LH.UpdateBy = UpdateL.UpdateBy;
                LH.UpdateDate = UpdateL.UpdateDate;
                LH.UserType = UpdateL.UserType;
                db.tbl_LoginMasterHistory.Add(LH);
                db.SaveChanges();
                UpdateL.IsActive = Update;
                UpdateL.UpdateBy = UserID;
                UpdateL.UpdateDate = System.DateTime.Now;
                UpdateL.IpAddress = IpAddress;
                db.Entry(UpdateL).State = EntityState.Modified;

                db.Entry(ch).State = EntityState.Modified;
                db.SaveChanges();
            }
            return Ids;
        }
        public int StatusChangeRoll(int Id, int UserID, string IpAddress)
        {
            int Ids = 0;

            using (var db = new HRDataEntities())
            {
                int Update = 1;
                var ch = db.tbl_UserDetail.Where(x => x.EmpId == Id).FirstOrDefault();
                if (ch.OnRoll == 1)
                {
                    Update = 0;
                }
                else
                {
                    Update = 1;
                }
                ch.OnRoll = Update;
                db.Entry(ch).State = EntityState.Modified;
                db.SaveChanges();
            }
            return Ids;
        }
        public int UpdateJobResignStatus(int UserID, string IpAddress, int? EmpIdUpdate, string ResignationDate, string RelievingDate, string RelievingDateasperletter, int? RelievingLetterIssued, int? ExprienceLetterIssued)
        {
            int Ids = 0;
            //var St = "";
            using (var ctx = new HRDataEntities())
            {
                int Update = 1;
                var ch = ctx.tbl_UserDetail.Where(x => x.EmpId == EmpIdUpdate).FirstOrDefault();
                {
                    if (ch.InJob == 1)
                    {
                        Update = 0;
                        //St = "D";
                    }
                    else
                    {
                        Update = 1;
                        //St = "I";
                    }
                    ch.InJob = Update;
                    ctx.Entry(ch).State = EntityState.Modified;
                    ctx.SaveChanges();
                    //var vv = ctx.sp_RemoveRole(EmpIdUpdate, UserID, IpAddress, St).ToList();

                }
                tbl_EmpResignationDetail In = new tbl_EmpResignationDetail();
                DateTime? ResigDate = null;
                DateTime? RelDtasprLt = null;
                if (ResignationDate == "")
                    ResigDate = null;
                else
                    ResigDate = Convert.ToDateTime(ResignationDate, culture);
                if (RelievingDateasperletter == "")
                    RelDtasprLt = ResigDate;
                else
                    RelDtasprLt = Convert.ToDateTime(RelievingDateasperletter, culture);
                In.EmpId = EmpIdUpdate;
                In.DateOfResignation = ResigDate;
                In.MailDeactive = null; //0-Active,1-Deactive
                In.RelievingDate = Convert.ToDateTime(RelievingDate, culture);
                In.RelievingDateAsPerLetter = RelDtasprLt;
                In.RelievingLetterIssued = RelievingLetterIssued;
                In.ExprienceLetterIssued = ExprienceLetterIssued;
                ctx.tbl_EmpResignationDetail.Add(In);
                ctx.SaveChanges();
            }
            return Ids;
        }
        #endregion

        #region Bank Detail

        public List<BankList> GetUserBankList(int EmpId)
        {
            List<BankList> obj = new List<BankList>();
            using (var db = new HRDataEntities())
            {
                obj = (from s in db.tbl_UserBankDetail.Where(x => x.EmpId == EmpId).OrderByDescending(z => z.ActiveFrom).ToList()
                       select new BankList
                       {
                           BankName = s.BankName,
                           BankAddress = s.BankAddress,
                           AccountNo = s.AccountNo,
                           IFSCCode = s.IFSCCode,
                           Status = Convert.ToInt32(s.ApprovedBy) != 0 ? "Approved" : "Pending",
                           ApprovedId = Convert.ToInt32(s.ApprovedBy) != 0 ? true : false,
                           ApprovedBy = Convert.ToInt32(s.ApprovedBy) != 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                           ApprovedDate = s.ApproveDate == null ? null : Convert.ToDateTime(s.ApproveDate, culture).ToString("dd/MM/yyyy"),
                           EmpId = Convert.ToInt32(s.EmpId),
                           RefDocument = s.RefDocument == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Bank + "/" + s.RefDocument,
                           UpdateId = s.Id,
                           IsActive = SharedDropDown.GetDropDownBankStatus().Where(x => x.Value == s.IsActive.ToString()).Select(x => x.Text).FirstOrDefault(),
                           ActiveFrom = s.ActiveFrom != null ? Convert.ToDateTime(s.ActiveFrom, culture).ToString("dd/MM/yyyy") : "",
                           ActiveTo = s.ActiveTo != null ? Convert.ToDateTime(s.ActiveTo, culture).ToString("dd/MM/yyyy") : "",
                       }).ToList();

            }
            return obj;
        }
        public int InsertBankDetail(BankModel obj, int UserId, string IpAddress)
        {
            int Id = 0;

            if (obj.ActiveFrom != null && obj.ActiveFrom != "dd/mm/yyyy")
                obj.ActiveFrom1 = Convert.ToDateTime(obj.ActiveFrom, culture);

            if (obj.ActiveTo != null && obj.ActiveTo != "dd/mm/yyyy")
                obj.ActiveTo2 = Convert.ToDateTime(obj.ActiveTo, culture);

            using (var db = new HRDataEntities())
            {
                if (obj.EmpId == 0)
                    obj.EmpId = UserId;
                var ch = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.AccountNo == obj.AccountNo && x.IsActive == 1).FirstOrDefault();
                if (ch != null)
                {
                    Id = 2;
                }
                else
                {
                    if (obj.ActiveTo != null && obj.ActiveTo != "dd/mm/yyyy")
                    {
                        tbl_UserBankDetail b = new tbl_UserBankDetail();
                        b.BankAddress = obj.BankAddress;
                        b.BankName = obj.BankName;
                        b.AccountNo = obj.AccountNo;
                        b.IFSCCode = obj.IFSCCode;
                        if (obj.EmpId != UserId)
                        {
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                        }
                        b.EmpId = obj.EmpId == 0 ? UserId : obj.EmpId;
                        b.CreateBy = UserId;
                        b.CreateDate = System.DateTime.Now;
                        b.IpAddress = IpAddress;
                        b.RefDocument = obj.RefDocument;
                        b.IsActive = 0;
                        b.ActiveFrom = obj.ActiveFrom1;
                        b.ActiveTo = obj.ActiveTo2;
                        db.tbl_UserBankDetail.Add(b);
                        db.SaveChanges();
                        Id = 1;
                    }
                    else
                    {
                        var ch1 = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.IsActive == 1).FirstOrDefault();
                        if (ch1 != null)
                        {
                            ch1.IsActive = 0;
                            ch1.ActiveTo = obj.ActiveFrom1.AddDays(-1);
                            db.SaveChanges();
                        }

                        tbl_UserBankDetail b = new tbl_UserBankDetail();
                        b.BankAddress = obj.BankAddress;
                        b.BankName = obj.BankName;
                        b.AccountNo = obj.AccountNo;
                        b.IFSCCode = obj.IFSCCode;
                        if (obj.EmpId != UserId)
                        {
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                        }
                        b.EmpId = obj.EmpId == 0 ? UserId : obj.EmpId;
                        b.CreateBy = UserId;
                        b.CreateDate = System.DateTime.Now;
                        b.IpAddress = IpAddress;
                        b.RefDocument = obj.RefDocument;
                        b.IsActive = 1;
                        b.ActiveFrom = obj.ActiveFrom1;
                        db.tbl_UserBankDetail.Add(b);
                        db.SaveChanges();
                        Id = 1;

                    }

                }
            }
            return Id;
        }
        public int InsertBankDetail_A(BankModel obj, int UserId, string IpAddress)
        {
            int Id = 0;

            if (obj.Activefromdata != null && obj.Activefromdata != "dd/mm/yyyy")
                obj.ActiveFrom1 = Convert.ToDateTime(obj.Activefromdata, culture);

            if (obj.Activetodata != null && obj.Activetodata != "dd/mm/yyyy")
                obj.ActiveTo2 = Convert.ToDateTime(obj.Activetodata, culture);

            using (var db = new HRDataEntities())
            {
                if (obj.EmpId == 0)
                    obj.EmpId = UserId;
                var ch = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.AccountNo == obj.AccountNo && x.IsActive == 1).FirstOrDefault();
                if (ch != null)
                {
                    Id = 2;
                }
                else
                {
                    if (obj.ActiveTo != null && obj.ActiveTo != "dd/mm/yyyy")
                    {
                        tbl_UserBankDetail b = new tbl_UserBankDetail();
                        b.BankAddress = obj.BankAddress;
                        b.BankName = obj.BankName;
                        b.AccountNo = obj.AccountNo;
                        b.IFSCCode = obj.IFSCCode;
                        if (obj.EmpId != UserId)
                        {
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                        }
                        b.EmpId = obj.EmpId == 0 ? UserId : obj.EmpId;
                        b.CreateBy = UserId;
                        b.CreateDate = System.DateTime.Now;
                        b.IpAddress = IpAddress;
                        b.RefDocument = obj.RefDocument;
                        b.IsActive = 0;
                        b.ActiveFrom = obj.ActiveFrom1;
                        b.ActiveTo = obj.ActiveTo2;
                        db.tbl_UserBankDetail.Add(b);
                        db.SaveChanges();
                        Id = 1;
                    }
                    else
                    {
                        var ch1 = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.IsActive == 1).FirstOrDefault();
                        if (ch1 != null)
                        {
                            ch1.IsActive = 0;
                            ch1.ActiveTo = obj.ActiveFrom1.AddDays(-1);
                            db.SaveChanges();
                        }

                        tbl_UserBankDetail b = new tbl_UserBankDetail();
                        b.BankAddress = obj.BankAddress;
                        b.BankName = obj.BankName;
                        b.AccountNo = obj.AccountNo;
                        b.IFSCCode = obj.IFSCCode;
                        if (obj.EmpId != UserId)
                        {
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                        }
                        b.EmpId = obj.EmpId == 0 ? UserId : obj.EmpId;
                        b.CreateBy = UserId;
                        b.CreateDate = System.DateTime.Now;
                        b.IpAddress = IpAddress;
                        b.RefDocument = obj.RefDocument;
                        b.IsActive = 1;
                        b.ActiveFrom = obj.ActiveFrom1;
                        db.tbl_UserBankDetail.Add(b);
                        db.SaveChanges();
                        Id = 1;

                    }

                }
            }
            return Id;
        }

        public int UpdateBankDetail(BankModel obj, int UserId, string IpAddress)
        {
            if (obj.ActiveFrom != null && obj.ActiveFrom != "dd/mm/yyyy")
                obj.ActiveFrom1 = Convert.ToDateTime(obj.ActiveFrom, culture);

            if (obj.ActiveTo != null && obj.ActiveTo != "dd/mm/yyyy")
                obj.ActiveTo2 = Convert.ToDateTime(obj.ActiveTo, culture);

            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var s = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.Id == obj.UpdateId).FirstOrDefault();
                var ch = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.AccountNo == obj.AccountNo).FirstOrDefault();
                if (ch != null)
                {
                    if (s.Id != ch.Id)
                        Id = 2;
                    else
                    {
                        tbl_UserBankDetailHistory h = new tbl_UserBankDetailHistory();
                        h.AccountNo = s.AccountNo;
                        h.ApproveDate = s.ApproveDate;
                        h.ApprovedBy = s.ApprovedBy;
                        h.BankAddress = s.BankAddress;
                        h.BankName = s.BankName;
                        h.CreateBy = s.CreateBy;
                        h.CreateDate = s.CreateDate;
                        h.EmpId = s.EmpId;
                        h.IFSCCode = s.IFSCCode;

                        h.IsActive = s.IsActive;
                        h.ActiveFrom = s.ActiveFrom;
                        h.ActiveTo = s.ActiveTo;

                        h.IpAddress = s.IpAddress;
                        h.RefDocument = s.RefDocument;
                        h.UpdateBy = s.UpdateBy;
                        h.UpdateOn = s.UpdateOn;
                        db.tbl_UserBankDetailHistory.Add(h);

                        s.BankAddress = obj.BankAddress;
                        s.BankName = obj.BankName;
                        s.AccountNo = obj.AccountNo;
                        s.IFSCCode = obj.IFSCCode;

                        if (obj.ActiveTo != null && obj.ActiveTo != "dd/mm/yyyy")
                        {
                            s.IsActive = 0;
                            s.ActiveFrom = obj.ActiveFrom1;
                            s.ActiveTo = obj.ActiveTo2;

                        }
                        else
                        {
                            var ch1 = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.IsActive == 1).FirstOrDefault();
                            if (ch1 != null)
                            {
                                ch1.IsActive = 0;
                                ch1.ActiveTo = obj.ActiveFrom1.AddDays(-1);
                            }
                            s.IsActive = 1;
                            s.ActiveFrom = obj.ActiveFrom1;
                            s.ActiveTo = null;
                        }

                        if (obj.EmpId != UserId)
                        {
                            s.ApprovedBy = UserId;
                            s.ApproveDate = System.DateTime.Now;
                        }
                        else
                        {
                            s.ApprovedBy = 0;
                            s.ApproveDate = null;
                        }
                        s.UpdateBy = UserId;
                        s.UpdateOn = System.DateTime.Now;
                        s.IpAddress = IpAddress;
                        if (!string.IsNullOrEmpty(obj.RefDocument))
                            s.RefDocument = obj.RefDocument;
                        db.Entry(s).State = EntityState.Modified;
                        db.SaveChanges();
                        Id = 1;
                    }
                }
                else
                {
                    tbl_UserBankDetailHistory h = new tbl_UserBankDetailHistory();
                    h.AccountNo = s.AccountNo;
                    h.ApproveDate = s.ApproveDate;
                    h.ApprovedBy = s.ApprovedBy;
                    h.BankAddress = s.BankAddress;
                    h.BankName = s.BankName;
                    h.CreateBy = s.CreateBy;
                    h.CreateDate = s.CreateDate;
                    h.EmpId = s.EmpId;
                    h.IFSCCode = s.IFSCCode;
                    h.IpAddress = s.IpAddress;
                    h.RefDocument = s.RefDocument;
                    h.UpdateBy = s.UpdateBy;
                    h.UpdateOn = s.UpdateOn;

                    h.IsActive = s.IsActive;
                    h.ActiveFrom = s.ActiveFrom;
                    h.ActiveTo = s.ActiveTo;

                    db.tbl_UserBankDetailHistory.Add(h);

                    s.BankAddress = obj.BankAddress;
                    s.BankName = obj.BankName;
                    s.AccountNo = obj.AccountNo;
                    s.IFSCCode = obj.IFSCCode;


                    if (obj.ActiveTo != null && obj.ActiveTo != "dd/mm/yyyy")
                    {
                        s.IsActive = 0;
                        s.ActiveFrom = obj.ActiveFrom1;
                        s.ActiveTo = obj.ActiveTo2;
                    }
                    else
                    {
                        var ch1 = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.IsActive == 1).FirstOrDefault();
                        if (ch1 != null)
                        {
                            ch1.IsActive = 0;
                            ch1.ActiveTo = obj.ActiveFrom1.AddDays(-1);
                        }
                        s.IsActive = 1;
                        s.ActiveFrom = obj.ActiveFrom1;
                        s.ActiveTo = null;
                    }


                    if (obj.EmpId != UserId)
                    {
                        s.ApprovedBy = UserId;
                        s.ApproveDate = System.DateTime.Now;
                    }
                    else
                    {
                        s.ApprovedBy = 0;
                        s.ApproveDate = null;
                    }
                    s.UpdateBy = UserId;
                    s.UpdateOn = System.DateTime.Now;
                    s.IpAddress = IpAddress;
                    if (!string.IsNullOrEmpty(obj.RefDocument))
                        s.RefDocument = obj.RefDocument;
                    db.Entry(s).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }

                //var old = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.Id == obj.UpdateId).FirstOrDefault();
                //if (obj.ActiveTo != null)
                //{
                //    old.IsActive = 0;
                //    old.ActiveFrom = obj.ActiveFrom1;
                //    old.ActiveTo = obj.ActiveTo2;
                //    db.SaveChanges();
                //}
                //else
                //{
                //    var ch1 = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.IsActive == 1).FirstOrDefault();
                //    if (ch1 != null)
                //    {
                //        ch1.IsActive = 0;
                //        ch1.ActiveTo = obj.ActiveTo2;
                //        db.SaveChanges();
                //    }

                //    old.IsActive = 1;
                //    old.ActiveFrom = obj.ActiveFrom1;
                //    old.ActiveTo = null;
                //    db.SaveChanges();
                //}
            }
            return Id;
        }
        public int UpdateBankDocument(BankModel obj, int UserId, string IpAddress)
        {
            if (obj.ActiveFrom != null && obj.ActiveFrom != "dd/mm/yyyy")
                obj.ActiveFrom1 = Convert.ToDateTime(obj.ActiveFrom, culture);

            if (obj.ActiveTo != null && obj.ActiveTo != "dd/mm/yyyy")
                obj.ActiveTo2 = Convert.ToDateTime(obj.ActiveTo, culture);

            int Id = 0;

            using (var db = new HRDataEntities())
            {
                var s = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.Id == obj.UpdateId).FirstOrDefault();
                tbl_UserBankDetailHistory h = new tbl_UserBankDetailHistory();
                h.AccountNo = s.AccountNo;
                h.ApproveDate = s.ApproveDate;
                h.ApprovedBy = s.ApprovedBy;
                h.BankAddress = s.BankAddress;
                h.BankName = s.BankName;
                h.CreateBy = s.CreateBy;
                h.CreateDate = s.CreateDate;
                h.EmpId = s.EmpId;
                h.IFSCCode = s.IFSCCode;
                h.IpAddress = s.IpAddress;
                h.RefDocument = s.RefDocument;
                h.UpdateBy = s.UpdateBy;
                h.UpdateOn = s.UpdateOn;

                h.IsActive = s.IsActive;
                h.ActiveFrom = s.ActiveFrom;
                h.ActiveTo = s.ActiveTo;

                db.tbl_UserBankDetailHistory.Add(h);

                //if (obj.ActiveTo != null && obj.ActiveTo != "dd/mm/yyyy")
                //{
                //    s.IsActive = 0;
                //    s.ActiveFrom = obj.ActiveFrom1;
                //    s.ActiveTo = obj.ActiveTo2;
                //}
                //else
                //{
                //    var ch1 = db.tbl_UserBankDetail.Where(x => x.EmpId == obj.EmpId && x.IsActive == 1).FirstOrDefault();
                //    if (ch1 != null)
                //    {
                //        ch1.IsActive = 0;
                //        ch1.ActiveTo = obj.ActiveFrom1.AddDays(-1);
                //    }
                //    s.IsActive = 1;
                //    s.ActiveFrom = obj.ActiveFrom1;
                //    s.ActiveTo = null;
                //}

                if (obj.EmpId != UserId)
                {
                    s.ApprovedBy = UserId;
                    s.ApproveDate = System.DateTime.Now;
                }
                else
                {
                    s.ApprovedBy = 0;
                    s.ApproveDate = null;
                }
                s.UpdateBy = UserId;
                s.UpdateOn = System.DateTime.Now;
                s.IpAddress = IpAddress;
                s.RefDocument = obj.RefDocument;
                db.Entry(s).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;
            }

            return Id;
        }
        public List<BankList> GetUserBankDateList(int EmpId)
        {
            List<BankList> obj = new List<BankList>();
            using (var db = new HRDataEntities())
            {
                obj = (from s in db.tbl_UserBankDetail.Where(x => x.EmpId == EmpId && x.IsActive == 1).OrderByDescending(z => z.ActiveFrom).ToList()
                       select new BankList
                       {
                           ActiveFrom = s.ActiveFrom != null ? Convert.ToDateTime(s.ActiveFrom, culture).ToString("dd/MM/yyyy") : "",

                       }).ToList();

            }
            return obj;
        }
        #endregion
        #region Address Detail
        public List<AddressList> GetUserAddressList(int EmpId)
        {
            List<AddressList> obj = new List<AddressList>();
            using (var db = new HRDataEntities())
            {
                obj = (from s in db.tbl_UserAddressDetail.Where(x => x.EmpId == EmpId).OrderBy(z => z.Id).ToList()
                       select new AddressList
                       {
                           Address = s.Address,
                           AddressType = s.AddressType,
                           ApprovedBy = Convert.ToInt32(s.ApprovedBy) != 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                           ApprovedDate = s.ApproveDate == null ? null : Convert.ToDateTime(s.ApproveDate, culture).ToString("dd/MM/yyyy"),
                           EmpId = Convert.ToInt32(s.EmpId),
                           UpdateId = s.Id,
                           RefDocument = s.RefDocument == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.RefDocument,
                       }).ToList();

            }
            return obj;
        }
        public int InsertAddressDetail(UserAddressModel obj, int UserId, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                if (obj.EmpId == 0)
                    obj.EmpId = UserId;
                var ch = db.tbl_UserAddressDetail.Where(x => x.EmpId == obj.EmpId && x.AddressType == obj.AddressType).FirstOrDefault();
                if (ch != null)
                {
                    Id = 2;
                }
                else
                {
                    tbl_UserAddressDetail b = new tbl_UserAddressDetail();
                    b.AddressType = obj.AddressType;
                    b.Address = obj.Address;
                    if (obj.EmpId != UserId)
                    {
                        b.ApprovedBy = UserId;
                        b.ApproveDate = System.DateTime.Now;
                    }
                    else
                        b.ApprovedBy = 0;
                    b.EmpId = obj.EmpId;
                    b.CreateBy = UserId;
                    b.CreateDate = System.DateTime.Now;
                    b.IpAddress = IpAddress;
                    b.RefDocument = obj.RefDocument;
                    db.tbl_UserAddressDetail.Add(b);
                    db.SaveChanges();
                    Id = 1;
                }
            }
            return Id;
        }
        public int UpdateaddressDetail(UserAddressModel obj, int UserId, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var s = db.tbl_UserAddressDetail.Where(x => x.EmpId == obj.EmpId && x.Id == obj.UpdateId).FirstOrDefault();
                var ch = db.tbl_UserAddressDetail.Where(x => x.EmpId == obj.EmpId && x.AddressType == obj.AddressType).FirstOrDefault();
                if (ch != null)
                {
                    if (s.Id != ch.Id)
                        Id = 2;
                    else
                    {
                        tbl_UserAddressDetailHistory h = new tbl_UserAddressDetailHistory();
                        h.AddressType = s.AddressType;
                        h.ApproveDate = s.ApproveDate;
                        h.ApprovedBy = s.ApprovedBy;
                        h.Address = s.Address;
                        h.CreateBy = s.CreateBy;
                        h.CreateDate = s.CreateDate;
                        h.EmpId = s.EmpId;
                        h.IpAddress = s.IpAddress;
                        h.RefDocument = s.RefDocument;
                        h.UpdateBy = s.UpdateBy;
                        h.UpdateOn = s.UpdateOn;
                        db.tbl_UserAddressDetailHistory.Add(h);

                        s.Address = obj.Address;
                        s.AddressType = obj.AddressType;
                        if (obj.EmpId != UserId)
                        {
                            s.ApprovedBy = UserId;
                            s.ApproveDate = System.DateTime.Now;
                        }
                        else
                        {
                            s.ApprovedBy = 0;
                            s.ApproveDate = null;
                        }
                        s.UpdateBy = UserId;
                        s.UpdateOn = System.DateTime.Now;
                        s.IpAddress = IpAddress;
                        if (!string.IsNullOrEmpty(obj.RefDocument))
                            s.RefDocument = obj.RefDocument;
                        db.Entry(s).State = EntityState.Modified;
                        db.SaveChanges();
                        Id = 1;
                    }
                }
                else
                {
                    tbl_UserAddressDetailHistory h = new tbl_UserAddressDetailHistory();
                    h.AddressType = s.AddressType;
                    h.ApproveDate = s.ApproveDate;
                    h.ApprovedBy = s.ApprovedBy;
                    h.Address = s.Address;
                    h.CreateBy = s.CreateBy;
                    h.CreateDate = s.CreateDate;
                    h.EmpId = s.EmpId;
                    h.IpAddress = s.IpAddress;
                    h.RefDocument = s.RefDocument;
                    h.UpdateBy = s.UpdateBy;
                    h.UpdateOn = s.UpdateOn;
                    db.tbl_UserAddressDetailHistory.Add(h);

                    s.Address = obj.Address;
                    s.AddressType = obj.AddressType;
                    if (obj.EmpId != UserId)
                    {
                        s.ApprovedBy = UserId;
                        s.ApproveDate = System.DateTime.Now;
                    }
                    else
                    {
                        s.ApprovedBy = 0;
                        s.ApproveDate = null;
                    }
                    s.UpdateBy = UserId;
                    s.UpdateOn = System.DateTime.Now;
                    s.IpAddress = IpAddress;
                    if (!string.IsNullOrEmpty(obj.RefDocument))
                        s.RefDocument = obj.RefDocument;
                    db.Entry(s).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
            }
            return Id;
        }

        public int UpdateAddressDocument(UserAddressModel obj, int UserId, string IpAddress)
        {
            int Id = 0;

            using (var db = new HRDataEntities())
            {
                var s = db.tbl_UserAddressDetail.Where(x => x.EmpId == obj.EmpId && x.Id == obj.UpdateId).FirstOrDefault();

                tbl_UserAddressDetailHistory h = new tbl_UserAddressDetailHistory();
                h.AddressType = s.AddressType;
                h.ApproveDate = s.ApproveDate;
                h.ApprovedBy = s.ApprovedBy;
                h.Address = s.Address;
                h.CreateBy = s.CreateBy;
                h.CreateDate = s.CreateDate;
                h.EmpId = s.EmpId;
                h.IpAddress = s.IpAddress;
                h.RefDocument = s.RefDocument;
                h.UpdateBy = s.UpdateBy;
                h.UpdateOn = s.UpdateOn;
                db.tbl_UserAddressDetailHistory.Add(h);

                if (obj.EmpId != UserId)
                {
                    s.ApprovedBy = UserId;
                    s.ApproveDate = System.DateTime.Now;
                }
                else
                {
                    s.ApprovedBy = 0;
                    s.ApproveDate = null;
                }
                s.UpdateBy = UserId;
                s.UpdateOn = System.DateTime.Now;
                s.IpAddress = IpAddress;
                s.RefDocument = obj.RefDocument;
                db.Entry(s).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;
            }

            return Id;
        }
        #endregion
        #region Other Detail
        public List<UserOtherDetailList> GetUserOtherDetailList(int EmpId)
        {
            List<UserOtherDetailList> obj = new List<UserOtherDetailList>();
            using (var db = new HRDataEntities())
            {
                obj = (from s in db.tbl_UserOtherDetail.Where(x => x.EmpId == EmpId).OrderBy(z => z.Id).ToList()
                       select new UserOtherDetailList
                       {
                           DetailTypeName = db.tbl_OtherDetailType.Where(x => x.Id == s.DetailTypeId).FirstOrDefault().TypeName,
                           DetailType = s.DetailType,
                           DetailTypeId = Convert.ToInt32(s.DetailTypeId),
                           ContactName = s.ContactName,
                           ApprovedBy = Convert.ToInt32(s.ApprovedBy) != 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                           ApprovedDate = s.ApproveDate == null ? null : Convert.ToDateTime(s.ApproveDate, culture).ToString("dd/MM/yyyy"),
                           EmpId = Convert.ToInt32(s.EmpId),
                           UpdateId = s.Id,
                           RefDocument = s.RefDocument == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.RefDocument,
                       }).ToList();

            }
            return obj;
        }
        public int InsertUesrOtherDetail(UserOtherDetailModel obj, int UserId, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                if (obj.EmpId == 0)
                    obj.EmpId = UserId;
                var ch = db.tbl_UserOtherDetail.Where(x => x.EmpId == obj.EmpId && x.DetailTypeId == obj.DetailTypeId && x.DetailType == obj.DetailType).FirstOrDefault();
                if (ch != null)
                {
                    Id = 2;
                }
                else
                {
                    tbl_UserOtherDetail b = new tbl_UserOtherDetail();
                    b.DetailTypeId = obj.DetailTypeId;
                    b.DetailType = obj.DetailType;
                    b.ContactName = obj.ContactName;
                    if (obj.EmpId != UserId)
                    {
                        b.ApprovedBy = UserId;
                        b.ApproveDate = System.DateTime.Now;
                    }
                    else
                    {
                        b.ApprovedBy = 0;
                    }
                    b.EmpId = obj.EmpId;
                    b.CreateBy = UserId;
                    b.CreateDate = System.DateTime.Now;
                    b.IpAddress = IpAddress;
                    b.RefDocument = obj.RefDocument;
                    db.tbl_UserOtherDetail.Add(b);
                    db.SaveChanges();
                    Id = 1;
                }
            }
            return Id;
        }
        public int UpdateUserOtherDetail(UserOtherDetailModel obj, int UserId, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var s = db.tbl_UserOtherDetail.Where(x => x.EmpId == obj.EmpId && x.Id == obj.UpdateId).FirstOrDefault();
                var ch = db.tbl_UserOtherDetail.Where(x => x.EmpId == obj.EmpId && x.DetailTypeId == obj.DetailTypeId && x.DetailType == obj.DetailType).FirstOrDefault();
                if (ch != null)
                {
                    if (s.Id != ch.Id)
                        Id = 2;
                    else
                    {
                        tbl_UserOtherDetailHistory h = new tbl_UserOtherDetailHistory();
                        h.DetailTypeId = s.DetailTypeId;
                        h.ApproveDate = s.ApproveDate;
                        h.ApprovedBy = s.ApprovedBy;
                        h.DetailType = s.DetailType;
                        h.ContactName = s.ContactName;
                        h.CreateBy = s.CreateBy;
                        h.CreateDate = s.CreateDate;
                        h.EmpId = s.EmpId;
                        h.IpAddress = s.IpAddress;
                        h.RefDocument = s.RefDocument;
                        h.UpdateBy = s.UpdateBy;
                        h.UpdateOn = s.UpdateOn;
                        db.tbl_UserOtherDetailHistory.Add(h);

                        s.DetailType = obj.DetailType;
                        s.DetailTypeId = obj.DetailTypeId;
                        s.ContactName = obj.ContactName;
                        if (obj.EmpId != UserId)
                        {
                            s.ApprovedBy = UserId;
                            s.ApproveDate = System.DateTime.Now;
                        }
                        else
                        {
                            s.ApprovedBy = 0;
                            s.ApproveDate = null;
                        }
                        s.UpdateBy = UserId;
                        s.UpdateOn = System.DateTime.Now;
                        s.IpAddress = IpAddress;
                        if (!string.IsNullOrEmpty(obj.RefDocument))
                            s.RefDocument = obj.RefDocument;
                        db.Entry(s).State = EntityState.Modified;
                        db.SaveChanges();
                        Id = 1;
                    }
                }
                else
                {
                    tbl_UserOtherDetailHistory h = new tbl_UserOtherDetailHistory();
                    h.DetailTypeId = s.DetailTypeId;
                    h.ApproveDate = s.ApproveDate;
                    h.ApprovedBy = s.ApprovedBy;
                    h.DetailType = s.DetailType;
                    h.ContactName = s.ContactName;
                    h.CreateBy = s.CreateBy;
                    h.CreateDate = s.CreateDate;
                    h.EmpId = s.EmpId;
                    h.IpAddress = s.IpAddress;
                    h.RefDocument = s.RefDocument;
                    h.UpdateBy = s.UpdateBy;
                    h.UpdateOn = s.UpdateOn;
                    db.tbl_UserOtherDetailHistory.Add(h);

                    s.DetailType = obj.DetailType;
                    s.DetailTypeId = obj.DetailTypeId;
                    s.ContactName = obj.ContactName;
                    if (obj.EmpId != UserId)
                    {
                        s.ApprovedBy = UserId;
                        s.ApproveDate = System.DateTime.Now;
                    }
                    else
                    {
                        s.ApprovedBy = 0;
                        s.ApproveDate = null;
                    }
                    s.UpdateBy = UserId;
                    s.UpdateOn = System.DateTime.Now;
                    s.IpAddress = IpAddress;
                    db.Entry(s).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
            }
            return Id;
        }
        public int UpdateOtherDetailDocument(UserOtherDetailModel obj, int UserId, string IpAddress)
        {
            int Id = 0;

            using (var db = new HRDataEntities())
            {
                var s = db.tbl_UserOtherDetail.Where(x => x.EmpId == obj.EmpId && x.Id == obj.UpdateId).FirstOrDefault();

                tbl_UserOtherDetailHistory h = new tbl_UserOtherDetailHistory();
                h.DetailTypeId = s.DetailTypeId;
                h.ApproveDate = s.ApproveDate;
                h.ApprovedBy = s.ApprovedBy;
                h.DetailType = s.DetailType;
                h.ContactName = s.ContactName;
                h.CreateBy = s.CreateBy;
                h.CreateDate = s.CreateDate;
                h.EmpId = s.EmpId;
                h.IpAddress = s.IpAddress;
                h.RefDocument = s.RefDocument;
                h.UpdateBy = s.UpdateBy;
                h.UpdateOn = s.UpdateOn;
                db.tbl_UserOtherDetailHistory.Add(h);
                if (obj.EmpId != UserId)
                {
                    s.ApprovedBy = UserId;
                    s.ApproveDate = System.DateTime.Now;
                }
                else
                {
                    s.ApprovedBy = 0;
                    s.ApproveDate = null;
                }
                s.UpdateBy = UserId;
                s.UpdateOn = System.DateTime.Now;
                s.IpAddress = IpAddress;
                if (!string.IsNullOrEmpty(obj.RefDocument))
                    s.RefDocument = obj.RefDocument;
                db.Entry(s).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;
            }

            return Id;
        }
        #endregion
        #region Bank Approval List
        public List<BankList> GetUserBankApprovalList(int EmpId, int ApproveId)
        {
            List<BankList> obj = new List<BankList>();
            List<tbl_UserBankDetail> rs = new List<tbl_UserBankDetail>();
            using (var db = new HRDataEntities())
            {
                if (EmpId == 0)
                {
                    if (ApproveId == 0)
                    {
                        rs = db.tbl_UserBankDetail.OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 1)
                    {
                        rs = db.tbl_UserBankDetail.Where(x => (x.ApprovedBy == null ? 0 : x.ApprovedBy) > 0).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 2)
                    {
                        rs = db.tbl_UserBankDetail.Where(x => (x.ApprovedBy == null ? 0 : x.ApprovedBy) == 0).OrderBy(z => z.Id).ToList();
                    }
                }
                else
                {
                    if (ApproveId == 0)
                    {
                        rs = db.tbl_UserBankDetail.Where(x => x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 1)
                    {
                        rs = db.tbl_UserBankDetail.Where(x => (x.ApprovedBy == null ? 0 : x.ApprovedBy) > 0 && x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 2)
                    {
                        rs = db.tbl_UserBankDetail.Where(x => (x.ApprovedBy == null ? 0 : x.ApprovedBy) == 0 && x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                }

                if (rs.Count > 0)
                {
                    foreach (var s in rs)
                    {
                        BankList y = new BankList()
                        {
                            EmpName = db.tbl_UserDetail.Where(z => z.EmpId == s.EmpId).FirstOrDefault().EmpName,
                            BankName = s.BankName,
                            BankAddress = s.BankAddress,
                            AccountNo = s.AccountNo,
                            IFSCCode = s.IFSCCode,
                            Status = Convert.ToInt32(s.ApprovedBy) != 0 ? "Approved" : "Pending",
                            ApprovedBy = Convert.ToInt32(s.ApprovedBy) != 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                            ApprovedDate = s.ApproveDate == null ? null : Convert.ToDateTime(s.ApproveDate, culture).ToString("dd/MM/yyyy"),
                            EmpId = Convert.ToInt32(s.EmpId),
                            RefDocument = s.RefDocument == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Bank + "/" + s.RefDocument,
                            UpdateId = s.Id,
                        };
                        obj.Add(y);
                    }
                }
            }
            return obj;
        }
        public string ApprovedBankData(int UpdateId, int UserId, int EmpId, string IpAddress)
        {
            string Result = "NO";
            using (var db = new HRDataEntities())
            {
                var rs = db.tbl_UserBankDetail.Where(x => x.EmpId == EmpId && x.Id == UpdateId).FirstOrDefault();
                tbl_UserBankDetailHistory H = new tbl_UserBankDetailHistory()
                {
                    //Id = rs.Id,
                    EmpId = rs.EmpId,
                    BankName = rs.BankName,
                    BankAddress = rs.BankAddress,
                    AccountNo = rs.AccountNo,
                    IFSCCode = rs.IFSCCode,
                    RefDocument = rs.RefDocument,
                    ApprovedBy = rs.ApprovedBy,
                    ApproveDate = rs.ApproveDate,
                    CreateBy = rs.CreateBy,
                    CreateDate = rs.CreateDate,
                    UpdateBy = rs.UpdateBy,
                    UpdateOn = rs.UpdateOn,
                    IpAddress = rs.IpAddress,
                };
                db.tbl_UserBankDetailHistory.Add(H);
                rs.ApproveDate = System.DateTime.Now;
                rs.ApprovedBy = UserId;
                rs.IpAddress = IpAddress;
                rs.UpdateOn = System.DateTime.Now;
                rs.UpdateBy = UserId;
                db.Entry(rs).State = EntityState.Modified;
                db.SaveChanges();
                Result = "OK";
            }
            return Result;
        }
        #endregion
        #region Address Detail Approval List
        public List<AddressList> GetUserAddressApprovalList(int EmpId, int ApproveId)
        {
            List<AddressList> obj = new List<AddressList>();
            List<tbl_UserAddressDetail> rs = new List<tbl_UserAddressDetail>();
            using (var db = new HRDataEntities())
            {
                if (EmpId == 0)
                {
                    if (ApproveId == 0)
                    {
                        rs = db.tbl_UserAddressDetail.OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 1)
                    {
                        rs = db.tbl_UserAddressDetail.Where(x => x.ApprovedBy > 0).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 2)
                    {
                        rs = db.tbl_UserAddressDetail.Where(x => x.ApprovedBy == 0).OrderBy(z => z.Id).ToList();
                    }
                }
                else
                {
                    if (ApproveId == 0)
                    {
                        rs = db.tbl_UserAddressDetail.Where(x => x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 1)
                    {
                        rs = db.tbl_UserAddressDetail.Where(x => x.ApprovedBy > 0 && x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 2)
                    {
                        rs = db.tbl_UserAddressDetail.Where(x => x.ApprovedBy == 0 && x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                }

                if (rs.Count > 0)
                {
                    foreach (var s in rs)
                    {
                        AddressList y = new AddressList()
                        {
                            EmpName = db.tbl_UserDetail.Where(z => z.EmpId == s.EmpId).FirstOrDefault().EmpName,
                            Address = s.Address,
                            AddressType = s.AddressType,
                            ApprovedBy = Convert.ToInt32(s.ApprovedBy) != 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                            ApprovedDate = s.ApproveDate == null ? null : Convert.ToDateTime(s.ApproveDate, culture).ToString("dd/MM/yyyy"),
                            EmpId = Convert.ToInt32(s.EmpId),
                            UpdateId = s.Id,
                            RefDocument = s.RefDocument == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_PD + "/" + s.RefDocument,
                            Status = Convert.ToInt32(s.ApprovedBy) != 0 ? "Approved" : "Pending",

                        };
                        obj.Add(y);
                    }
                }
            }
            return obj;
        }
        public string ApprovedAddressDetailData(int UpdateId, int UserId, int EmpId, string IpAddress)
        {
            string Result = "NO";
            using (var db = new HRDataEntities())
            {
                var rs = db.tbl_UserAddressDetail.Where(x => x.EmpId == EmpId && x.Id == UpdateId).FirstOrDefault();
                tbl_UserAddressDetailHistory H = new tbl_UserAddressDetailHistory()
                {
                    Id = rs.Id,
                    EmpId = rs.EmpId,
                    Address = rs.Address,
                    AddressType = rs.AddressType,
                    RefDocument = rs.RefDocument,
                    ApprovedBy = rs.ApprovedBy,
                    ApproveDate = rs.ApproveDate,
                    CreateBy = rs.CreateBy,
                    CreateDate = rs.CreateDate,
                    UpdateBy = rs.UpdateBy,
                    UpdateOn = rs.UpdateOn,
                    IpAddress = rs.IpAddress,
                };
                db.tbl_UserAddressDetailHistory.Add(H);
                rs.ApproveDate = System.DateTime.Now;
                rs.ApprovedBy = UserId;
                rs.IpAddress = IpAddress;
                rs.UpdateOn = System.DateTime.Now;
                rs.UpdateBy = UserId;
                db.Entry(rs).State = EntityState.Modified;
                db.SaveChanges();
                Result = "OK";
            }
            return Result;
        }
        #endregion

        #region Other Detail Approval List
        public List<UserOtherDetailList> GetUserOtherApprovalList(int EmpId, int ApproveId)
        {
            List<UserOtherDetailList> obj = new List<UserOtherDetailList>();
            List<tbl_UserOtherDetail> rs = new List<tbl_UserOtherDetail>();
            using (var db = new HRDataEntities())
            {
                if (EmpId == 0)
                {
                    if (ApproveId == 0)
                    {
                        rs = db.tbl_UserOtherDetail.OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 1)
                    {
                        rs = db.tbl_UserOtherDetail.Where(x => x.ApprovedBy > 0).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 2)
                    {
                        rs = db.tbl_UserOtherDetail.Where(x => x.ApprovedBy == 0).OrderBy(z => z.Id).ToList();
                    }
                }
                else
                {
                    if (ApproveId == 0)
                    {
                        rs = db.tbl_UserOtherDetail.Where(x => x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 1)
                    {
                        rs = db.tbl_UserOtherDetail.Where(x => x.ApprovedBy > 0 && x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 2)
                    {
                        rs = db.tbl_UserOtherDetail.Where(x => x.ApprovedBy == 0 && x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                }

                if (rs.Count > 0)
                {
                    foreach (var s in rs)
                    {
                        UserOtherDetailList y = new UserOtherDetailList()
                        {
                            EmpName = db.tbl_UserDetail.Where(z => z.EmpId == s.EmpId).FirstOrDefault().EmpName,
                            DetailTypeName = db.tbl_OtherDetailType.Where(x => x.Id == s.DetailTypeId).FirstOrDefault().TypeName,
                            DetailType = s.DetailType,
                            DetailTypeId = Convert.ToInt32(s.DetailTypeId),
                            ContactName = s.ContactName,
                            ApprovedBy = Convert.ToInt32(s.ApprovedBy) != 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                            ApprovedDate = s.ApproveDate == null ? null : Convert.ToDateTime(s.ApproveDate, culture).ToString("dd/MM/yyyy"),
                            EmpId = Convert.ToInt32(s.EmpId),
                            UpdateId = s.Id,
                            RefDocument = s.RefDocument == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_OtherDoc + "/" + s.RefDocument,
                            Status = Convert.ToInt32(s.ApprovedBy) != 0 ? "Approved" : "Pending",

                        };
                        obj.Add(y);
                    }
                }
            }
            return obj;
        }
        public string ApprovedOtherDetailData(int UpdateId, int UserId, int EmpId, string IpAddress)
        {
            string Result = "NO";
            using (var db = new HRDataEntities())
            {
                var rs = db.tbl_UserOtherDetail.Where(x => x.EmpId == EmpId && x.Id == UpdateId).FirstOrDefault();
                tbl_UserOtherDetailHistory H = new tbl_UserOtherDetailHistory()
                {
                    Id = rs.Id,
                    EmpId = rs.EmpId,
                    DetailType = rs.DetailType,
                    DetailTypeId = rs.DetailTypeId,
                    ContactName = rs.ContactName,
                    RefDocument = rs.RefDocument,
                    ApprovedBy = rs.ApprovedBy,
                    ApproveDate = rs.ApproveDate,
                    CreateBy = rs.CreateBy,
                    CreateDate = rs.CreateDate,
                    UpdateBy = rs.UpdateBy,
                    UpdateOn = rs.UpdateOn,
                    IpAddress = rs.IpAddress,
                };
                db.tbl_UserOtherDetailHistory.Add(H);
                rs.ApproveDate = System.DateTime.Now;
                rs.ApprovedBy = UserId;
                rs.IpAddress = IpAddress;
                rs.UpdateOn = System.DateTime.Now;
                rs.UpdateBy = UserId;
                db.Entry(rs).State = EntityState.Modified;
                db.SaveChanges();
                Result = "OK";
            }
            return Result;
        }
        #endregion
        #region User Detail Approval List
        public List<UserList> GetUserApprovalList(int EmpId, int ApproveId)
        {
            List<UserList> obj = new List<UserList>();
            List<tbl_UserDetail> rs = new List<tbl_UserDetail>();
            using (var db = new HRDataEntities())
            {
                if (EmpId == 0)
                {
                    if (ApproveId == 0)
                    {
                        rs = db.tbl_UserDetail.OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 1)
                    {
                        rs = db.tbl_UserDetail.Where(x => x.ApprovedBy > 0).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 2)
                    {
                        rs = db.tbl_UserDetail.Where(x => x.ApprovedBy == 0).OrderBy(z => z.Id).ToList();
                    }
                }
                else
                {
                    if (ApproveId == 0)
                    {
                        rs = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 1)
                    {
                        rs = db.tbl_UserDetail.Where(x => x.ApprovedBy > 0 && x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 2)
                    {
                        rs = db.tbl_UserDetail.Where(x => x.ApprovedBy == 0 && x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                }

                if (rs.Count > 0)
                {
                    foreach (var s in rs)
                    {
                        UserList y = new UserList()
                        {
                            EmpId = s.EmpId,
                            EmpCode = (s.EmpCode != null && s.EmpCode != "") ? s.EmpCode : "",
                            Title = Convert.ToInt32(s.Title),
                            EmpName = s.EmpName,
                            MobileNo = s.MobileNo.ToString(),
                            LoginId = db.tbl_LoginMaster.Where(x => x.EmpId == s.EmpId).FirstOrDefault().LoginId,
                            Password = db.tbl_LoginMaster.Where(x => x.EmpId == s.EmpId).FirstOrDefault().Password,
                            IsActive = Convert.ToInt32(s.IsActive),
                            CreateBy = Convert.ToInt32(s.CreateBy),
                            CreateDate = Convert.ToDateTime(s.CreateDate, culture).ToString("dd/MM/yyyy"),
                            OfficialEmailId = s.OfficialEmailId,
                            PersonalEmailId = s.PersonalEmailId,
                            AlternateEmailId = s.AlternateEmailId,
                            Status = s.IsActive == 1 ? "Active" : "InActive",
                            JoiningDate = s.JoiningDate == null ? null : Convert.ToDateTime(s.JoiningDate, culture).ToString("dd/MM/yyyy"),
                            AsPerLatterJoiningDate = s.AsPerLatterJoiningDate == null ? null : Convert.ToDateTime(s.AsPerLatterJoiningDate, culture).ToString("dd/MM/yyyy"),
                            UserImage = s.UserImage,
                            UserImageLoc = (s.UserImage == "" || s.UserImage == null) ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_ProfileImage + "/" + s.UserImage,
                            UserType = Convert.ToInt32(s.UserType),
                            UserTypeName = Convert.ToInt32(s.UserType) != 0 ? db.tbl_LoginUesrType.Where(x => x.LTId == s.UserType).FirstOrDefault().UserType : "",
                            AStatus = Convert.ToInt32(s.ApprovedBy) != 0 ? "Approved" : "Pending",

                        };
                        obj.Add(y);
                    }
                }
            }
            return obj;
        }
        public string ApprovedUserDetailData(int UserId, int EmpId, string IpAddress, int RoleId)
        {
            string Result = "NO";
            using (var db = new HRDataEntities())
            {
                var rs = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).FirstOrDefault();

                tbl_ProfileChangeHistory His = new tbl_ProfileChangeHistory();
                His.EmpId = rs.EmpId;
                His.ChnageName = "Approve Detail";
                His.ChangeValue = "Approved";
                His.CreateBy = UserId;
                His.CreateDate = DateTime.Now;
                His.IpAddress = IpAddress;
                db.tbl_ProfileChangeHistory.Add(His);
                db.SaveChanges();
                rs.ApprovedDate = System.DateTime.Now;
                rs.ApprovedBy = UserId;
                rs.IpAddress = IpAddress;
                rs.UpdateDate = System.DateTime.Now;
                rs.UpdateBy = UserId;
                db.Entry(rs).State = EntityState.Modified;
                #region User ROle Mapping table
                var r = db.tbl_RoleMapping.Where(z => z.UserId == EmpId).FirstOrDefault();
                tbl_RoleMappingHistory rh = new tbl_RoleMappingHistory()
                {
                    CreateBy = r.CreateBy,
                    CreateDate = r.CreateDate,
                    IpAddress = r.IpAddress,
                    MapId = r.MapId,
                    RoleId = r.RoleId,
                    UpdateBy = r.UpdateBy,
                    UpdateOn = r.UpdateOn,
                    UserId = r.UserId,
                };
                db.tbl_RoleMappingHistory.Add(rh);
                r.RoleId = RoleId;
                r.IpAddress = IpAddress;
                r.UpdateOn = System.DateTime.Now;
                r.UpdateBy = UserId;
                db.Entry(r).State = EntityState.Modified;
                #endregion
                db.SaveChanges();
                Result = "OK";
            }
            return Result;
        }
        #endregion
        #region User EmpCode Detail Approval List
        public List<UserList> GetEMpCodeApprovalList(int EmpId, int ApproveId)
        {
            List<UserList> obj = new List<UserList>();
            List<tbl_UserDetail> rs = new List<tbl_UserDetail>();
            using (var db = new HRDataEntities())
            {
                if (EmpId == 0)
                {
                    if (ApproveId == 0)
                    {
                        rs = db.tbl_UserDetail.OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 1)
                    {
                        rs = db.tbl_UserDetail.Where(x => x.EmpCode != null).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 2)
                    {
                        rs = db.tbl_UserDetail.Where(x => x.EmpCode == null).OrderBy(z => z.Id).ToList();
                    }
                }
                else
                {
                    if (ApproveId == 0)
                    {
                        rs = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 1)
                    {
                        rs = db.tbl_UserDetail.Where(x => x.EmpCode != null && x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                    else if (ApproveId == 2)
                    {
                        rs = db.tbl_UserDetail.Where(x => x.EmpCode == null && x.EmpId == EmpId).OrderBy(z => z.Id).ToList();
                    }
                }

                if (rs.Count > 0)
                {
                    foreach (var s in rs)
                    {
                        UserList y = new UserList()
                        {
                            EmpId = s.EmpId,
                            EmpCode = (s.EmpCode != null && s.EmpCode != "") ? s.EmpCode : "",
                            Title = Convert.ToInt32(s.Title),
                            EmpName = s.EmpName,
                            MobileNo = s.MobileNo.ToString(),
                            LoginId = db.tbl_LoginMaster.Where(x => x.EmpId == s.EmpId).FirstOrDefault().LoginId,
                            Password = db.tbl_LoginMaster.Where(x => x.EmpId == s.EmpId).FirstOrDefault().Password,
                            IsActive = Convert.ToInt32(s.IsActive),
                            CreateBy = Convert.ToInt32(s.CreateBy),
                            CreateDate = Convert.ToDateTime(s.CreateDate, culture).ToString("dd/MM/yyyy"),
                            PersonalEmailId = s.PersonalEmailId,
                            AlternateEmailId = s.AlternateEmailId,
                            Status = s.IsActive == 1 ? "Active" : "InActive",
                            JoiningDate = s.JoiningDate == null ? null : Convert.ToDateTime(s.JoiningDate, culture).ToString("dd/MM/yyyy"),
                            AsPerLatterJoiningDate = s.AsPerLatterJoiningDate == null ? null : Convert.ToDateTime(s.AsPerLatterJoiningDate, culture).ToString("dd/MM/yyyy"),
                            UserImage = s.UserImage,
                            UserImageLoc = (s.UserImage == "" || s.UserImage == null) ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_ProfileImage + "/" + s.UserImage,
                            UserType = Convert.ToInt32(s.UserType),
                            UserTypeName = Convert.ToInt32(s.UserType) != 0 ? db.tbl_LoginUesrType.Where(x => x.LTId == s.UserType).FirstOrDefault().UserType : "",
                            AStatus = Convert.ToInt32(s.ApprovedBy) != 0 ? "Approved" : "Pending",

                        };
                        obj.Add(y);
                    }
                }
            }
            return obj;
        }
        public string ApprovedEmpcodeData(int UserId, int EmpId, string IpAddress, string DOJ, int RoleId)
        {
            string Result = "NO";
            using (var db = new HRDataEntities())
            {
                var rs = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).FirstOrDefault();
                string NId = rs.EmpId.ToString();
                var EmpCode = Convert.ToDateTime(DOJ, culture).Year.ToString() + (Convert.ToDateTime(DOJ, culture).Month.ToString().Length == 1 ? "0" +
                    Convert.ToDateTime(DOJ, culture).Month.ToString() : Convert.ToDateTime(DOJ, culture).Month.ToString())
                    + (NId.Length == 1 ? "000" + NId : NId.Length == 2 ? "00" + NId : NId.Length == 3 ? "0" + NId : NId);
                #region Login Table
                var lg = db.tbl_LoginMaster.Where(x => x.EmpId == EmpId).FirstOrDefault();
                tbl_LoginMasterHistory h = new tbl_LoginMasterHistory()
                {
                    CreateBy = lg.CreateBy,
                    CreateDate = lg.CreateDate,
                    IpAddress = lg.IpAddress,
                    IsActive = lg.IsActive,
                    EmpCode = lg.EmpCode,
                    EmpId = lg.EmpId,
                    LoginId = lg.LoginId,
                    Password = lg.Password,
                    UpdateBy = lg.UpdateBy,
                    UpdateDate = lg.UpdateDate,
                    UserType = lg.UserType,
                };
                db.tbl_LoginMasterHistory.Add(h);
                lg.EmpCode = EmpCode;
                lg.UpdateBy = UserId;
                lg.UpdateDate = System.DateTime.Now;
                lg.IpAddress = IpAddress;
                db.Entry(lg).State = EntityState.Modified;
                #endregion
                #region User Table
                tbl_ProfileChangeHistory His = new tbl_ProfileChangeHistory();
                His.EmpId = rs.EmpId;
                His.ChnageName = "EmpCode";
                His.ChangeValue = "";
                His.CreateBy = UserId;
                His.CreateDate = DateTime.Now;
                His.IpAddress = IpAddress;
                db.tbl_ProfileChangeHistory.Add(His);

                rs.EmpCode = EmpCode;
                rs.ApprovedDate = System.DateTime.Now;
                rs.ApprovedBy = UserId;
                rs.IpAddress = IpAddress;
                rs.UpdateDate = System.DateTime.Now;
                rs.UpdateBy = UserId;
                db.Entry(rs).State = EntityState.Modified;
                #endregion
                #region User ROle Mapping table
                var r = db.tbl_RoleMapping.Where(z => z.UserId == EmpId).FirstOrDefault();
                tbl_RoleMappingHistory rh = new tbl_RoleMappingHistory()
                {
                    CreateBy = r.CreateBy,
                    CreateDate = r.CreateDate,
                    IpAddress = r.IpAddress,
                    MapId = r.MapId,
                    RoleId = r.RoleId,
                    UpdateBy = r.UpdateBy,
                    UpdateOn = r.UpdateOn,
                    UserId = r.UserId,
                };
                db.tbl_RoleMappingHistory.Add(rh);
                r.RoleId = RoleId;
                r.IpAddress = IpAddress;
                r.UpdateOn = System.DateTime.Now;
                r.UpdateBy = UserId;
                db.Entry(r).State = EntityState.Modified;
                #endregion
                db.SaveChanges();
                Result = "OK";
            }
            return Result;
        }
        #endregion

    }
}
