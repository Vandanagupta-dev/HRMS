using HR.DataBase;
using HR.SharedService;
using HRModel;
using HRModel.Admin;
using HRModel.ProfileInfo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace HR.DBService.Repositories
{
    public class AdminRepository
    {
        IFormatProvider culture = new CultureInfo("en-GB", true);
        HRDataEntities db = new HRDataEntities();
        string result = string.Empty;
        #region StateMaster
        public StateModel GetStateList(string DepartmentName)
        {
            StateModel obj = new StateModel();
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { 0, DepartmentName };

                var rs = db.Database.SqlQuery<tbl_StateMaster>("SP_StateList {0},{1}", parameter).ToList();
                if (rs != null)
                {
                    obj.StateList = (from s in rs

                                     select new StateData
                                     {
                                         Did = s.Id,
                                         StateName = s.StateName,
                                         CreateBy = Convert.ToInt32(s.CreateBy),
                                         CreateByName = Convert.ToInt32(s.CreateBy) > 0 ? db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName : "",
                                         IsActive = Convert.ToInt32(s.IsActive),
                                         Status = Convert.ToInt32(s.IsActive) == 1 ? "Active" : "Deactive",
                                         CreateDate = Convert.ToDateTime(s.CreateDate, culture)
                                     }).ToList();
                }
            }
            return obj;
        }

        public int InsertState(StateModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_StateMaster Insert = new tbl_StateMaster();
                Insert.StateName = obj.StateName1;
                Insert.IsActive = 1;
                Insert.CreateBy = Convert.ToInt32(UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = IpAddress;
                db.tbl_StateMaster.Add(Insert);
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public int UpdateState(StateModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Check = db.tbl_StateMaster.Where(x => x.StateName == obj.StateName1 && x.Id != obj.DptId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.tbl_StateMaster.Where(x => x.Id == obj.DptId).FirstOrDefault();

                    tbl_StateMasterHistory h = new tbl_StateMasterHistory();

                    h.StateName = Update.StateName;
                    //h.Id = Update.Id;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;
                    h.IsActive = Update.IsActive;
                    h.UpdateBy = Update.UpdateBy;
                    h.UpdateDate = Update.UpdateDate;
                    h.IpAddress = Update.IpAddress;
                    h.HCreateBy = UserID;
                    h.HCreateDate = DateTime.Now;
                    h.HIpAddress = IpAddress;
                    db.tbl_StateMasterHistory.Add(h);

                    Update.StateName = obj.StateName1;
                    Update.UpdateBy = UserID;
                    Update.UpdateDate = DateTime.Now;
                    Update.IpAddress = IpAddress;
                    db.Entry(Update).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
                else
                    Id = 2;

            }
            return Id;
        }
        public int UpdateStateStatus(int DId, string Ipaddress, int UserId)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                int Update = 1;
                var ch = db.tbl_StateMaster.Where(x => x.Id == DId).FirstOrDefault();
                if (ch.IsActive == 1)
                    Update = 0;
                else
                    Update = 1;
                tbl_StateMasterHistory h = new tbl_StateMasterHistory();

                h.StateName = ch.StateName;
                //h.Id = Update.Id;
                h.CreateBy = ch.CreateBy;
                h.CreateDate = ch.CreateDate;
                h.IsActive = ch.IsActive;
                h.UpdateBy = ch.UpdateBy;
                h.UpdateDate = ch.UpdateDate;
                h.IpAddress = ch.IpAddress;
                h.HCreateBy = UserId;
                h.HCreateDate = DateTime.Now;
                h.HIpAddress = Ipaddress;
                db.tbl_StateMasterHistory.Add(h);

                ch.IsActive = Update;
                ch.UpdateBy = UserId;
                ch.UpdateDate = DateTime.Now;
                ch.IpAddress = Ipaddress;
                db.Entry(ch).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;

            }
            return Id;
        }
        #endregion
        #region Company Detail
        public List<CompanyDetailList> GetCompanyList(int CStatus, string CompanyName)
        {

            List<CompanyDetailList> lt = new List<CompanyDetailList>();
            List<tbl_CompanyDetail> D1 = new List<tbl_CompanyDetail>();
            try
            {
                using (var db = new HRDataEntities())
                {
                    if (CStatus > 0 && !string.IsNullOrEmpty(CompanyName))
                    {
                        D1 = db.tbl_CompanyDetail.Where(x => x.IsActive == CStatus && x.CompanyName == CompanyName).OrderByDescending(x => x.CreateDate).ToList();
                    }
                    else if (CStatus == 0 && !string.IsNullOrEmpty(CompanyName))
                    {
                        D1 = db.tbl_CompanyDetail.Where(x => x.CompanyName == CompanyName).OrderByDescending(x => x.CreateDate).ToList();
                    }
                    else
                        D1 = db.tbl_CompanyDetail.Where(x => x.IsActive == CStatus).OrderByDescending(x => x.CreateDate).ToList();

                    lt = (from s in D1
                          select new CompanyDetailList
                          {
                              Id = s.Id,
                              Title = s.Title,
                              TitleName = SharedDropDown.MyTitleName.getVTitleName(Convert.ToInt32(s.Title)),
                              CompanyName = s.CompanyName,
                              CompanyAddress = s.CompanyAddress,
                              GSTNo = s.GSTNo,
                              PAN = s.PAN,
                              MobileNo = Convert.ToInt64(s.MobileNo) > 0 ? Convert.ToString(s.MobileNo) : "",
                              AlternateEmailId = s.AlternateEmailId,
                              OfficialEmailId = s.OfficialEmailId,
                              ComType = s.ComType,
                              ComTypeName = db.tbl_LoginUesrType.Where(x => x.LTId == s.ComType).FirstOrDefault().UserType,
                              CreateBy = Convert.ToInt32(s.CreateBy) > 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.CreateBy).FirstOrDefault().EmpName : "",
                              CreateDate = Convert.ToInt32(s.CreateBy) > 0 ? Convert.ToDateTime(s.CreateDate, culture).ToString("dd/MM/yyyy") : "",
                              IsActive = s.IsActive,
                              IpAddress = s.IpAddress,
                              SateOfSupplyId = s.SateOfSupplyId,
                              ApprovedBy = Convert.ToInt32(s.ApprovedBy) > 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                              ApprovedDate = Convert.ToInt32(s.ApprovedBy) > 0 ? Convert.ToDateTime(s.ApprovedDate, culture).ToString("dd/MM/yyyy") : "",
                          }).ToList();
                }

            }
            catch
            {

            }
            return lt;
        }
        public string InsertComapnyDetail(CompanyModel obj, int UserId, string Ipaddress)
        {
            try
            {
                using (var db = new HRDataEntities())
                {
                    tbl_CompanyDetail s = new tbl_CompanyDetail();
                    s.Title = obj.Title;
                    s.CompanyName = obj.CompanyName;
                    s.MobileNo = Convert.ToInt64(obj.MobileNo);
                    s.AlternateEmailId = obj.AlternateEmailId;
                    s.OfficialEmailId = obj.OfficialEmailId;
                    s.CompanyAddress = obj.CompanyAddress;
                    s.GSTNo = obj.GSTNo;
                    s.PAN = obj.PAN;
                    s.ComType = obj.ComType;
                    if (obj.isAdmin == 1)
                    {
                        s.ApprovedDate = System.DateTime.Now;
                        s.ApprovedBy = UserId;
                    }
                    s.IsActive = 1;
                    s.CreateBy = UserId;
                    s.CreateDate = System.DateTime.Now;
                    s.IpAddress = Ipaddress;
                    s.SateOfSupplyId = obj.SateOfSupplyId;
                    db.tbl_CompanyDetail.Add(s);
                    db.SaveChanges();
                    result = CommonMessage.AddCompany;
                }
            }
            catch
            {
                result = "Issue when added company detail contact to techincal support.";
            }
            return result;

        }
        public string UpdateComapnyDetail(CompanyModel obj, int UserId, string Ipaddress)
        {
            try
            {
                using (var db = new HRDataEntities())
                {
                    var s = db.tbl_CompanyDetail.Where(x => x.Id == obj.UId).FirstOrDefault();
                    tbl_CompanyDetailHistory H = new tbl_CompanyDetailHistory();
                    H.Id = s.Id;
                    H.Title = s.Title;
                    H.CompanyName = s.CompanyName;
                    H.MobileNo = s.MobileNo;
                    H.AlternateEmailId = s.AlternateEmailId;
                    H.OfficialEmailId = s.OfficialEmailId;
                    H.CompanyAddress = s.CompanyAddress;
                    H.GSTNo = s.GSTNo;
                    H.PAN = s.PAN;
                    H.ComType = s.ComType;
                    H.ApprovedDate = s.ApprovedDate;
                    H.ApprovedBy = s.ApprovedBy;
                    H.IsActive = s.IsActive;
                    H.CreateBy = s.CreateBy;
                    H.CreateDate = s.CreateDate;
                    H.IpAddress = s.IpAddress;
                    H.UpdateBy = s.UpdateBy;
                    H.UpdateDate = s.UpdateDate;
                    H.HCreateBy = UserId;
                    H.HCreateDate = System.DateTime.Now;
                    H.HIpAddress = Ipaddress;
                    //db.tbl_CompanyDetailHistory.Add(H);
                    //db.SaveChanges();
                    s.Title = obj.Title;
                    s.CompanyName = obj.CompanyName;
                    s.MobileNo = !string.IsNullOrEmpty(obj.MobileNo) ? Convert.ToInt64(obj.MobileNo) : Convert.ToInt64(0);
                    s.AlternateEmailId = obj.AlternateEmailId;
                    s.OfficialEmailId = obj.OfficialEmailId;
                    s.CompanyAddress = obj.CompanyAddress;
                    s.GSTNo = obj.GSTNo;
                    s.PAN = obj.PAN;
                    s.ComType = obj.ComType;
                    s.SateOfSupplyId = obj.SateOfSupplyId;
                    if (obj.isAdmin == 1)
                    {
                        s.ApprovedDate = System.DateTime.Now;
                        s.ApprovedBy = UserId;
                    }
                    s.UpdateBy = UserId;
                    s.UpdateDate = System.DateTime.Now;
                    s.IpAddress = Ipaddress;
                    db.Entry(s).State = EntityState.Modified;
                    db.SaveChanges();

                    result = CommonMessage.UpdateCompany;
                }
            }
            catch (Exception ex)
            {
                result = ex.Message;// "Issue when added company detail contact to techincal support.";
            }
            return result;

        }
        public string StatusChangeCompany(int Id, int UserID, string IpAddress)
        {
            int Update = 1;
            using (var db = new HRDataEntities())
            {
                var lt = db.tbl_LoginMaster.Where(x => x.IsActive == 1 && x.CompanyTypeId == Id).ToList();
                if (lt != null && lt.Count > 0)
                {
                    result = "Company Detail mapping with active user, so can not be deactivate company detail.";
                }
                else
                {
                    var ch = db.tbl_CompanyDetail.Where(x => x.Id == Id).FirstOrDefault();

                    tbl_CompanyDetailHistory H = new tbl_CompanyDetailHistory();
                    H.CreateBy = ch.CreateBy;
                    H.CreateDate = ch.CreateDate;
                    H.CompanyAddress = ch.CompanyAddress;
                    H.AlternateEmailId = ch.AlternateEmailId;
                    H.ApprovedBy = ch.ApprovedBy;
                    H.ApprovedDate = ch.ApprovedDate;
                    H.CompanyName = ch.CompanyName;
                    H.ComType = ch.ComType;
                    H.GSTNo = ch.GSTNo;
                    H.Id = ch.Id;
                    H.IpAddress = ch.IpAddress;
                    H.IsActive = ch.IsActive;
                    H.MobileNo = ch.MobileNo;
                    H.OfficialEmailId = ch.OfficialEmailId;
                    H.PAN = ch.PAN;
                    H.Title = ch.Title;
                    H.UpdateBy = ch.UpdateBy;
                    H.UpdateDate = ch.UpdateDate;
                    H.HCreateBy = UserID;
                    H.HCreateDate = System.DateTime.Now;
                    H.HIpAddress = IpAddress;

                    //db.tbl_CompanyDetailHistory.Add(H);
                    //db.SaveChanges();
                    if (ch.IsActive == 1)
                        Update = 0;
                    else
                        Update = 1;
                    ch.IsActive = Update;
                    ch.UpdateBy = UserID;
                    ch.UpdateDate = System.DateTime.Now;
                    ch.IpAddress = IpAddress;
                    db.Entry(ch).State = EntityState.Modified;
                    db.SaveChanges();
                    result = "Ok";
                }

            }
            return result;
        }
        public List<CompanyAddressDetail> GetCompanyAddressList(int Id)
        {
            List<CompanyAddressDetail> lt = new List<CompanyAddressDetail>();
            using (var db = new HRDataEntities())
            {
                var rs = db.tbl_CompanyAddressDetail.Where(x => x.CompanyId == Id).OrderBy(z => z.CreateDate).ToList();
                if (rs != null && rs.Count > 0)
                {
                    lt = (from s in rs
                          select new CompanyAddressDetail
                          {
                              AUId = s.Id,
                              CUId = s.CompanyId,
                              CompanyAddress = !string.IsNullOrEmpty(s.CompanyAddress) ? s.CompanyAddress : "",
                              GSTNo = !string.IsNullOrEmpty(s.GSTNo) ? s.GSTNo : "",
                              PAN = !string.IsNullOrEmpty(s.PAN) ? s.PAN : "",
                              MobileNo = Convert.ToInt64(s.MobileNo) > 0 ? Convert.ToString(s.MobileNo) : "",
                              OfficialEmailId = !string.IsNullOrEmpty(s.OfficialEmailId) ? s.OfficialEmailId : "",
                              StateId = s.StateId,
                              StateName = Convert.ToInt32(s.StateId) > 0 ? db.tbl_SateOfSupply.Where(x => x.SateOfSupplyId == s.StateId).FirstOrDefault().SateOfSupply : "",
                          }).ToList();
                }
            }
            return lt;

        }
        public List<CompanyBankDetail> GetCompanyBankList(int Id)
        {
            List<CompanyBankDetail> lt = new List<CompanyBankDetail>();
            using (var db = new HRDataEntities())
            {
                var rs = db.tbl_CompanyBankDetail.Where(x => x.CompanyId == Id).OrderBy(z => z.CreateDate).ToList();
                if (rs != null && rs.Count > 0)
                {
                    lt = (from s in rs
                          select new CompanyBankDetail
                          {
                              AUId = s.Id,
                              CUId = s.CompanyId,
                              BankName = !string.IsNullOrEmpty(s.BankName) ? s.BankName : "",
                              BankAddress = !string.IsNullOrEmpty(s.BankAddress) ? s.BankAddress : "",
                              AccountNo = !string.IsNullOrEmpty(s.AccountNo) ? s.AccountNo : "",
                              IFSCCode = !string.IsNullOrEmpty(s.IFSCCode) ? s.IFSCCode : "",
                              IsDefault = s.IsDefault
                          }).ToList();
                }
            }
            return lt;

        }
        public List<CompanyBankDetail> GetCompanyBankList1(int Id)
        {
            List<CompanyBankDetail> lt = new List<CompanyBankDetail>();
            using (var db = new HRDataEntities())
            {
                var rs = db.tbl_CompanyBankDetail.Where(x => x.Id == Id).OrderBy(z => z.CreateDate).ToList();
                if (rs != null && rs.Count > 0)
                {
                    lt = (from s in rs
                          select new CompanyBankDetail
                          {
                              AUId = s.Id,
                              CUId = s.CompanyId,
                              BankName = !string.IsNullOrEmpty(s.BankName) ? s.BankName : "",
                              BankAddress = !string.IsNullOrEmpty(s.BankAddress) ? s.BankAddress : "",
                              AccountNo = !string.IsNullOrEmpty(s.AccountNo) ? s.AccountNo : "",
                              IFSCCode = !string.IsNullOrEmpty(s.IFSCCode) ? s.IFSCCode : "",
                              IsDefault = s.IsDefault
                          }).ToList();
                }
            }
            return lt;

        }
        public List<CompanyAddressDetail> GetCompanyAddressList1(int Id)
        {
            List<CompanyAddressDetail> lt = new List<CompanyAddressDetail>();
            using (var db = new HRDataEntities())
            {
                var rs = db.tbl_CompanyAddressDetail.Where(x => x.Id == Id).OrderBy(z => z.CreateDate).ToList();
                if (rs != null && rs.Count > 0)
                {
                    lt = (from s in rs
                          select new CompanyAddressDetail
                          {
                              AUId = s.Id,
                              CUId = s.CompanyId,
                              CompanyAddress = !string.IsNullOrEmpty(s.CompanyAddress) ? s.CompanyAddress : "",
                              GSTNo = !string.IsNullOrEmpty(s.GSTNo) ? s.GSTNo : "",
                              PAN = !string.IsNullOrEmpty(s.PAN) ? s.PAN : "",
                              MobileNo = Convert.ToInt64(s.MobileNo) > 0 ? Convert.ToString(s.MobileNo) : "",
                              OfficialEmailId = !string.IsNullOrEmpty(s.OfficialEmailId) ? s.OfficialEmailId : "",
                              StateId = s.StateId,
                              StateName = Convert.ToInt32(s.StateId) > 0 ? db.tbl_SateOfSupply.Where(x => x.SateOfSupplyId == s.StateId).FirstOrDefault().StateName : "",
                          }).ToList();
                }
            }
            return lt;

        }
        public string InsertComapnyAddDetail(CompanyModel obj, int UserId, string Ipaddress)
        {
            try
            {
                using (var db = new HRDataEntities())
                {
                    tbl_CompanyAddressDetail s = new tbl_CompanyAddressDetail();
                    s.CompanyId = obj.ACId;
                    s.MobileNo = Convert.ToInt64(obj.MobileNo1);
                    s.OfficialEmailId = obj.OfficialEmailId1;
                    s.CompanyAddress = obj.CompanyAddress1;
                    s.GSTNo = obj.GSTNo1;
                    s.PAN = obj.PAN1;
                    s.StateId = Convert.ToInt32(obj.SateOfSupplyId);
                    if (obj.isAdmin == 1)
                    {
                        s.ApprovedDate = System.DateTime.Now;
                        s.ApprovedBy = UserId;
                    }
                    s.IsActive = 1;
                    s.CreateBy = UserId;
                    s.CreateDate = System.DateTime.Now;
                    s.IpAddress = Ipaddress;
                    db.tbl_CompanyAddressDetail.Add(s);
                    db.SaveChanges();
                    result = CommonMessage.AddressCompany;
                }
            }
            catch
            {
                result = "Issue when added company address detail contact to techincal support.";
            }
            return result;

        }
        public string UpdateComapnyAddDetail(CompanyModel obj, int UserId, string Ipaddress)
        {
            try
            {
                using (var db = new HRDataEntities())
                {
                    var s = db.tbl_CompanyAddressDetail.Where(x => x.Id == obj.AUId && x.CompanyId == obj.ACId).FirstOrDefault();
                    tbl_CompanyAddressHistory H = new tbl_CompanyAddressHistory();
                    H.Id = s.Id;
                    H.MobileNo = Convert.ToInt64(s.MobileNo);
                    H.OfficialEmailId = s.OfficialEmailId;
                    H.CompanyAddress = s.CompanyAddress;
                    H.GSTNo = s.GSTNo;
                    H.PAN = s.PAN;
                    H.StateId = Convert.ToInt32(obj.SateOfSupplyId);
                    H.CompanyId = s.CompanyId;
                    H.ApprovedDate = s.ApprovedDate;
                    H.ApprovedBy = s.ApprovedBy;
                    H.IsActive = s.IsActive;
                    H.CreateBy = s.CreateBy;
                    H.CreateDate = s.CreateDate;
                    H.IpAddress = s.IpAddress;
                    H.UpdateBy = s.UpdateBy;
                    H.UpdateDate = s.UpdateDate;
                    H.HCreateBy = UserId;
                    H.HCreateDate = System.DateTime.Now;
                    H.HIpAddress = Ipaddress;
                    //db.tbl_CompanyAddressHistory.Add(H);

                    s.StateId = Convert.ToInt32(obj.SateOfSupplyId);
                    s.MobileNo = Convert.ToInt64(obj.MobileNo1);
                    s.OfficialEmailId = obj.OfficialEmailId1;
                    s.CompanyAddress = obj.CompanyAddress1;
                    s.GSTNo = obj.GSTNo1;
                    s.PAN = obj.PAN1;

                    if (obj.isAdmin == 1)
                    {
                        s.ApprovedDate = System.DateTime.Now;
                        s.ApprovedBy = UserId;
                    }
                    s.UpdateBy = UserId;
                    s.UpdateDate = System.DateTime.Now;
                    s.IpAddress = Ipaddress;
                    db.Entry(s).State = EntityState.Modified;
                    db.SaveChanges();

                    result = CommonMessage.UpdateAddCompany;
                }
            }
            catch
            {
                result = "Issue when added company address detail contact to techincal support.";
            }
            return result;

        }

        public string InsertComapnyBankDetail(CompanyModel obj, int UserId, string Ipaddress)
        {
            try
            {
                using (var db = new HRDataEntities())
                {
                    if (obj.IsDefault == 1)
                    {
                        var s1 = db.tbl_CompanyBankDetail.Where(x => x.CompanyId == obj.ACId).ToList();
                        foreach (var items in s1)
                        {
                            items.IsDefault = 0;
                        }
                        db.SaveChanges();
                    }

                    tbl_CompanyBankDetail s = new tbl_CompanyBankDetail();
                    s.CompanyId = obj.ACId;
                    s.BankName = obj.BankName;
                    s.BankAddress = obj.BankAddress;
                    s.AccountNo = obj.AccountNo;
                    s.IFSCCode = obj.IFSCCode;
                    s.IsDefault = obj.IsDefault;
                    s.IsActive = 1;
                    s.CreateBy = UserId;
                    s.CreateDate = System.DateTime.Now;
                    s.IpAddress = Ipaddress;
                    db.tbl_CompanyBankDetail.Add(s);
                    db.SaveChanges();
                    result = CommonMessage.AddressCompany;
                }
            }
            catch
            {
                result = "Issue when added company address detail contact to techincal support.";
            }
            return result;

        }
        public string UpdateComapnyBankDetail(CompanyModel obj, int UserId, string Ipaddress)
        {
            try
            {
                using (var db = new HRDataEntities())
                {
                    if (obj.IsDefault == 1)
                    {
                        var s1 = db.tbl_CompanyBankDetail.Where(x => x.CompanyId == obj.ACId).ToList();
                        foreach(var items in s1)
                        {
                            items.IsDefault = 0;                            
                        }
                        db.SaveChanges();
                    }

                    var s = db.tbl_CompanyBankDetail.Where(x => x.Id == obj.AUId && x.CompanyId == obj.ACId).FirstOrDefault();                   
                    tbl_CompanyBankDetailHistory H = new tbl_CompanyBankDetailHistory();
                    H.Id = s.Id;
                    H.CompanyId = s.CompanyId;
                    H.BankName = s.BankName;
                    H.BankAddress = s.BankAddress;
                    H.AccountNo = s.AccountNo;
                    H.IFSCCode = s.IFSCCode;
                    H.RefDocument = s.RefDocument;
                    H.IsDefault = s.IsDefault;
                    H.IsActive = s.IsActive;
                    H.CreateBy = s.CreateBy;
                    H.CreateDate = s.CreateDate;
                    H.UpdateBy = s.UpdateBy;
                    H.UpdateOn = s.UpdateOn;
                    H.IpAddress = s.IpAddress;
                    db.tbl_CompanyBankDetailHistory.Add(H);

                    s.BankName = obj.BankName;
                    s.BankAddress = obj.BankAddress;
                    s.AccountNo = obj.AccountNo;
                    s.IFSCCode = obj.IFSCCode;
                    s.IsDefault = obj.IsDefault;

                    s.UpdateBy = UserId;
                    s.UpdateOn = System.DateTime.Now;
                    s.IpAddress = Ipaddress;
                    db.SaveChanges();

                    result = CommonMessage.UpdateAddCompany;
                }
            }
            catch
            {
                result = "Issue when added company address detail contact to techincal support.";
            }
            return result;

        }
        public List<SelectListItem> GetStateIdBind(string sname)
        {
            List<SelectListItem> stalist = new List<SelectListItem>();
            stalist = (from s in db.tbl_SateOfSupply.Where(x => x.StateName == sname).ToList()
                       select new SelectListItem
                       {
                           Value = s.SateOfSupplyId.ToString(),
                           Text = s.SateOfSupply,
                       }).ToList();
            return stalist;
        }
        #endregion
        public List<SelectListItem> GetActiveEmployee(int? EmpId)
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName)
                       select new SelectListItem
                       {
                           Value = s.EmpId.ToString(),
                           Text = s.EmpName,
                           Selected = s.EmpId == EmpId ? true : false,
                       }).ToList();
            return EmpList;
        }
        #region Update Emp Resignation
        public List<ResignEmployee> GetEmpResignationList(int EmpId, string EmpCode)
        {
            List<ResignEmployee> lt = new List<ResignEmployee>();
            try
            {
                using (var db = new HRDataEntities())
                {
                    var parameter = new object[] { EmpId, EmpCode };
                    var D1 = db.Database.SqlQuery<GetResignationEmpListResult>("Sp_GetResignationEmpList {0},{1}", parameter).ToList();

                    lt = (from s in D1
                          select new ResignEmployee
                          {
                              EmpId = s.EmpId,
                              EmpCode = s.EmpCode,
                              EmpName = s.EmpName,
                              JoiningDate = s.JoiningDate,
                              JoiningDateAsPerLetter = s.JoiningDateAsPerLetter,
                              ResignationDate = s.ResignationDate,
                              RelievingDate = s.RelievingDate,
                              RelievingDateAsPerLetter = s.RelievingDateAsPerLetter,
                              Status = s.Status,
                              Duration = db.Database.SqlQuery<getDatDiffResult>("getDatDiff {0},{1}", Convert.ToDateTime(s.JoiningDate, culture), Convert.ToDateTime(s.RelievingDateAsPerLetter, culture)).FirstOrDefault().Diff,
                              NoticePeriodDuration = db.Database.SqlQuery<getDatDiffResult>("getDatDiff {0},{1}", Convert.ToDateTime(s.ResignationDate, culture), Convert.ToDateTime(s.RelievingDate, culture)).FirstOrDefault().Diff,

                          }).ToList();
                }

            }
            catch
            {

            }
            return lt;
        }
        public string EmpResignationUpdate(UpdateEmpResignationModel obj, int UserID, string IpAddress)
        {
            string msg = "";
            try
            {
                tbl_EmpResignationDetail In = new tbl_EmpResignationDetail();
                In.EmpId = obj.EmpIdAdd;
                In.DateOfResignation = Convert.ToDateTime(obj.DateOfResignation, culture);
                In.RelievingDate = Convert.ToDateTime(obj.RelievingDateAsPerLetter, culture);
                In.RelievingDateAsPerLetter = Convert.ToDateTime(obj.RelievingDateAsPerLetter, culture);
                In.CreateBy = UserID;
                In.CreateDate = DateTime.Now;
                In.IpAddress = IpAddress;
                In.Status = obj.Status;
                db.tbl_EmpResignationDetail.Add(In);
                db.SaveChanges();
                var parametere = new object[] { obj.EmpIdAdd, Convert.ToDateTime(obj.RelievingDateAsPerLetter, culture) };
                var ee = db.Database.SqlQuery<int>("SP_DeleteExEmployeeLocation {0},{1}", parametere).FirstOrDefault();
                if (Convert.ToDateTime(obj.RelievingDateAsPerLetter, culture).Date <= DateTime.Now.Date)
                {
                    var D1 = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpIdAdd).FirstOrDefault();
                    D1.InJob = 0;
                    if (obj.Status == "Terminated")
                    {
                        D1.IsActive = 0;
                    }
                    db.Entry(D1).State = EntityState.Modified;
                    db.SaveChanges();
                    var parameter = new object[] { obj.EmpIdAdd, UserID, IpAddress, "D" };
                    var vv = db.Database.SqlQuery<int>("sp_RemoveRole {0},{1},{2},{3}", parameter).FirstOrDefault();

                }
                msg = "Employee Resignation Updated";
            }
            catch (Exception ex)
            {
                msg = ex.Message;
            }

            return msg;
        }
        #endregion
        #region Document Type
        public DocumentTypeModel GetDocumentTypeList(string DocumentName)
        {
            DocumentTypeModel obj = new DocumentTypeModel();
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { 0, DocumentName };

                var rs = db.Database.SqlQuery<tbl_DocumentType>("SP_DocumentType {0},{1}", parameter).ToList();

                if (rs != null)
                {
                    obj.DocumentTypeLists = (from s in rs
                                             select new DocumentTypeList
                                             {
                                                 Did = s.Id,
                                                 DocumentType = s.DocumentType,
                                                 CreateBy = s.CreateBy,
                                                 CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                                                 CreateDate = Convert.ToDateTime(s.CreateDate, culture)
                                             }).ToList();
                }
                //if (!string.IsNullOrEmpty(DocumentName))
                //{
                //    var rs = db.tbl_DocumentType.Where(x => x.DocumentType.Contains("/" + DocumentName + "/")).ToList();

                //}
                //else
                //{
                //    var rs = db.tbl_DocumentType.OrderBy(z=>z.Id).ToList();
                //    if (rs != null)
                //    {
                //        obj.DocumentTypeLists = (from s in rs
                //                                 select new DocumentTypeList
                //                                 {
                //                                     Did = s.Id,
                //                                     DocumentType = s.DocumentType,
                //                                     CreateBy = s.CreateBy,
                //                                     CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                //                                     CreateDate = Convert.ToDateTime(s.CreateDate, culture)
                //                                 }).ToList();
                //    }
                //}


            }
            return obj;
        }

        public int InsertDocumentType(DocumentTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_DocumentType Insert = new tbl_DocumentType();
                Insert.DocumentType = obj.DocumentType;
                Insert.CreateBy = Convert.ToInt32(UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = IpAddress;
                db.tbl_DocumentType.Add(Insert);
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public int UpdateDocumentType(DocumentTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Check = db.tbl_DocumentType.Where(x => x.DocumentType == obj.DocumentType && x.Id != obj.DptId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.tbl_DocumentType.Where(x => x.Id == obj.DptId).FirstOrDefault();

                    tbl_DocumentTypeHistory h = new tbl_DocumentTypeHistory();

                    h.DocumentType = Update.DocumentType;
                    h.Id = Update.Id;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;
                    h.UpdateBy = Update.UpdateBy;
                    h.UpdateOn = Update.UpdateOn;
                    h.IpAddress = Update.IpAddress;
                    db.tbl_DocumentTypeHistory.Add(h);

                    Update.DocumentType = obj.DocumentType;
                    Update.UpdateBy = UserID;
                    Update.UpdateOn = DateTime.Now;
                    Update.IpAddress = IpAddress;
                    db.Entry(Update).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
                else
                    Id = 2;

            }
            return Id;
        }

        #endregion
        #region Sub Document Type
        public SubDocumentTypeModel GetSubDocumentTypeList(string search)
        {
            SubDocumentTypeModel obj = new SubDocumentTypeModel();
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { 0, search };

                var rs = db.Database.SqlQuery<tbl_SubDocumentType>("SP_SuDocumentType {0},{1}", parameter).ToList();
                if (rs != null)
                {
                    obj.SubDocumentTypeLists = (from s in rs
                                                select new SubDocumentTypeList
                                                {
                                                    DocumentId = s.DocumentId,
                                                    DocumentType = db.tbl_DocumentType.Where(z => z.Id == s.DocumentId).FirstOrDefault().DocumentType,
                                                    CreateBy = Convert.ToInt32(s.CreateBy),
                                                    CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                                                    CreateDate = Convert.ToDateTime(s.CreateDate, culture),
                                                    Did = s.Id,
                                                    SubDocumentType = s.SubDocumentType,
                                                }).ToList();
                }
                //if (!string.IsNullOrEmpty(search))
                //{
                //    var rs = db.tbl_SubDocumentType.Where(x => x.SubDocumentType.Contains("/" + search + "/")).ToList();

                //}
                //else
                //{
                //    var rs = db.tbl_SubDocumentType.OrderBy(z=>z.Id).ToList();
                //    if (rs != null)
                //    {
                //        obj.SubDocumentTypeLists = (from s in rs
                //                                    select new SubDocumentTypeList
                //                                    {
                //                                        DocumentId = s.DocumentId,
                //                                        DocumentType = db.tbl_DocumentType.Where(z => z.Id == s.DocumentId).FirstOrDefault().DocumentType,
                //                                        CreateBy = Convert.ToInt32(s.CreateBy),
                //                                        CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                //                                        CreateDate = Convert.ToDateTime(s.CreateDate, culture),
                //                                        Did = s.Id,
                //                                        SubDocumentType = s.SubDocumentType,
                //                                    }).ToList();
                //    }
                //}


            }
            return obj;
        }

        public int InsertSubDocumentType(SubDocumentTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_SubDocumentType Insert = new tbl_SubDocumentType();
                Insert.DocumentId = obj.DocumentId;
                Insert.SubDocumentType = obj.SubDocumentType;
                Insert.CreateBy = Convert.ToInt32(UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = IpAddress;
                db.tbl_SubDocumentType.Add(Insert);
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public int UpdateSubDocumentType(SubDocumentTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Check = db.tbl_SubDocumentType.Where(x => x.SubDocumentType == obj.SubDocumentType && x.Id != obj.SubDocumentId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.tbl_SubDocumentType.Where(x => x.Id == obj.SubDocumentId).FirstOrDefault();

                    tbl_SubDocumentTypeHistory h = new tbl_SubDocumentTypeHistory();
                    h.SubDocumentType = Update.SubDocumentType;
                    h.Id = Update.Id;
                    h.DocumentId = Update.DocumentId;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;

                    h.UpdateBy = Update.UpdateBy;
                    h.UpdateOn = Update.UpdateOn;
                    h.IpAddress = Update.IpAddress;
                    db.tbl_SubDocumentTypeHistory.Add(h);
                    Update.DocumentId = obj.DocumentId;
                    Update.SubDocumentType = obj.SubDocumentType;
                    Update.UpdateBy = UserID;
                    Update.UpdateOn = DateTime.Now;
                    Update.IpAddress = IpAddress;
                    db.Entry(Update).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
                else
                    Id = 2;

            }
            return Id;
        }

        #endregion
        #region Sub Sub Document Type
        public SubSubDocumentTypeModel GetSubSubDocumentTypeList(string search)
        {
            SubSubDocumentTypeModel obj = new SubSubDocumentTypeModel();
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { 0, search };

                var rs = db.Database.SqlQuery<SubSubDocumentTypeList>("SP_SubSuDocumentType {0},{1}", parameter).ToList();
                if (rs != null)
                {
                    obj.SubSubDocumentTypeLists = (from s in rs
                                                   select new SubSubDocumentTypeList
                                                   {
                                                       DocumentId = s.DocumentId,
                                                       DocumentType = db.tbl_DocumentType.Where(z => z.Id == s.DocumentId).FirstOrDefault().DocumentType,
                                                       SubDocumentId = s.SubDocumentId,
                                                       SubDocumentType = db.tbl_SubDocumentType.Where(z => z.Id == s.SubDocumentId).FirstOrDefault().SubDocumentType,
                                                       SubSubDocumentId = s.SubSubDocumentId,
                                                       SubSubDocumentType = s.SubSubDocumentType,

                                                       CreateBy = Convert.ToInt32(s.CreateBy),
                                                       CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                                                       CreateDate = Convert.ToDateTime(s.CreateDate, culture),
                                                   }).ToList();
                }
            }
            return obj;
        }

        public int InsertSubSubDocumentType(SubSubDocumentTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_SubSubDocumentType Insert = new tbl_SubSubDocumentType();
                Insert.SubDocumentId = obj.SubDocumentId;
                Insert.SubSubDocumentType = obj.SubSubDocumentType;
                Insert.CreateBy = Convert.ToInt32(UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = IpAddress;
                db.tbl_SubSubDocumentType.Add(Insert);
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public int UpdateSubSubDocumentType(SubSubDocumentTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Check = db.tbl_SubSubDocumentType.Where(x => x.SubSubDocumentType == obj.SubSubDocumentType && x.ID != obj.SubSubDocumentId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.tbl_SubSubDocumentType.Where(x => x.ID == obj.SubSubDocumentId).FirstOrDefault();

                    Update.SubDocumentId = obj.SubDocumentId;
                    Update.SubSubDocumentType = obj.SubSubDocumentType;
                    Update.UpdateBy = UserID;
                    Update.UpdateOn = DateTime.Now;
                    Update.IpAddress = IpAddress;
                    db.Entry(Update).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
                else
                    Id = 2;

            }
            return Id;
        }

        #endregion
        #region Department
        public DepartmentModel GetDepartmentList(string DepartmentName)
        {
            DepartmentModel obj = new DepartmentModel();
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { 0, DepartmentName };

                var rs = db.Database.SqlQuery<tbl_DepartmentMaster>("SP_GetDepartmentmaster {0},{1}", parameter).ToList();
                if (rs != null)
                {
                    obj.DepartmentList = (from s in rs

                                          select new DepartmentData
                                          {
                                              Did = s.DepartmentId,
                                              Department = s.DepartmentName,
                                              CreateBy = s.CreateBy,
                                              CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                                              IsActive = s.Isactive,
                                              Status = s.Isactive == 1 ? "Active" : "Deactive",
                                              CreateDate = Convert.ToDateTime(s.CreateDate, culture)
                                          }).ToList();
                }
                //if (!string.IsNullOrEmpty(DepartmentName))
                //{


                //}
                //else
                //{
                //    var rs = db.tbl_DepartmentMaster.ToList();
                //    if (rs != null)
                //    {
                //        obj.DepartmentList = (from s in rs
                //                              select new DepartmentData
                //                              {
                //                                  Did = s.DepartmentId,
                //                                  Department = s.DepartmentName,
                //                                  CreateBy = s.CreateBy,
                //                                  CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                //                                  IsActive = s.Isactive,
                //                                  Status = s.Isactive == 1 ? "Active" : "Deactive",
                //                                  CreateDate = Convert.ToDateTime(s.CreateDate, culture)
                //                              }).ToList();
                //    }
                //}


            }
            return obj;
        }

        public int InsertDepartMent(DepartmentModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_DepartmentMaster Insert = new tbl_DepartmentMaster();
                Insert.DepartmentName = obj.Department;
                Insert.Isactive = 1;
                Insert.CreateBy = Convert.ToInt32(UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = IpAddress;
                db.tbl_DepartmentMaster.Add(Insert);
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public int UpdateDepartMent(DepartmentModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Check = db.tbl_DepartmentMaster.Where(x => x.DepartmentName == obj.Department && x.DepartmentId != obj.DptId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.tbl_DepartmentMaster.Where(x => x.DepartmentId == obj.DptId).FirstOrDefault();

                    tbl_DepartmentMasterHistory h = new tbl_DepartmentMasterHistory();

                    h.DepartmentName = Update.DepartmentName;
                    h.DepartmentId = Update.DepartmentId;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;
                    h.Isactive = Update.Isactive;
                    h.UpdateBy = Update.UpdateBy;
                    h.UpdateOn = Update.UpdateOn;
                    h.IpAddress = Update.IpAddress;
                    db.tbl_DepartmentMasterHistory.Add(h);

                    Update.DepartmentName = obj.Department;
                    Update.UpdateBy = UserID;
                    Update.UpdateOn = DateTime.Now;
                    Update.IpAddress = IpAddress;
                    db.Entry(Update).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
                else
                    Id = 2;

            }
            return Id;
        }
        public int UpdateDepartMentStatus(int DId, string Ipaddress, int UserId)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                int Update = 1;
                var ch = db.tbl_DepartmentMaster.Where(x => x.DepartmentId == DId).FirstOrDefault();
                if (ch.Isactive == 1)
                    Update = 0;
                else
                    Update = 1;
                tbl_DepartmentMasterHistory h = new tbl_DepartmentMasterHistory();
                h.DepartmentName = ch.DepartmentName;
                h.DepartmentId = ch.DepartmentId;
                h.CreateBy = ch.CreateBy;
                h.CreateDate = ch.CreateDate;
                h.Isactive = ch.Isactive;
                h.UpdateBy = ch.UpdateBy;
                h.UpdateOn = ch.UpdateOn;
                h.IpAddress = ch.IpAddress;
                db.tbl_DepartmentMasterHistory.Add(h);
                ch.Isactive = Update;
                ch.UpdateBy = UserId;
                ch.UpdateOn = DateTime.Now;
                ch.IpAddress = Ipaddress;
                db.Entry(ch).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;

            }
            return Id;
        }
        #endregion
        #region Designation
        public DesignationModel GetDesignationList(string DesignationName)
        {
            DesignationModel obj = new DesignationModel();
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { 0, DesignationName };

                var rs = db.Database.SqlQuery<tbl_DesignationMaster>("SP_GetDesignationMaster {0},{1}", parameter).ToList();
                if (rs != null)
                {
                    obj.DesignationList = (from s in rs
                                           select new DesignationData
                                           {
                                               DesignationId = s.DesignationId,
                                               DesignationName = s.Designation,
                                               Isactive = Convert.ToInt32(s.Isactive),
                                               CreateBy = Convert.ToInt32(s.CreateBy),
                                               CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                                               CreateDate = Convert.ToDateTime(s.CreateDate, culture),
                                               DepartmentId = Convert.ToInt32(s.DepartmentId),
                                               DepartmentName = db.tbl_DepartmentMaster.Where(z => z.DepartmentId == s.DepartmentId).FirstOrDefault().DepartmentName,
                                               Status = s.Isactive == 1 ? "Active" : "Deactive",
                                           }).ToList();
                }
                //if (!string.IsNullOrEmpty(DesignationName))
                //{
                //    var rs = db.tbl_DesignationMaster.Where(x => x.Designation.Contains("/" + DesignationName + "/")).ToList();

                //}
                //else
                //{
                //    var rs = db.tbl_DesignationMaster.ToList();
                //    if (rs != null)
                //    {
                //        obj.DesignationList = (from s in rs
                //                               select new DesignationData
                //                               {
                //                                   DesignationId = s.DesignationId,
                //                                   DesignationName = s.Designation,
                //                                   Isactive =Convert.ToInt32(s.Isactive),
                //                                   CreateBy =Convert.ToInt32(s.CreateBy),
                //                                   CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                //                                   CreateDate = Convert.ToDateTime(s.CreateDate, culture),
                //                                   DepartmentId =Convert.ToInt32(s.DepartmentId),
                //                                   DepartmentName = db.tbl_DepartmentMaster.Where(z => z.DepartmentId == s.DepartmentId).FirstOrDefault().DepartmentName,
                //                                   Status = s.Isactive == 1 ? "Active" : "Deactive",
                //                               }).ToList();
                //    }
                //}


            }
            return obj;
        }

        public int InsertDesignation(DesignationModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_DesignationMaster Insert = new tbl_DesignationMaster();
                Insert.DepartmentId = obj.DepartmentId;
                Insert.Designation = obj.Designation;
                Insert.Isactive = 1;
                Insert.CreateBy = Convert.ToInt32(UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = IpAddress;
                db.tbl_DesignationMaster.Add(Insert);
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public int UpdateDesignation(DesignationModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Check = db.tbl_DesignationMaster.Where(x => x.Designation == obj.Designation && x.DesignationId != obj.DesignationId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.tbl_DesignationMaster.Where(x => x.DesignationId == obj.DesignationId).FirstOrDefault();

                    tbl_DesignationMasterHistory h = new tbl_DesignationMasterHistory();
                    h.Designation = Update.Designation;
                    h.DesignationId = Update.DesignationId;
                    h.DepartmentId = Update.DepartmentId;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;
                    h.Isactive = Update.Isactive;
                    h.UpdateBy = Update.UpdateBy;
                    h.UpdateOn = Update.UpdateOn;
                    h.IpAddress = Update.IpAddress;
                    db.tbl_DesignationMasterHistory.Add(h);
                    Update.DepartmentId = obj.DepartmentId;
                    Update.Designation = obj.Designation;
                    Update.UpdateBy = UserID;
                    Update.UpdateOn = DateTime.Now;
                    Update.IpAddress = IpAddress;
                    db.Entry(Update).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
                else
                    Id = 2;

            }
            return Id;
        }
        public int UpdateDesignationStatus(int DId, string Ipaddress, int UserId)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                int Update = 1;
                var ch = db.tbl_DesignationMaster.Where(x => x.DesignationId == DId).FirstOrDefault();
                tbl_DesignationMasterHistory h = new tbl_DesignationMasterHistory();
                h.Designation = ch.Designation;
                h.DesignationId = ch.DesignationId;
                h.DepartmentId = ch.DepartmentId;
                h.CreateBy = ch.CreateBy;
                h.CreateDate = ch.CreateDate;
                h.Isactive = ch.Isactive;
                h.UpdateBy = ch.UpdateBy;
                h.UpdateOn = ch.UpdateOn;
                h.IpAddress = ch.IpAddress;
                db.tbl_DesignationMasterHistory.Add(h);
                if (ch.Isactive == 1)
                    Update = 0;
                else
                    Update = 1;
                ch.Isactive = Update;
                ch.UpdateBy = UserId;
                ch.UpdateOn = DateTime.Now;
                ch.IpAddress = Ipaddress;
                db.Entry(ch).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;

            }
            return Id;
        }
        #endregion
        #region EducationTypeMaster
        public EducationTypeModel GetEducationTypeList(string EducationType)
        {
            EducationTypeModel obj = new EducationTypeModel();
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { 0, EducationType };

                var rs = db.Database.SqlQuery<tbl_EducationTypeMaster>("SP_EducationTypeMaster {0},{1}", parameter).ToList();
                if (rs != null)
                {
                    obj.EducationTypeList = (from s in rs
                                             select new EducationType
                                             {
                                                 ETId = s.ETId,
                                                 EducationTypeName = s.EducationType,
                                                 CreateBy = Convert.ToInt32(s.CreateBy),
                                                 CreateDate = (DateTime)s.CreateDate,
                                                 CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                                                 Status = Convert.ToInt32(s.Status)
                                             }).ToList();
                }
                //if (!string.IsNullOrEmpty(EducationType))
                //{
                //    var rs = db.tbl_EducationTypeMaster.Where(x => x.EducationType.Contains("/" + EducationType + "/")).ToList();
                //}
                //else
                //{
                //    var rs = db.tbl_EducationTypeMaster.ToList();
                //    if (rs != null)
                //    {
                //        obj.EducationTypeList = (from s in rs
                //                                 select new EducationType
                //                                 {
                //                                     ETId = s.ETId,
                //                                     EducationTypeName = s.EducationType,
                //                                     CreateBy = Convert.ToInt32(s.CreateBy),
                //                                     CreateDate = (DateTime)s.CreateDate,
                //                                     CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                //                                     Status = Convert.ToInt32(s.Status)
                //                                 }).ToList();
                //    }
                //}


            }
            return obj;
        }

        public int InsertEducationType(EducationTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_EducationTypeMaster Insert = new tbl_EducationTypeMaster();
                Insert.EducationType = obj.EducationType;
                Insert.Status = 1;
                Insert.CreateBy = Convert.ToInt32(UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = IpAddress;
                db.tbl_EducationTypeMaster.Add(Insert);
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }

        public int UpdateEducationType(string EducationType, int UserID, string IpAddress, int EducationTypeId)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Check = db.tbl_EducationTypeMaster.Where(x => x.EducationType == EducationType && x.ETId == EducationTypeId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.tbl_EducationTypeMaster.Where(x => x.ETId == EducationTypeId).FirstOrDefault();

                    tbl_EducationTypeMasterHistory h = new tbl_EducationTypeMasterHistory();

                    h.EducationType = Update.EducationType;
                    h.ETId = Update.ETId;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;
                    h.Status = Update.Status;
                    h.UpdateBy = Update.UpdateBy;
                    h.UpdateOn = Update.UpdateOn;
                    h.IpAddress = Update.IpAddress;
                    db.tbl_EducationTypeMasterHistory.Add(h);

                    Update.EducationType = EducationType;
                    Update.UpdateBy = UserID;
                    Update.UpdateOn = DateTime.Now;
                    Update.IpAddress = IpAddress;
                    db.Entry(Update).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
                else
                    Id = 2;

            }
            return Id;
        }
        public int UpdateEducationTypeStatus(int DId, string Ipaddress, int UserId)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                int Update = 1;
                var ch = db.tbl_EducationTypeMaster.Where(x => x.ETId == DId).FirstOrDefault();
                if (ch.Status == 1)
                    Update = 0;
                else
                    Update = 1;
                tbl_EducationTypeMasterHistory h = new tbl_EducationTypeMasterHistory();
                h.EducationType = ch.EducationType;
                h.ETId = ch.ETId;
                h.CreateBy = ch.CreateBy;
                h.CreateDate = ch.CreateDate;
                h.Status = ch.Status;
                h.UpdateBy = ch.UpdateBy;
                h.UpdateOn = ch.UpdateOn;
                h.IpAddress = ch.IpAddress;
                db.tbl_EducationTypeMasterHistory.Add(h);
                ch.Status = Update;
                ch.UpdateBy = UserId;
                ch.UpdateOn = DateTime.Now;
                ch.IpAddress = Ipaddress;
                db.Entry(ch).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;

            }
            return Id;
        }
        #endregion
        #region Qualification Master
        public QualificationModel GetQualificationMasterList(string DesignationName)
        {
            QualificationModel obj = new QualificationModel();
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { 0, DesignationName };

                var rs = db.Database.SqlQuery<tbl_QualificationMaster>("SP_QualificationMaster {0},{1}", parameter).ToList();
                if (rs != null)
                {
                    obj.QualificationList = (from s in rs
                                             select new Qualification
                                             {
                                                 QId = s.QId,
                                                 QualificationName = s.Qualification,
                                                 EducationTypeId = Convert.ToInt32(s.EducationTypeId),
                                                 EducationTypeName = db.tbl_EducationTypeMaster.Where(z => z.ETId == s.EducationTypeId).FirstOrDefault().EducationType,
                                                 Status = Convert.ToInt32(s.Status),
                                                 CreateBy = Convert.ToInt32(s.CreateBy),
                                                 CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                                                 CreateDate = Convert.ToDateTime(s.CreateDate, culture),

                                             }).ToList();
                }
                //if (!string.IsNullOrEmpty(DesignationName))
                //{
                //    var rs = db.tbl_QualificationMaster.Where(x => x.Qualification.Contains("/" + DesignationName + "/")).ToList();

                //}
                //else
                //{
                //    var rs = db.tbl_QualificationMaster.ToList();
                //    if (rs != null)
                //    {
                //        obj.QualificationList = (from s in rs
                //                                 select new Qualification
                //                                 {
                //                                     QId = s.QId,
                //                                     QualificationName = s.Qualification,
                //                                     EducationTypeId = Convert.ToInt32(s.EducationTypeId),
                //                                     EducationTypeName = db.tbl_EducationTypeMaster.Where(z => z.ETId == s.EducationTypeId).FirstOrDefault().EducationType,
                //                                     Status = Convert.ToInt32(s.Status),
                //                                     CreateBy = Convert.ToInt32(s.CreateBy),
                //                                     CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                //                                     CreateDate = Convert.ToDateTime(s.CreateDate, culture),

                //                                 }).ToList();
                //    }
                //}


            }
            return obj;
        }

        public int InsertQualificationMaster(QualificationModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_QualificationMaster Insert = new tbl_QualificationMaster();
                Insert.EducationTypeId = obj.EducationType;
                Insert.Qualification = obj.Qualification;
                Insert.Status = 1;
                Insert.CreateBy = Convert.ToInt32(UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = IpAddress;
                db.tbl_QualificationMaster.Add(Insert);
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public int UpdateQualificationMaster(QualificationModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Check = db.tbl_QualificationMaster.Where(x => x.Qualification == obj.Qualification && x.QId != obj.QId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.tbl_QualificationMaster.Where(x => x.QId != obj.QId).FirstOrDefault();

                    tbl_QualificationMasterHistory h = new tbl_QualificationMasterHistory();
                    h.Qualification = Update.Qualification;
                    h.QId = Update.QId;
                    h.EducationTypeId = Update.EducationTypeId;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;
                    h.Status = Update.Status;
                    h.UpdateBy = Update.UpdateBy;
                    h.UpdateOn = Update.UpdateOn;
                    h.IpAddress = Update.IpAddress;
                    db.tbl_QualificationMasterHistory.Add(h);
                    Update.EducationTypeId = obj.EducationType;
                    Update.Qualification = obj.Qualification;
                    Update.UpdateBy = UserID;
                    Update.UpdateOn = DateTime.Now;
                    Update.IpAddress = IpAddress;
                    db.Entry(Update).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
                else
                    Id = 2;

            }
            return Id;
        }
        public int UpdateQualificationMasterStatus(int DId, string Ipaddress, int UserId)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                int Update = 1;
                var ch = db.tbl_QualificationMaster.Where(x => x.QId == DId).FirstOrDefault();
                tbl_QualificationMasterHistory h = new tbl_QualificationMasterHistory();
                h.Qualification = ch.Qualification;
                h.QId = ch.QId;
                h.EducationTypeId = ch.EducationTypeId;
                h.CreateBy = ch.CreateBy;
                h.CreateDate = ch.CreateDate;
                h.Status = ch.Status;
                h.UpdateBy = ch.UpdateBy;
                h.UpdateOn = ch.UpdateOn;
                h.IpAddress = ch.IpAddress;
                db.tbl_QualificationMasterHistory.Add(h);
                if (ch.Status == 1)
                    Update = 0;
                else
                    Update = 1;
                ch.Status = Update;
                ch.UpdateBy = UserId;
                ch.UpdateOn = DateTime.Now;
                ch.IpAddress = Ipaddress;
                db.Entry(ch).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;

            }
            return Id;
        }
        #endregion

        #region For Mobile version Appp
        public MobileAppVersionTrackModel GetMobileAppVersionList(string PlayStore)
        {
            MobileAppVersionTrackModel obj = new MobileAppVersionTrackModel();

            using (var db = new HRDataEntities())
            {
                var param = new SqlParameter("@PlayStore", (object)PlayStore ?? DBNull.Value);

                var data = db.Database
                             .SqlQuery<MobileAppVersionTrackModel>(
                                 "Sp_GetMobileAppVersion @PlayStore", param)
                             .ToList();

                obj.VersionList = data ?? new List<MobileAppVersionTrackModel>();
            }

            return obj;
        }


        public string SaveMobileAppVersion(MobileAppVersionTrackModel obj, string userId, string ip)
        {
            using (var db = new HRDataEntities())
            {
                var result = db.Database.SqlQuery<string>(
                    "Sp_SaveMobileAppVersion @MA_VersionTrackId_Pk, @PlayStore, @VersionNo, @Remarks, @IsActive, @UpdateBy, @IpAddress",

                    new SqlParameter("@MA_VersionTrackId_Pk", obj.MA_VersionTrackId_Pk),
                    new SqlParameter("@PlayStore", obj.PlayStore),
                    new SqlParameter("@VersionNo", (object)obj.VersionNo ?? DBNull.Value),
                    new SqlParameter("@Remarks", obj.Remarks ?? ""),
                    new SqlParameter("@IsActive", obj.IsActive),
                    new SqlParameter("@UpdateBy", userId),
                    new SqlParameter("@IpAddress", ip)
                ).FirstOrDefault();

                return result;
            }
        }
        public MobileAppVersionTrackModel GetMobileAppVersionById(int id)
        {
            using (var db = new HRDataEntities())
            {
                var param = new SqlParameter("@Id", id);

                var data = db.Database
                             .SqlQuery<MobileAppVersionTrackModel>(
                                 "Sp_GetMobileAppVersionById @Id", param)
                             .FirstOrDefault();

                return data ?? new MobileAppVersionTrackModel();
            }
        }
        #endregion






        //#region TaskTypeMaster
        //public TaskTypeModel GetTaskTypeMasterList(string DisplayTaskType)
        //{
        //    TaskTypeModel obj = new TaskTypeModel();
        //    using (var db = new HRDataEntities())
        //    {
        //        if (DisplayTaskType != null && DisplayTaskType != "")
        //        {


        //            obj.TaskTypeModelList = (from s in db.tbl_TaskTypeMaster.Where(x => x.TaskType.Contains(obj.DisplayTaskType)).OrderBy(x => x.TaskTypeId)
        //                                     join r in db.tbl_UserDetail on s.UpdateBy != null ? s.UpdateBy : s.CreateBy equals r.EmpId
        //                                     select new TaskTypeModel
        //                                     {
        //                                         TaskTypeId = s.TaskTypeId,
        //                                         TaskType = s.TaskType,
        //                                         CreateName = r.EmpName,
        //                                         IsActive = s.IsActive == "A" ? "Active" : "InActive",
        //                                     }).ToList();

        //        }
        //        else
        //        {
        //            obj.TaskTypeModelList = (from s in db.tbl_TaskTypeMaster.OrderBy(x => x.TaskTypeId)
        //                                     join r in db.tbl_UserDetail on s.UpdateBy != null ? s.UpdateBy : s.CreateBy equals r.EmpId
        //                                     select new TaskTypeModel
        //                                     {
        //                                         TaskTypeId = s.TaskTypeId,
        //                                         TaskType = s.TaskType,
        //                                         CreateName = r.EmpName,
        //                                         IsActive = s.IsActive == "A" ? "Active" : "InActive",
        //                                     }).ToList();
        //        }

        //    }
        //    return obj;
        //}

        //public int InsertTaskTypeMaster(TaskTypeModel obj, int UserID, string IpAddress)
        //{
        //    int Id = 0;
        //    using (var db = new HRDataEntities())
        //    {
        //        tbl_TaskTypeMaster Insert = new tbl_TaskTypeMaster();
        //        Insert.TaskType = obj.TaskType;
        //        Insert.IsActive = obj.IsActive;
        //        Insert.CreateBy = Convert.ToInt32(UserID);
        //        Insert.CreateOn = DateTime.Now;
        //        Insert.IpAddressIMEI = IpAddress;
        //        db.tbl_TaskTypeMaster.Add(Insert);
        //        db.SaveChanges();
        //        Id = 1;
        //    }
        //    return Id;
        //}
        //public int UpdateTaskTypeMaster(TaskTypeModel obj, int UserID, string IpAddress)
        //{
        //    int Id = 0;
        //    using (var db = new HRDataEntities())
        //    {
        //        var Check = db.tbl_TaskTypeMaster.Where(x => x.TaskType == obj.TaskType && x.TaskTypeId != obj.TaskTypeId).FirstOrDefault();
        //        if (Check == null)
        //        {
        //            var Update = db.tbl_TaskTypeMaster.Where(x => x.TaskTypeId != obj.TaskTypeId).FirstOrDefault();

        //            tbl_TaskTypeMasterHistory h = new tbl_TaskTypeMasterHistory();

        //            h.TaskType = Update.TaskType;
        //            h.TaskTypeId = Update.TaskTypeId;
        //            h.CreateBy = Update.CreateBy;
        //            h.CreateOn = Update.CreateOn;
        //            h.IsActive = Update.IsActive;
        //            h.UpdateBy = Update.UpdateBy;
        //            h.UpdateOn = Update.UpdateOn;
        //            h.IpAddress = Update.IpAddressIMEI;
        //            db.tbl_TaskTypeMasterHistory.Add(h);

        //            Update.TaskType = obj.TaskType;
        //            Update.UpdateBy = UserID;
        //            Update.UpdateOn = DateTime.Now;
        //            Update.IpAddressIMEI = IpAddress;
        //            db.Entry(Update).State = EntityState.Modified;
        //            db.SaveChanges();
        //            Id = 1;
        //        }
        //        else
        //            Id = 2;

        //    }
        //    return Id;
        //}

        //#endregion
        #region Employee Type List
        public EmployeeTypeModel GetEmployeeTypeList(string EmployeeTypeName)
        {
            EmployeeTypeModel obj = new EmployeeTypeModel();
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { 0, EmployeeTypeName };

                var rs = db.Database.SqlQuery<tbl_LoginUesrType>("SP_LoginUesrType {0},{1}", parameter).ToList();

                if (rs != null)
                {
                    obj.EmployeeTypeList = (from s in rs
                                            select new EmployeeType
                                            {
                                                LTId = s.LTId,
                                                UserTypeName = s.UserType,
                                                CreateBy = Convert.ToInt32(s.CreateBy),
                                                CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                                                IsActive = Convert.ToInt32(s.IsActive),
                                                Status = Convert.ToInt32(s.IsActive) == 1 ? "Active" : "Deactive",
                                                CreateDate = Convert.ToDateTime(s.CreateDate, culture)
                                            }).ToList();
                }

                //if (!string.IsNullOrEmpty(EmployeeTypeName))
                //{
                //    var rs = db.tbl_LoginUesrType.Where(x => x.UserType.Contains("/" + EmployeeTypeName + "/")).OrderBy(z=>z.UserType).ToList();

                //}
                //else
                //{
                //    var rs = db.tbl_LoginUesrType.OrderBy(z => z.UserType).ToList();
                //    if (rs != null)
                //    {
                //        obj.EmployeeTypeList = (from s in rs
                //                                select new EmployeeType
                //                                {
                //                                    LTId = s.LTId,
                //                                    UserTypeName = s.UserType,
                //                                    CreateBy = Convert.ToInt32(s.CreateBy),
                //                                    CreateByName = db.tbl_UserDetail.Where(z => z.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                //                                    IsActive = Convert.ToInt32(s.IsActive),
                //                                    Status = Convert.ToInt32(s.IsActive) == 1 ? "Active" : "Deactive",
                //                                    CreateDate = Convert.ToDateTime(s.CreateDate, culture)
                //                                }).ToList();
                //    }
                //}


            }
            return obj;
        }

        public int InsertEmployeeType(EmployeeTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                tbl_LoginUesrType Insert = new tbl_LoginUesrType();
                Insert.UserType = obj.UserType;
                Insert.IsActive = 1;
                Insert.CreateBy = Convert.ToInt32(UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = IpAddress;
                db.tbl_LoginUesrType.Add(Insert);
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public int UpdateEmployeeType(EmployeeTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Check = db.tbl_LoginUesrType.Where(x => x.UserType == obj.UserType).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.tbl_LoginUesrType.Where(x => x.LTId == obj.LTId).FirstOrDefault();

                    tbl_LoginUesrTypeHistory h = new tbl_LoginUesrTypeHistory();

                    h.UserType = Update.UserType;
                    h.LTId = Update.LTId;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;
                    h.IsActive = Update.IsActive;
                    h.UpdateBy = Update.UpdateBy;
                    h.UpdateDate = Update.UpdateDate;
                    h.IpAddress = Update.IpAddress;
                    db.tbl_LoginUesrTypeHistory.Add(h);

                    Update.UserType = obj.UserType;
                    Update.UpdateBy = UserID;
                    Update.UpdateDate = DateTime.Now;
                    Update.IpAddress = IpAddress;
                    db.Entry(Update).State = EntityState.Modified;
                    db.SaveChanges();
                    Id = 1;
                }
                else
                    Id = 2;

            }
            return Id;
        }
        public int UpdateEmployeeTypeStatus(int DId, string Ipaddress, int UserId)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                int Update = 1;
                var ch = db.tbl_LoginUesrType.Where(x => x.LTId == DId).FirstOrDefault();
                if (ch.IsActive == 1)
                    Update = 0;
                else
                    Update = 1;
                tbl_LoginUesrTypeHistory h = new tbl_LoginUesrTypeHistory();
                h.UserType = ch.UserType;
                h.LTId = ch.LTId;
                h.CreateBy = ch.CreateBy;
                h.CreateDate = ch.CreateDate;
                h.IsActive = ch.IsActive;
                h.UpdateBy = ch.UpdateBy;
                h.UpdateDate = ch.UpdateDate;
                h.IpAddress = ch.IpAddress;
                db.tbl_LoginUesrTypeHistory.Add(h);
                ch.IsActive = Update;
                ch.UpdateBy = UserId;
                ch.UpdateDate = DateTime.Now;
                ch.IpAddress = Ipaddress;
                db.Entry(ch).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;

            }
            return Id;
        }
        #endregion
        #region List of Employee update user type
        public EmployeeTypeModel GetEmployeeUserTypeList(int UserTypeId)
        {
            EmployeeTypeModel obj = new EmployeeTypeModel();
            using (var db = new HRDataEntities())
            {
                if (UserTypeId > 0)
                {
                    var rs = db.tbl_LoginMaster.Where(x => x.UserType == UserTypeId).OrderBy(z => z.EmpId).ToList();
                    if (rs != null)
                    {
                        obj.EmployeeUpdateLists = (from s in rs
                                                   select new EmployeeUpdateList
                                                   {
                                                       LTId = Convert.ToInt32(s.UserType),
                                                       UserTypeName = Convert.ToInt32(s.UserType) != 0 ? db.tbl_LoginUesrType.Where(x => x.LTId == UserTypeId).FirstOrDefault().UserType : "",
                                                       EmpCode = s.EmpCode,
                                                       EmpId = s.EmpId,
                                                       EmpName = db.tbl_UserDetail.Where(x => x.EmpId == s.EmpId).FirstOrDefault().EmpName,
                                                       EmpStatus = Convert.ToInt32(s.IsActive) == 1 ? "Active" : "Deactive",
                                                   }).ToList();
                    }
                }
                else
                {
                    var rs = db.tbl_LoginMaster.OrderBy(z => z.EmpId).ToList();
                    if (rs != null)
                    {
                        obj.EmployeeUpdateLists = (from s in rs
                                                   select new EmployeeUpdateList
                                                   {
                                                       LTId = Convert.ToInt32(s.UserType),
                                                       UserTypeName = Convert.ToInt32(s.UserType) != 0 ? db.tbl_LoginUesrType.Where(x => x.LTId == s.UserType).FirstOrDefault().UserType : "",
                                                       EmpCode = s.EmpCode,
                                                       EmpId = s.EmpId,
                                                       EmpName = db.tbl_UserDetail.Where(x => x.EmpId == s.EmpId).FirstOrDefault().EmpName,
                                                       EmpStatus = Convert.ToInt32(s.IsActive) == 1 ? "Active" : "Deactive",
                                                   }).ToList();
                    }
                }


            }
            return obj;
        }

        public int UpdateEmployeeUserType(EmployeeTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Update = db.tbl_LoginMaster.Where(x => x.EmpId == obj.EmpId).FirstOrDefault();
                var Update1 = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId).FirstOrDefault();
                tbl_LoginMasterHistory h = new tbl_LoginMasterHistory();

                h.UserType = Update.UserType;
                h.EmpId = Update.EmpId;
                h.EmpCode = Update.EmpCode;
                h.LoginId = Update.LoginId;
                h.Password = Update.Password;
                h.CreateBy = Update.CreateBy;
                h.CreateDate = Update.CreateDate;
                h.IsActive = Update.IsActive;
                h.UpdateBy = Update.UpdateBy;
                h.UpdateDate = Update.UpdateDate;
                h.IpAddress = Update.IpAddress;
                h.IsActive = Update.IsActive;
                db.tbl_LoginMasterHistory.Add(h);

                Update.UserType = obj.DrpUsertype;
                Update.UpdateBy = UserID;
                Update.UpdateDate = DateTime.Now;
                Update.IpAddress = IpAddress;
                db.Entry(Update).State = EntityState.Modified;

                Update1.UserType = obj.DrpUsertype;

                db.Entry(Update).State = EntityState.Modified;
                db.Entry(Update1).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;

            }
            return Id;
        }

        #endregion
        #region MenuMaster
        public string CreateNewMenu(string URL, string DisplayName, int ParentId, int Visible, int SortOrder, int CreateBy, string IpAddress, int Level)
        {

            var Check = db.tbl_MenuMaster.Where(x => x.Url == URL && x.DisplayName == DisplayName).FirstOrDefault();
            if (Check != null)
                result = "Menu Already Exist";
            else
            {
                int MaxMenuId = 0;
                if (db.tbl_MenuMaster.Count() != 0)
                    MaxMenuId = db.tbl_MenuMaster.Select(x => x.MenuId).Max();
                tbl_MenuMaster objMenu = new tbl_MenuMaster();
                objMenu.MenuId = (MaxMenuId == 0 ? 1 : MaxMenuId + 1);
                objMenu.DisplayName = DisplayName;
                objMenu.Url = URL;
                objMenu.ParentId = ParentId;
                objMenu.Visible = Visible;
                objMenu.SortOrder = SortOrder;
                objMenu.CreateBy = CreateBy;
                objMenu.IpAddress = IpAddress;
                objMenu.Level = Level;
                objMenu.CreateDate = DateTime.Now;
                db.tbl_MenuMaster.Add(objMenu);
                db.SaveChanges();
                result = "Menu Created Successfully";
            }
            return result;
        }
        public string UpdateMenu(int MenuId, string URL, string DisplayName, int ParentId, int Visible, int SortOrder, int CreateBy, string IpAddress, int Level)
        {
            if (Level == 1)
            {
                var ds = db.tbl_MenuMaster.Where(x => x.MenuId == MenuId).FirstOrDefault();
                if (!string.IsNullOrEmpty(ds.Url))
                {
                    var Check = db.tbl_MenuMaster.Where(x => x.Url == URL && Level == 1).FirstOrDefault();
                    if (Check != null && Check.MenuId != MenuId)
                        result = "Menu Already Exist";
                    else
                    {
                        var Update = db.tbl_MenuMaster.Where(x => x.MenuId == MenuId).FirstOrDefault();
                        Update.DisplayName = DisplayName;
                        Update.Url = URL;
                        Update.ParentId = ParentId;
                        Update.Visible = Visible;
                        Update.SortOrder = SortOrder;
                        Update.CreateBy = CreateBy;
                        Update.IpAddress = IpAddress;
                        Update.Level = Level;
                        Update.CreateDate = DateTime.Now;
                        db.Entry(Update).State = EntityState.Modified;
                        db.SaveChanges();
                        result = "Menu Updated Successfully";
                    }
                }
                else
                {
                    var Check = db.tbl_MenuMaster.Where(x => x.DisplayName == DisplayName && Level == 1).FirstOrDefault();
                    if (Check != null && Check.MenuId != MenuId)
                        result = "Menu Already Exist";
                    else
                    {
                        var Update = db.tbl_MenuMaster.Where(x => x.MenuId == MenuId).FirstOrDefault();
                        Update.DisplayName = DisplayName;
                        Update.Url = URL;
                        Update.ParentId = ParentId;
                        Update.Visible = Visible;
                        Update.SortOrder = SortOrder;
                        Update.CreateBy = CreateBy;
                        Update.IpAddress = IpAddress;
                        Update.Level = Level;
                        Update.CreateDate = DateTime.Now;
                        db.Entry(Update).State = EntityState.Modified;
                        db.SaveChanges();
                        result = "Menu Updated Successfully";
                    }
                }

            }
            else
            {
                var Check = db.tbl_MenuMaster.Where(x => x.DisplayName == DisplayName && x.Level == 2).FirstOrDefault();
                if (Check != null && Check.MenuId != MenuId)
                    result = "Menu Already Exist";
                else
                {
                    var Update = db.tbl_MenuMaster.Where(x => x.MenuId == MenuId).FirstOrDefault();
                    Update.DisplayName = DisplayName;
                    Update.Url = URL;
                    Update.ParentId = ParentId;
                    Update.Visible = Visible;
                    Update.SortOrder = SortOrder;
                    Update.CreateBy = CreateBy;
                    Update.IpAddress = IpAddress;
                    Update.Level = Level;
                    Update.CreateDate = DateTime.Now;
                    db.Entry(Update).State = EntityState.Modified;
                    db.SaveChanges();
                    result = "Menu Updated Successfully";
                }
            }

            return result;
        }
        public MenuMasterModel GetMenuList(string MenuDisplayName)
        {
            MenuMasterModel MenuObj = new MenuMasterModel();
            var DATA = db.SP_GetMenuList(MenuDisplayName).ToList();
            MenuObj.MenuMasterDataList = (from s in DATA.Where(x => x.Level == 1)
                                          select new MenuMasterData
                                          {
                                              Id = s.Id,
                                              MenuId = s.MenuId,
                                              DisplayName = s.DisplayName,
                                              Url = s.Url,
                                              ParentId = s.ParentId,
                                              Level = s.Level,
                                              SortOrder = s.SortOrder,
                                              Visible = s.Visible
                                          }).OrderBy(x => x.SortOrder).ToList();
            MenuObj.MenuMasterDataList1 = (from s in DATA.Where(x => x.Level == 2)
                                           select new MenuMasterData
                                           {
                                               Id = s.Id,
                                               MenuId = s.MenuId,
                                               DisplayName = s.DisplayName,
                                               Url = s.Url,
                                               ParentId = s.ParentId,
                                               Level = s.Level,
                                               SortOrder = s.SortOrder,
                                               Visible = s.Visible
                                           }).OrderBy(x => x.SortOrder).ToList();
            return MenuObj;
        }

        public MenuDetail GetMenuDetail(int Id)
        {
            MenuDetail obj = new MenuDetail();
            var D1 = db.tbl_MenuMaster.Where(x => x.Id == Id).FirstOrDefault();
            obj.ParentId = Convert.ToInt32(D1.ParentId);
            obj.DispalyName = D1.DisplayName;
            obj.URL = D1.Url;
            obj.SortOrder = Convert.ToInt32(D1.SortOrder);
            return obj;
        }
        public string ChangeMenuStatus(int Id)
        {
            var D1 = db.tbl_MenuMaster.Where(x => x.Id == Id).FirstOrDefault();
            if (D1.Visible == 1)
                D1.Visible = 0;
            else
                D1.Visible = 1;
            db.Entry(D1).State = EntityState.Modified;
            db.SaveChanges();
            result = "Menu Status Change Successfully";
            return result;
        }
        public List<SelectListItem> ParentMenu()
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_MenuMaster.Where(x => x.Level == 1 && x.Visible == 1).OrderBy(x => x.DisplayName)
                       select new SelectListItem
                       {
                           Value = s.MenuId.ToString(),
                           Text = s.DisplayName,
                       }).ToList();
            return EmpList;
        }

        #endregion
        #region MenuAccessMaster
        public MenuAccessModel GetListForMenuAccess(int? RoleId)
        {
            MenuAccessModel obj = new MenuAccessModel();

            var D1 = db.SP_GetMenuAccessList(RoleId).ToList();
            var List = D1.Select(x => new { MenuId = x.MenuId, MenuName = x.MenuName, Level = x.Level, ParentId = x.ParentId }).Distinct().ToList();

            obj.MenuAccessDataList = new List<MenuAccessData>();
            for (int i = 0; i < List.Count; i++)
            {
                MenuAccessData ins = new MenuAccessData();
                ins.RoleModelList = new List<RoleModel>();
                ins.MenuId = List[i].MenuId;
                ins.MenuName = List[i].MenuName;
                ins.ParentId = List[i].ParentId;
                ins.Level = List[i].Level;
                var ListN = D1.Where(x => x.MenuId == List[i].MenuId).ToList();
                for (int j = 0; j < ListN.Count; j++)
                {
                    RoleModel R = new RoleModel();
                    R.RoleId = ListN[j].RoleId;
                    R.RoleName = ListN[j].RoleName;
                    ins.RoleModelList.Add(R);
                }
                obj.MenuAccessDataList.Add(ins);
            }
            return obj;
        }
        public string UpdateMenuAccess(int RoleId, int MenuId, int? CreateBy, string IP)
        {
            db.SP_InsertMenuAccessData(MenuId, RoleId, CreateBy, IP);
            result = "Access Updated Successfully";
            return result;
        }
        public string RemoveMenuAccess(int RoleId, int MenuId)
        {
            //var D1 = db.tbl_MenuAccessMaster.Where(x => x.MenuId == MenuId && x.RoleId == RoleId).FirstOrDefault();
            //db.tbl_MenuAccessMaster.Remove(D1);
            //db.SaveChanges();
            db.Sp_RemoveMenuAccess(RoleId, MenuId);
            result = "Access Removed Successfully";
            return result;
        }
        #endregion
        #region GetRoles
        public List<SelectListItem> GetRoles()
        {
            List<SelectListItem> objRole = new List<SelectListItem>();
            var D1 = db.tbl_RoleMaster.ToList();
            objRole = (from s in D1
                       select new SelectListItem
                       {
                           Value = s.RoleID.ToString(),
                           Text = s.RoleName,
                       }).ToList();
            return objRole;
        }
        public List<RoleModel> GetRolesList()
        {
            List<RoleModel> objRole = new List<RoleModel>();
            var D1 = db.tbl_RoleMaster.ToList();
            objRole = (from s in D1
                       select new RoleModel
                       {
                           RoleId = s.RoleID,
                           RoleName = s.RoleName,
                       }).ToList();
            return objRole;
        }
        public List<RoleModel> GetRolesForMenuAccess(int MenuId)
        {
            List<RoleModel> objRole = new List<RoleModel>();
            var D1 = db.SP_GetRoleForMenuAccess(MenuId).ToList();
            objRole = (from s in D1
                       select new RoleModel
                       {
                           RoleId = s.RoleId,
                           RoleName = s.RoleName,
                       }).ToList();
            return objRole;
        }
        #endregion
        #region RoleMaster
        public List<RoleMasterList> GetRoleMaster(RoleMasterModel Roleobj)
        {
            //List<tbl_RoleMaster> rs = new List<tbl_RoleMaster>();
            var parameter = new object[] { 0, Roleobj.DisplayNameS };

            var rs = db.Database.SqlQuery<tbl_RoleMaster>("SP_RoleMaterList {0},{1}", parameter).ToList();
            //if (!string.IsNullOrEmpty(Roleobj.DisplayNameS))
            //    rs = db.tbl_RoleMaster.Where(x => x.RoleName.Contains("/" + Roleobj.DisplayNameS + "/")).OrderBy(z => z.RoleName).ToList();
            //else
            //    rs = db.tbl_RoleMaster.OrderBy(z => z.RoleName).ToList();
            Roleobj.RoleMasterModelList = (from s in rs
                                           select new RoleMasterList
                                           {
                                               RoleID = s.RoleID,
                                               RoleName = s.RoleName,
                                               RoleDescription = s.RoleDescription,
                                               Status = s.IsActive == "A" ? "Active" : "In-Active",
                                               CreateName = Convert.ToInt32(s.CreateBy) > 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.CreateBy).FirstOrDefault().EmpName : "",
                                               CreateDate = Convert.ToDateTime(s.CreateDate, culture),
                                           }).ToList();
            return Roleobj.RoleMasterModelList;
        }
        public List<tbl_RoleMaster> GetCheckRoleMaster(string RoleName)
        {
            List<tbl_RoleMaster> rs = new List<tbl_RoleMaster>();

            rs = db.tbl_RoleMaster.Where(x => x.RoleName == RoleName).ToList();

            return rs;
        }
        public bool GetCheckActiveRoleMaster(int Id)
        {
            Boolean rs = false;

            int Cn = (from s in db.tbl_RoleMapping.Where(x => x.RoleId == Id).ToList()
                      join u in db.tbl_UserDetail.Where(z => z.IsActive == 1).ToList() on s.UserId equals u.EmpId
                      select new { u.EmpId }
                                           ).ToList().Count();
            if (Cn > 0)
                rs = true;
            return rs;
        }
        public string CreateRoleMaster(RoleMasterModel Roleobj, int CreateBy, string IP)
        {
            var Check = db.tbl_RoleMaster.Where(x => x.RoleName == Roleobj.RoleName).FirstOrDefault();
            if (Check != null)
                result = "Role Name Already Exits";
            else
            {
                tbl_RoleMaster RoleInsert = new tbl_RoleMaster();
                RoleInsert.RoleName = Roleobj.RoleName;
                RoleInsert.RoleDescription = Roleobj.RoleDescription;
                RoleInsert.IsActive = "A";
                RoleInsert.CreateBy = CreateBy;
                RoleInsert.CreateDate = DateTime.Now;
                RoleInsert.IpAddress = IP;
                db.tbl_RoleMaster.Add(RoleInsert);
                db.SaveChanges();
                result = "Role Created Successfully";
            }
            return result;
        }
        public string UpdateRoleMaster(RoleMasterModel Roleobj, int CreateBy, string IP)
        {
            var Check = db.tbl_RoleMaster.Where(x => x.RoleName == Roleobj.RoleName && x.RoleID != Roleobj.RoleID).FirstOrDefault();
            if (Check != null)
                result = "Role Name Already Exits";
            else
            {
                var UpdateRole = db.tbl_RoleMaster.Where(x => x.RoleID == Roleobj.RoleID).FirstOrDefault();


                UpdateRole.RoleName = Roleobj.RoleName;
                UpdateRole.RoleDescription = Roleobj.RoleDescription;
                UpdateRole.IsActive = "A";
                UpdateRole.UpdateBy = CreateBy;
                UpdateRole.UpdateOn = DateTime.Now;
                UpdateRole.IpAddress = IP;
                db.Entry(UpdateRole).State = EntityState.Modified;
                db.SaveChanges();
                result = "Role Updated Successfully";
            }
            return result;
        }
        #endregion
        #region Role Map Master
        public List<RoleMapList> GetRoleMapUserList(RoleMapModel obj)
        {
            using (var db = new HRDataEntities())
            {
                obj.RoleMaplist = (from s in db.Sp_GetRoleMappingList(obj.MapId, obj.RoleId, obj.UserId, obj.CreateBy, obj.IpAddress, "S").ToList()
                                   select new RoleMapList
                                   {
                                       MapId = s.MapId,
                                       RoleName = s.RoleName,
                                       RoleId = s.RoleId,
                                       UserId = s.EmpID,
                                       EmpName = s.EmpName
                                   }).ToList();
            }
            return obj.RoleMaplist;
        }
        public string CreateUpdateUserRoleMapping(RoleMapModel obj, string IpAddress, int UserId)
        {
            string Results = "";
            try
            {
                using (var db = new HRDataEntities())
                {
                    if (obj.MapId == 0)
                    {
                        var result = db.tbl_RoleMapping.Where(x => x.RoleId == obj.RoleId && x.UserId == obj.UserId).ToList();
                        if (result.Count != 0)
                        {
                            Results = CommonMessage.AlredyExist;

                        }
                        else
                        {
                            var result2 = db.Sp_GetRoleMappingList(obj.MapId, obj.RoleId, obj.UserId, obj.CreateBy, obj.IpAddress, "I").ToList();
                            Results = "Role has been added successfully";
                        }
                    }
                    if (obj.MapId != 0)
                    {
                        var result1 = db.tbl_RoleMapping.Where(x => x.RoleId == obj.RoleId && x.UserId == obj.UserId && x.MapId != obj.MapId).ToList();
                        if (result1.Count != 0)
                        {
                            Results = CommonMessage.AlredyExist;

                        }
                        obj.CreateBy = UserId;
                        obj.IpAddress = IpAddress;
                        var result = db.Sp_GetRoleMappingList(obj.MapId, obj.RoleId, obj.UserId, obj.CreateBy, obj.IpAddress, "U");
                        Results = "Role has been updated successfully";

                    }
                }
            }
            catch
            {
                Results = CommonMessage.Catchmsg;
            }

            return Results;
        }
        #endregion

        #region HolidayMaster
        public HolidayMasterModel GetHoliday(int? Month, int Year, int? Pertainto, string HolidayType)
        {
            HolidayMasterModel obj = new HolidayMasterModel();
            var D1 = db.Sp_HolidaySearch(Month, Year, Pertainto, HolidayType).ToList();
            obj.HoliDayList = (from s in D1
                               select new HoliDayData
                               {
                                   HolidayId = Convert.ToInt32(s.HolidayId),
                                   HoliDayDate = Convert.ToDateTime(s.HolidayDate, culture),
                                   Holiday = s.Holiday,
                                   HolidayTypeId = s.HolidayTypeId,
                                   HolidayTypeName = s.HolidayTypeName,
                                   HolidayType = s.TypeHoliday,
                                   HolidayTypeNames = s.TypeHoliday,
                                   TypeHolidayId = s.TypeHolidayId,
                               }).ToList();
            obj.Year = Year;
            obj.Month = Month;
            obj.Pertainto = Pertainto;
            return obj;
        }
        public List<SelectListItem> GetHolidayTypeDD(string HolidayName)
        {
            List<SelectListItem> HolidayTypeList = new List<SelectListItem>();
            HolidayTypeList = (from s in db.Sp_GetHolidayType(HolidayName).OrderBy(x => x.Name)
                               select new SelectListItem
                               {
                                   Value = s.TypeId.ToString(),
                                   Text = s.Name,
                               }).ToList();
            return HolidayTypeList;
        }
        public List<SelectListItem> GetHolidayTypeWithOther(string HolidayName)
        {
            List<SelectListItem> HolidayTypeList = new List<SelectListItem>();
            HolidayTypeList = (from s in db.Sp_GetHolidayType(HolidayName).OrderBy(x => x.Name)
                               select new SelectListItem
                               {
                                   Value = s.TypeId.ToString(),
                                   Text = s.Name,
                               }).ToList();
            SelectListItem s1 = new SelectListItem();
            s1.Value = "100";
            s1.Text = "Other";
            HolidayTypeList.Add(s1);
            return HolidayTypeList;
        }
        public string CreateHoliday(string HolidayDate, int TypeId, string HoliDayName, int? CreateBy, string IpAddress, string HolidayType)
        {
            DateTime dt = Convert.ToDateTime(HolidayDate, culture);
            var data = db.tbl_HolidayMaster.Where(x => DbFunctions.TruncateTime(x.HolidayDate) == DbFunctions.TruncateTime(dt) && x.HolidayType == TypeId).ToList();
            if (data.Count == 0)
            {

                var result2 = db.sp_InsertHolidayData(0, TypeId, HoliDayName, dt, CreateBy, IpAddress, "I", HolidayType);
                result = CommonMessage.Save;
            }
            else
            {
                result = CommonMessage.AlredyExist;
            }
            return result;
        }
        //public string UpdateHoliday(bool IsChecked, int TypeId, string HolidayDate, string HoliDayName, int? CreateBy, string IpAddress)
        //{
        //    DateTime Dt = Convert.ToDateTime(HolidayDate, culture);
        //    if (IsChecked == false)
        //    {
        //        var D1 = db.tbl_HolidayMaster.Where(x => DbFunctions.TruncateTime(x.HolidayDate) == DbFunctions.TruncateTime(Dt) && x.HolidayType == TypeId).FirstOrDefault();
        //        if (D1 != null)
        //        {
        //            db.tbl_HolidayMaster.Remove(D1);
        //            db.SaveChanges();
        //        }
        //    }
        //    else if (IsChecked == true)
        //    {
        //        var D1 = db.tbl_HolidayMaster.Where(x => DbFunctions.TruncateTime(x.HolidayDate) == DbFunctions.TruncateTime(Dt) && x.HolidayType == TypeId).FirstOrDefault();
        //        if (D1 != null)
        //        {
        //            D1.Holiday = HoliDayName;
        //            db.Entry(D1).State = EntityState.Modified;
        //        }
        //        else
        //        {
        //            tbl_HolidayMaster In = new tbl_HolidayMaster();
        //            In.Holiday = HoliDayName;
        //            In.HolidayDate = Dt;
        //            In.CreateBy = CreateBy;
        //            In.CreateDate = DateTime.Now;
        //            In.IpAddress = IpAddress;
        //            In.HolidayType = TypeId;
        //            db.tbl_HolidayMaster.Add(In);
        //        }
        //        db.SaveChanges();
        //    }
        //    result = "Updated Successfully";
        //    return result;
        //}
        public string UpdateHoliday(HolidayMasterModel obj, int? CreateBy, string IpAddress)
        {
            DateTime Dt = Convert.ToDateTime(obj.HolidayDate, culture);

            // 1. Pehle us specific date ke saare purane records delete karein
            var oldRecords = db.tbl_HolidayMaster.Where(x => DbFunctions.TruncateTime(x.HolidayDate) == DbFunctions.TruncateTime(Dt)).ToList();
            if (oldRecords.Any())
            {
                db.tbl_HolidayMaster.RemoveRange(oldRecords);
                db.SaveChanges();
            }

            // 2. Ab jo naye checkboxes select kiye hain, unhe insert karein
            foreach (var item in obj.TypeData.Where(x => x.IsCheked == true))
            {
                tbl_HolidayMaster newItem = new tbl_HolidayMaster();
                newItem.Holiday = obj.HoliDayName;
                newItem.HolidayDate = Dt;
                newItem.CreateBy = CreateBy;
                newItem.CreateDate = DateTime.Now;
                newItem.IpAddress = IpAddress;
                newItem.HolidayType = item.TypeId; // Pertain To ID
                newItem.TypeHoliday = obj.HolidayType; // GH/RH
                db.tbl_HolidayMaster.Add(newItem);
            }

            db.SaveChanges();
            return "Updated Successfully";
        }
        #endregion

        #region WorkLocation
        public WorkLocationModel GetWorkLocation(string LocationName)
        {
            WorkLocationModel obj = new WorkLocationModel();
            var D1 = db.SP_GetWorkLocation(LocationName).ToList();
            obj.WorkLocationList = (from s in D1
                                    select new WorkLocationDetail
                                    {
                                        LocationId = s.LocationId,
                                        LocationName = s.LocationName,
                                        CreateBy = s.CreateBy,
                                        CreateOn = (DateTime)s.CreateOn,
                                        CreateByName = s.CreateByName,
                                        Status = s.Status
                                    }).ToList();
            obj.LocationNameS = LocationName;
            return obj;
        }
        public string CreateWorkLocation(string LocationName, int? CreateBy, string IpAddress)
        {
            var Check = db.tbl_WorkLocationMaster.Where(x => x.LocationName == LocationName).FirstOrDefault();
            if (Check != null)
                result = "Location Name already exist";
            else
            {
                tbl_WorkLocationMaster obj = new tbl_WorkLocationMaster();
                obj.LocationName = LocationName;
                obj.CreateBy = CreateBy;
                obj.CreateOn = DateTime.Now;
                obj.IpAddressIMEI = IpAddress;
                obj.IsActive = 1;
                db.tbl_WorkLocationMaster.Add(obj);
                db.SaveChanges();
                result = CommonMessage.Save;
                result = "Location Name Save Successfully";
            }
            return result;
        }
        public string UpdateWorkLocation(int LocationId, string LocationName, int? CreateBy, string IpAddress)
        {
            var Check = db.tbl_WorkLocationMaster.Where(x => x.LocationName == LocationName && x.LocationId != LocationId).FirstOrDefault();
            if (Check != null)
                result = "Location Name already exist";
            if (Check == null)
            {
                var Update = db.tbl_WorkLocationMaster.Where(x => x.LocationId == LocationId).FirstOrDefault();
                Update.LocationName = LocationName;
                db.Entry(Update).State = EntityState.Modified;
                db.SaveChanges();
                result = "Location Name Updated Successfully";
            }
            return result;
        }
        public WorkLocationModel GetLocationById(int LocationId)
        {
            WorkLocationModel obj = new WorkLocationModel();
            obj = db.tbl_WorkLocationMaster.Where(x => x.LocationId == LocationId).Select(y => new WorkLocationModel { LocationId = y.LocationId, LocationName = y.LocationName }).FirstOrDefault();
            return obj;
        }
        public string UpdateLocationStatus(int Id)
        {
            int Update = 1;
            var ch = db.tbl_WorkLocationMaster.Where(x => x.LocationId == Id).FirstOrDefault();
            if (ch.IsActive == 1)
                Update = 0;
            else
                Update = 1;
            ch.IsActive = Update;
            db.Entry(ch).State = EntityState.Modified;
            db.SaveChanges();
            result = "ok";
            return result;
        }
        #endregion
        #region WorkLocationMapping
        public List<SelectListItem> GetWorkLocationDD(int? LocationId)
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_WorkLocationMaster.Where(x => x.IsActive == 1).OrderBy(x => x.LocationName)
                       select new SelectListItem
                       {
                           Value = s.LocationId.ToString(),
                           Text = s.LocationName,
                           Selected = s.LocationId == LocationId ? true : false,
                       }).ToList();
            return EmpList;
        }
        public WorkLocationMappingModel GetWorkLocationMappingList(int? EmpId)
        {
            WorkLocationMappingModel obj = new WorkLocationMappingModel();
            // obj.LocationMappingDataList = (from s in db.SP_GetTempEmlpoyeeLocation(EmpId).ToList()
            obj.LocationMappingDataList = (from s in db.SP_GetTempEmlpoyeeLocationReport_Data(EmpId).ToList()
                                           select new LocationMappingData
                                           {
                                               EmpId = s.EmpId,
                                               EmpName = s.EmpName,
                                               DefaultWorkLocId = s.LocationId,
                                               Location = s.LocationName,
                                               FromDate = s.FromDate,
                                               ToDate = s.ToDate,
                                           }).ToList();
            return obj;
        }

        public string InsertWorkLocationMapping(string Fromdate, int EmpId, int LocationId, int? CreateBy, string IpAddress)
        {
            DateTime Fromdate1 = Convert.ToDateTime(Fromdate, culture);
            db.Sp_InsertTempEmlpoyeeLocation(Fromdate1, EmpId, LocationId, CreateBy, IpAddress);
            result = "Location Mapped Successfully";
            return result;
        }
        public string ChanageWorklocation(int EmpId, int LocationId, string From, int? CreateBy)
        {
            DateTime FromDate = Convert.ToDateTime(From, culture);
            var D1 = db.Sp_ChangeWorkingLocation(EmpId, LocationId, FromDate, CreateBy);
            result = "Location Changed Successfully";
            return result;
        }

        #endregion
        #region UpdateAttendance
        public UpdateEmployeeAttendance GetListUpdateAttendance_new(int? EmpId, int? Status, int? ReportingManagerId, int Month, int Year)
        {
            UpdateEmployeeAttendance obj = new UpdateEmployeeAttendance();
            List<int> TeamList = new List<int>();
            List<int?> TeamList1 = new List<int?>();
            TeamList1.Add(1);
            TeamList1.Add(2);
            TeamList1.Add(3);
            if (ReportingManagerId != 1)
                TeamList = db.tbl_UserDetail.Where(x => x.ReportingManager == ReportingManagerId).Select(x => x.EmpId).ToList();
            else
                TeamList = db.tbl_UserDetail.Where(z => TeamList1.Contains(z.UserType)).Select(x => x.EmpId).ToList();

            var parameter = new object[] { EmpId, Status, Month, Year };

            var D1 = db.Database.SqlQuery<UpdateEmployeeAttendanceData>("Sp_GetListAttendanceForUpdate_New {0},{1},{2},{3}", parameter).ToList();
            //var D1 = db.Sp_GetListAttendanceForUpdate(EmpId, Status).Where(x => TeamList.Contains(x.EmpId)).ToList();
            if (Status == 1)
            {
                obj.UpdateEmployeeAttendanceDataList = (from s in D1.Where(x => x.UpdatedById != 0)
                                                        select new UpdateEmployeeAttendanceData
                                                        {
                                                            EmpId = s.EmpId,
                                                            EmpName = s.EmpName,
                                                            WorkDate = s.WorkDate,
                                                            InTime = s.InTime,
                                                            InTimeLocation = s.InTimeLocation,
                                                            InTimeCurrentLocation = s.InTimeCurrentLocation,
                                                            OutTime = s.OutTime,
                                                            OutTimeLocation = s.OutTimeLocation,
                                                            OutTimeCurrentLocation = s.OutTimeCurrentLocation,
                                                            SpentTime = s.SpentTime,
                                                            UpdatedBy = s.UpdatedBy,
                                                            UpdatedById = s.UpdatedById,
                                                            UpdatedStatus = s.UpdatedStatus,
                                                            DaysName = s.DaysName,
                                                            ShiftTiming = s.ShiftTiming,
                                                            ActualSpentTime = s.ActualSpentTime,
                                                        }).ToList();
            }
            else if (Status == 2)
            {
                obj.UpdateEmployeeAttendanceDataList = (from s in D1.Where(x => x.UpdatedById == 0 || x.UpdatedById != 1)
                                                        select new UpdateEmployeeAttendanceData
                                                        {
                                                            EmpId = s.EmpId,
                                                            EmpName = s.EmpName,
                                                            WorkDate = s.WorkDate,
                                                            InTime = s.InTime,
                                                            InTimeLocation = s.InTimeLocation,
                                                            InTimeCurrentLocation = s.InTimeCurrentLocation,
                                                            OutTime = s.OutTime,
                                                            OutTimeLocation = s.OutTimeLocation,
                                                            OutTimeCurrentLocation = s.OutTimeCurrentLocation,
                                                            SpentTime = s.SpentTime,
                                                            UpdatedBy = s.UpdatedBy,
                                                            UpdatedById = s.UpdatedById,
                                                            UpdatedStatus = s.UpdatedStatus,
                                                            DaysName = s.DaysName,
                                                            ShiftTiming = s.ShiftTiming,
                                                            ActualSpentTime = s.ActualSpentTime,

                                                        }).ToList();
                obj.UpdatedEmployeeAttendanceDataList = (from s in D1.Where(x => x.UpdatedById == 1)
                                                         select new UpdateEmployeeAttendanceData
                                                         {
                                                             EmpId = s.EmpId,
                                                             EmpName = s.EmpName,
                                                             WorkDate = s.WorkDate,
                                                             InTime = s.InTime,
                                                             InTimeLocation = s.InTimeLocation,
                                                             InTimeCurrentLocation = s.InTimeCurrentLocation,
                                                             OutTime = s.OutTime,
                                                             OutTimeLocation = s.OutTimeLocation,
                                                             OutTimeCurrentLocation = s.OutTimeCurrentLocation,
                                                             SpentTime = s.SpentTime,
                                                             UpdatedBy = s.UpdatedBy,
                                                             UpdatedById = s.UpdatedById,
                                                             UpdatedStatus = s.UpdatedStatus,
                                                             DaysName = s.DaysName,
                                                             ShiftTiming = s.ShiftTiming,
                                                             ActualSpentTime = s.ActualSpentTime,

                                                         }).ToList();
            }
            else
            {
                obj.UpdateEmployeeAttendanceDataList = (from s in D1
                                                        select new UpdateEmployeeAttendanceData
                                                        {
                                                            EmpId = s.EmpId,
                                                            EmpName = s.EmpName,
                                                            WorkDate = s.WorkDate,
                                                            InTime = s.InTime,
                                                            InTimeLocation = s.InTimeLocation,
                                                            InTimeCurrentLocation = s.InTimeCurrentLocation,
                                                            OutTime = s.OutTime,
                                                            OutTimeLocation = s.OutTimeLocation,
                                                            OutTimeCurrentLocation = s.OutTimeCurrentLocation,
                                                            SpentTime = s.SpentTime,
                                                            UpdatedBy = s.UpdatedBy,
                                                            UpdatedById = s.UpdatedById,
                                                            UpdatedStatus = s.UpdatedStatus,
                                                            DaysName = s.DaysName,
                                                            ShiftTiming = s.ShiftTiming,
                                                            ActualSpentTime = s.ActualSpentTime,

                                                        }).ToList();
            }

            obj.EmpId = EmpId;
            obj.Status = Status;
            return obj;
        }
        public UpdateEmployeeAttendance GetListUpdateAttendance(int? EmpId, int? Status, int? ReportingManagerId)
        {
            UpdateEmployeeAttendance obj = new UpdateEmployeeAttendance();
            List<int> TeamList = new List<int>();
            List<int?> TeamList1 = new List<int?>();
            TeamList1.Add(1);
            TeamList1.Add(2);
            TeamList1.Add(3);
            if (ReportingManagerId != 1)
                TeamList = db.tbl_UserDetail.Where(x => x.ReportingManager == ReportingManagerId).Select(x => x.EmpId).ToList();
            else
                TeamList = db.tbl_UserDetail.Where(z => TeamList1.Contains(z.UserType)).Select(x => x.EmpId).ToList();
            var D1 = db.Sp_GetListAttendanceForUpdate(EmpId, Status).Where(x => TeamList.Contains(x.EmpId)).ToList();
            if (Status == 1)
            {
                obj.UpdateEmployeeAttendanceDataList = (from s in D1.Where(x => x.UpdatedById != 0)
                                                        select new UpdateEmployeeAttendanceData
                                                        {
                                                            EmpId = s.EmpId,
                                                            EmpName = s.EmpName,
                                                            WorkDate = s.WorkDate,
                                                            InTime = s.InTime,
                                                            InTimeLocation = s.InTimeLocation,
                                                            InTimeCurrentLocation = s.InTimeCurrentLocation,
                                                            OutTime = s.OutTime,
                                                            OutTimeLocation = s.OutTimeLocation,
                                                            OutTimeCurrentLocation = s.OutTimeCurrentLocation,
                                                            SpentTime = s.SpentTime,
                                                            UpdatedBy = s.UpdatedBy,
                                                            UpdatedById = s.UpdatedById,
                                                            UpdatedStatus = s.UpdatedStatus,


                                                        }).ToList();
            }
            else if (Status == 2)
            {
                obj.UpdateEmployeeAttendanceDataList = (from s in D1.Where(x => x.UpdatedById == 0 || x.UpdatedById != 1)
                                                        select new UpdateEmployeeAttendanceData
                                                        {
                                                            EmpId = s.EmpId,
                                                            EmpName = s.EmpName,
                                                            WorkDate = s.WorkDate,
                                                            InTime = s.InTime,
                                                            InTimeLocation = s.InTimeLocation,
                                                            InTimeCurrentLocation = s.InTimeCurrentLocation,
                                                            OutTime = s.OutTime,
                                                            OutTimeLocation = s.OutTimeLocation,
                                                            OutTimeCurrentLocation = s.OutTimeCurrentLocation,
                                                            SpentTime = s.SpentTime,
                                                            UpdatedBy = s.UpdatedBy,
                                                            UpdatedById = s.UpdatedById,
                                                            UpdatedStatus = s.UpdatedStatus,

                                                        }).ToList();
                obj.UpdatedEmployeeAttendanceDataList = (from s in D1.Where(x => x.UpdatedById == 1)
                                                         select new UpdateEmployeeAttendanceData
                                                         {
                                                             EmpId = s.EmpId,
                                                             EmpName = s.EmpName,
                                                             WorkDate = s.WorkDate,
                                                             InTime = s.InTime,
                                                             InTimeLocation = s.InTimeLocation,
                                                             InTimeCurrentLocation = s.InTimeCurrentLocation,
                                                             OutTime = s.OutTime,
                                                             OutTimeLocation = s.OutTimeLocation,
                                                             OutTimeCurrentLocation = s.OutTimeCurrentLocation,
                                                             SpentTime = s.SpentTime,
                                                             UpdatedBy = s.UpdatedBy,
                                                             UpdatedById = s.UpdatedById,
                                                             UpdatedStatus = s.UpdatedStatus,

                                                         }).ToList();
            }
            else
            {
                obj.UpdateEmployeeAttendanceDataList = (from s in D1
                                                        select new UpdateEmployeeAttendanceData
                                                        {
                                                            EmpId = s.EmpId,
                                                            EmpName = s.EmpName,
                                                            WorkDate = s.WorkDate,
                                                            InTime = s.InTime,
                                                            InTimeLocation = s.InTimeLocation,
                                                            InTimeCurrentLocation = s.InTimeCurrentLocation,
                                                            OutTime = s.OutTime,
                                                            OutTimeLocation = s.OutTimeLocation,
                                                            OutTimeCurrentLocation = s.OutTimeCurrentLocation,
                                                            SpentTime = s.SpentTime,
                                                            UpdatedBy = s.UpdatedBy,
                                                            UpdatedById = s.UpdatedById,
                                                            UpdatedStatus = s.UpdatedStatus

                                                        }).ToList();
            }

            obj.EmpId = EmpId;
            obj.Status = Status;
            return obj;
        }
        public string PostUpdateAttendance(int EmpId, string WorkDate, string Status, int? UpdateBy)
        {
            DateTime DT = Convert.ToDateTime(WorkDate, culture);
            db.Sp_UpdateAttendanceStatus(EmpId, DT, Status, UpdateBy);
            result = "Attendance Status updated Successfully";
            return result;
        }
        #endregion
        #region DepartmentGovt
        public DepartmentGovtModel GetListDepartmentGovt(string DeptName)
        {
            DepartmentGovtModel obj = new DepartmentGovtModel();
            var D1 = db.Sp_GetHolidayType(DeptName).ToList();
            obj.HolidayTypeDataList = (from s in D1
                                       select new HolidayTypeData
                                       {
                                           TypeId = s.TypeId,
                                           DeptName = s.Name

                                       }).ToList();
            return obj;
        }
        public string InsertDepartmentGovt(string DeptName, int? CreateBy, string IpAddress)
        {
            tbl_HolidayType In = new tbl_HolidayType();
            In.Name = DeptName;
            In.CreateBy = CreateBy;
            In.CreateDate = DateTime.Now;
            In.IpAddress = IpAddress;
            db.tbl_HolidayType.Add(In);
            db.SaveChanges();
            result = "Data Save Successfully";
            return result;
        }
        public string UpdateDepartmentGovt(int TypeId, string DeptName, int? CreateBy, string IpAddress)
        {
            var D1 = db.tbl_HolidayType.Where(x => x.Name == DeptName && x.TypeId != TypeId).FirstOrDefault();
            if (D1 == null)
            {
                var D2 = db.tbl_HolidayType.Where(x => x.TypeId == TypeId).FirstOrDefault();
                D2.Name = DeptName;
                D2.UpdateBy = CreateBy;
                D2.UpdateDate = DateTime.Now;
                db.Entry(D2).State = EntityState.Modified;
                db.SaveChanges();
                result = "Data Updated Successfully";
            }
            else
            {
                result = "Holiday Type Already Exist";
            }
            return result;
        }
        #endregion
        #region UpdateTask
        public UpdateTaskModel GetListUpdateTask(string WorkDate, int? EmpId)
        {
            DateTime? WorkDate_N = null;
            if (!string.IsNullOrEmpty(WorkDate))
                WorkDate_N = Convert.ToDateTime(WorkDate, culture);
            UpdateTaskModel obj = new UpdateTaskModel();
            var D1 = db.SP_GetListForUpdateTaskByAdmin(WorkDate_N, EmpId);
            obj.UpdateTaskDataList = (from s in D1
                                      select new UpdateTaskData
                                      {
                                          TaskId = s.TaskId,
                                          EmpId = s.EmpId,
                                          EmpName = s.EmpName,
                                          ModuleName = s.ModuleName,
                                          SubModuleName = s.SubModuleName,
                                          TaskDescription = s.TaskDescription,
                                          ExpectedTime = s.ExpectedTime,
                                          ActualTime = s.ActualTime,
                                          StartDate = s.StartDate,
                                          CompletionDate = s.CompletionDate,
                                      }).ToList();
            obj.EmpId = EmpId;
            obj.WorkDate = WorkDate;
            return obj;
        }
        public string PostListUpdateTask(int TaskId, string Comment, string UpdatedActualTime)
        {
            var D1 = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
            D1.ActualTimeUpdateComment = Comment;
            D1.ActualTimeSpent = UpdatedActualTime;
            db.Entry(D1).State = EntityState.Modified;
            db.SaveChanges();
            result = "Actual time updated successfully";
            return result;
        }
        #endregion
        public List<GetAttendanceForTheMonthListResult> GetAttendanceForTheMonth(string AsOnDate, int? EmpId)
        {
            List<GetAttendanceForTheMonthListResult> EmpList = new List<GetAttendanceForTheMonthListResult>();
            DateTime? AsOnDate_Date = Convert.ToDateTime(AsOnDate, culture);
            var parameter = new object[] { AsOnDate_Date, EmpId, 1 };
            EmpList = db.Database.SqlQuery<GetAttendanceForTheMonthListResult>("Sp_GetAttendanceForMonth {0},{1},{2}", parameter).ToList();
            return EmpList;
        }
        #region Wages Register
        public List<JoinAndRelievinglist> GetJoiningdateRelievingdateEmp(int? Month, int FinYear, int EmpId)
        {
            var inJoinReliev = db.Sp_SearchbyJoiningDateAndRelievingDateText(Month, FinYear, EmpId).ToList();
            var EmpJoinRelievingList = (from s in inJoinReliev
                                        select new JoinAndRelievinglist
                                        {
                                            WRId = s.WRId,
                                            EmpId = s.EmpId,
                                            EmpName = s.EmpName,
                                            EmpCode = s.EmpCode,
                                            BankName = s.BankName,
                                            IFSCcode = s.IFSCcode,
                                            AccountNo = s.AccountNo,
                                            PanNo = s.PanNo,
                                            UAN_NO = s.UAN_NO,
                                            ESIC_No = s.ESIC_No,
                                            Basic = s.Basic,
                                            HRA = s.HRA,
                                            DA = s.DA,
                                            Conveyance = s.Conveyance,
                                            Medical = s.Medical,
                                            FoodAllowance = s.FoodAllowance,
                                            AdditionalAllowance = s.AdditionalAllowance,
                                            MonthlyIncentive = s.MonthlyIncentive,
                                            NightShiftAllowance = s.NightShiftAllowance,
                                            Bonus = s.Bonus,
                                            Total = s.Total,
                                            EmpPF = s.EmpPF,
                                            EmpESIC = s.EmpESIC,
                                            Advance = s.Advance,
                                            TDS = s.TDS,
                                            Other = s.Other,
                                            HistoryCount = s.HistoryCount,
                                            DeductionsTotal = s.DeductionsTotal,
                                            NetPayment = s.NetPayment == 0 ? null : s.NetPayment,
                                            ModeofPayment = s.ModeofPayment,
                                            RefNo = s.RefNo = s.RefNo,
                                            DateofPayment = s.DateofPayment,
                                            PaymentCount = s.PaymentCount,
                                            PaidPayment = s.PaidPayment,
                                            ActualPaidPayment = s.ActualPaidPayment,
                                            WageDate = s.WageDate,
                                            RequiredDays = s.RequiredDays,
                                            PersentDay = s.PersentDay,
                                            PayableDays = s.PayableDays,
                                            MonthDays = s.MonthDays
                                        }).ToList();

            return EmpJoinRelievingList;
        }
        public List<SelectListItem> bindDropdwonEmployeeName(int? FinYear, int? MonthNo)
        {
            List<SelectListItem> EmployeeList = new List<SelectListItem>();
            EmployeeList = (from s in db.Sp_SearchbyJoiningDateAndRelievingDate(MonthNo, FinYear, 0).OrderBy(x => x.EmpCode).ToList()
                            select new SelectListItem
                            {
                                Value = s.EmpId.ToString(),
                                Text = s.EmpName + " - " + s.EmpCode,
                            }).ToList();
            return EmployeeList;
        }
        #endregion
        #region pending for payment
        public List<JoinAndRelievinglist> BindPendingpayment()
        {
            var pendinglist = db.Sp_PendingForPaymentList_New().ToList();
            var Listtbl = (from s in pendinglist
                           select new JoinAndRelievinglist
                           {
                               EmpId = s.EmpId,
                               EmpName = s.EmpName,
                               BalancePayment = s.BalancePayment
                           }).ToList();

            return Listtbl;
        }
        #endregion
        #region WagesRegister Monthly Report
        public List<JoinAndRelievinglist> GetWagesRigsiterMonthlyReport(int FinYear)
        {
            var WagesMonthlyReportList = db.Sp_WagesRegisterMonthlyReport(FinYear).ToList();
            var EmpMonthlyReprot = (from s in WagesMonthlyReportList
                                    select new JoinAndRelievinglist
                                    {
                                        WRId = s.WRId,
                                        EmpId = s.EmpId,
                                        EmpName = s.EmpName,
                                        EmpCode = s.EmpCode,
                                        BankName = s.BankName,
                                        IFSCcode = s.IFSCcode,
                                        AccountNo = s.AccountNo,
                                        PanNo = s.PanNo,
                                        UAN_NO = s.UAN_NO,
                                        ESIC_No = s.ESIC_No,
                                        Basic = s.Basic,
                                        HRA = s.HRA,
                                        DA = s.DA,
                                        Conveyance = s.Conveyance,
                                        Medical = s.Medical,
                                        FoodAllowance = s.FoodAllowance,
                                        AdditionalAllowance = s.AdditionalAllowance,
                                        MonthlyIncentive = s.MonthlyIncentive,
                                        NightShiftAllowance = s.NightShiftAllowance,
                                        Bonus = s.Bonus,
                                        Total = s.Total,
                                        EmpPF = s.EmpPF,
                                        EmpESIC = s.EmpESIC,
                                        Advance = s.Advance,
                                        TDS = s.TDS,
                                        Other = s.Other,
                                        DeductionsTotal = s.DeductionsTotal,
                                        NetPayment = s.NetPayment == 0 ? null : s.NetPayment,
                                        ModeofPayment = s.ModeofPayment,
                                        RefNo = s.RefNo = s.RefNo,
                                        DateofPayment = s.DateofPayment,
                                        PaymentCount = s.PaymentCount,
                                    }).ToList();



            return EmpMonthlyReprot;
        }
        #endregion
        #region Add/Update State Of Supply     
        public int InsertStateOfSupply(StateOfSupplyModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var exists = db.tbl_SateOfSupply.Where(x => x.StateNo == obj.StateNo || x.StateName == obj.StateName).FirstOrDefault();
                if (exists == null)
                {
                    tbl_SateOfSupply Insert = new tbl_SateOfSupply();
                    Insert.StateName = obj.StateName;
                    Insert.StateNo = obj.StateNo;
                    Insert.SateOfSupply = (obj.StateNo + " - " + obj.StateName);
                    Insert.CreateBy = Convert.ToInt32(UserID);
                    Insert.CreateDate = DateTime.Now;
                    Insert.IPAddress = IpAddress;
                    db.tbl_SateOfSupply.Add(Insert);
                    db.SaveChanges();
                    Id = 1;
                }
                else
                    Id = 2;
            }
            return Id;
        }
        public int UpdateStateOfSupply(StateOfSupplyModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Check = db.tbl_SateOfSupply.Where(x => x.SateOfSupplyId == obj.SateOfSupplyId).FirstOrDefault();
                if (Check != null)
                {
                    var exists = db.tbl_SateOfSupply.Where(x => (x.StateNo == obj.StateNo || x.StateName == obj.StateName) && x.SateOfSupplyId != obj.SateOfSupplyId).FirstOrDefault();
                    if (exists == null)
                    {
                        Check.SateOfSupplyId = obj.SateOfSupplyId;
                        Check.StateName = obj.StateName;
                        Check.StateNo = obj.StateNo;
                        Check.SateOfSupply = (obj.StateNo + " - " + obj.StateName);
                        Check.CreateBy = Convert.ToInt32(UserID);
                        Check.CreateDate = DateTime.Now;
                        Check.IPAddress = IpAddress;
                        db.SaveChanges();
                        Id = 1;
                    }
                    else
                        Id = 2;
                }
            }
            return Id;
        }
        public List<StateOfSupplyModel> GetStateOfSupplylist(string SName, string Stno)
        {
            StateOfSupplyModel obj = new StateOfSupplyModel();
            var st = db.SP_GetRecordStateOfsupllyList(0, SName, Stno).ToList();
            var StOfSupplylist = (from s in st
                                  select new StateOfSupplyModel
                                  {
                                      SateOfSupplyId = s.SateOfSupplyId,
                                      SateOfSupply = s.SateOfSupply,
                                      CreateBy = s.CreateBy,
                                      CreateDate = Convert.ToDateTime(s.CreateDate, culture),
                                      IPAddress = s.IPAddress,
                                      StateNo = s.StateNo,
                                      StateName = s.StateName
                                  }).OrderBy(x => x.StateNo).ToList();
            return StOfSupplylist;
        }
        #endregion
        #region Add/Update Quantity Type     
        public int InsertGetQuantityType(QuantityTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            var exit = db.tbl_QuantityType.Where(x => x.QuantityType == obj.QuantityType).FirstOrDefault();
            using (var db = new HRDataEntities())
            {
                if (exit == null)
                {
                    tbl_QuantityType Insert = new tbl_QuantityType();
                    Insert.QuantityType = obj.QuantityType;
                    Insert.CreateBy = Convert.ToInt32(UserID);
                    Insert.CreateDate = DateTime.Now;
                    Insert.IPAddress = IpAddress;
                    db.tbl_QuantityType.Add(Insert);
                    db.SaveChanges();
                    Id = 1;
                }
                else
                {
                    Id = 2;
                }

            }
            return Id;
        }
        public int UpdateQuantityType(QuantityTypeModel obj, int UserID, string IpAddress)
        {
            int Id = 0;
            using (var db = new HRDataEntities())
            {
                var Check = db.tbl_QuantityType.Where(x => x.QuantityTypeId == obj.QuantityTypeId).FirstOrDefault();
                var exit = db.tbl_QuantityType.Where(x => x.QuantityType == obj.QuantityType && x.QuantityTypeId == obj.QuantityTypeId).FirstOrDefault();
                if (Check != null)
                {
                    if (exit == null)
                    {
                        Check.QuantityTypeId = obj.QuantityTypeId;
                        Check.QuantityType = obj.QuantityType;
                        Check.CreateBy = Convert.ToInt32(UserID);
                        Check.CreateDate = DateTime.Now;
                        Check.IPAddress = IpAddress;
                        db.SaveChanges();
                        Id = 1;
                    }
                }
                else
                    Id = 2;
            }
            return Id;
        }
        public List<QuantityTypeModel> GetQuantityTypelist(string QuantityT)
        {
            QuantityTypeModel obj = new QuantityTypeModel();
            var st = db.SP_QuantityType(0, QuantityT).ToList();
            var Quantitylist = (from s in st
                                select new QuantityTypeModel
                                {
                                    QuantityTypeId = s.QuantityTypeId,
                                    QuantityType = s.QuantityType,
                                    CreateBy = s.CreateBy,
                                    CreateDate = Convert.ToDateTime(s.CreateDate, culture),
                                    IPAddress = s.IPAddress,
                                }).ToList();
            return Quantitylist;
        }
        #endregion
        #region Offset 
        public List<SelectListItem> bindDropdwonEmployeeNameNew(int? FinYear)
        {
            List<SelectListItem> EmployeeList = new List<SelectListItem>();
            EmployeeList = (from s in db.Sp_BindDropdownEmp(FinYear).ToList()
                            select new SelectListItem
                            {
                                Value = s.EmpId.ToString(),
                                Text = s.EmpName
                            }).ToList();
            return EmployeeList;
        }
        public List<ExtraModelNw> GetExtraLsit(int FinYear, int? EmpId)
        {
            var D = db.Sp_ExtraPaymentListNew(FinYear, EmpId).ToList();
            var Extralist = (from s in D
                             select new ExtraModelNw
                             {
                                 Id = s.Id,
                                 EmpId = s.EmpId,
                                 Payment_Date = s.Payment_Date,
                                 ModeofPayment = s.ModeofPayment,
                                 RefNo = s.RefNo,
                                 ExtraAmount = s.ExtraAmount,
                                 ExtraPayment = s.ExtraPayment,
                                 ModePayment = s.ModePayment
                             }).ToList();
            return Extralist;
        }
        public List<SalaryModelNw> GetSalaryLsit(int FinYear, int? EmpId)
        {
            var D = db.Sp_SalaryList(FinYear, EmpId).ToList();
            var salarylist = (from s in D
                              select new SalaryModelNw
                              {
                                  WRId = s.WRId,
                                  FinYear = s.FinYear,
                                  MonthSrNo = "Salary for the month" + " " + s.MonthSrNo + "  " + s.FinYear,
                                  EmpId = s.EmpId,
                                  ActuaAmount = s.ActuaAmount == 0 ? null : s.ActuaAmount,
                                  WROffset = s.WROffset
                              }).Where(x => x.ActuaAmount != null).ToList();
            return salarylist;
        }

        #endregion
        #region  Lager 
        public List<AmountLagerWithfinancialyearReport> GetAmountlFinancialYear(int EmpId, int FinYear)
        {
            var D = db.Sp_GetAmountLagerWithfinancialyearList(EmpId, FinYear).ToList();

            var emplist = (from s in D
                           select new AmountLagerWithfinancialyearReport
                           {
                               tempId = s.tempId,
                               dates = s.dates,
                               details = s.details,
                               debit = s.debit,
                               credit = s.credit,
                               balances = s.balances,
                               Type = s.Type,
                               FileName = (s.FileName == null ? "" : s.FileName == "" ? "" : (PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_SalarySlip + @"\" + s.FileName))
                           }).ToList();
            return emplist;
        }
        #endregion
        #region Payment Payee
        public List<PaymentModal> GetPaymentPayeeDetails(string ClientDetail)
        {
            var parameters = new object[] { ClientDetail };
            var Result = db.Database.SqlQuery<PaymentModal>("Sp_GetClientDetailsForPaymentPayee {0}", parameters).ToList();
            return Result;
        }
        public List<PaymentModal> GetPaymentPayeeDetails_search(string ClientDetail_Search)
        {
            var parameters = new object[] { ClientDetail_Search };
            var Result = db.Database.SqlQuery<PaymentModal>("Sp_GetClientDetailsForPaymentPayee {0}", parameters).ToList();
            return Result;
        }
        #endregion
        #region
        public string UpdateSMSTemplateStatus(int Id)
        {
            int Update = 1;
            var ch = db.Tbl_User_SMSTemplate.Where(x => x.ID == Id).FirstOrDefault();
            if (ch.IsActive == 1)
                Update = 0;
            else
                Update = 1;
            ch.IsActive = Update;
            db.Entry(ch).State = EntityState.Modified;
            db.SaveChanges();
            result = "ok";
            return result;
        }
        #endregion
    }
}
