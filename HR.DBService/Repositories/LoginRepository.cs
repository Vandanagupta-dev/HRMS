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
namespace HR.DBService.Repositories
{
    public class LoginRepository
    {
        public int GetLoginLockCount(string LoginId)
        {
            int LockCount = 0;
            using (var db = new HRDataEntities())
            {
                LockCount = db.tbl_LoginCount.Where(x => x.LoginId == LoginId).ToList().Count;
            }
            return LockCount;
        }
        public int InsertLoginLockTable(string LoginId,string IpAddress)
        {
            int LockCount = 0;
            using (var db = new HRDataEntities())
            {
                int EmapId= db.tbl_LoginMaster.Where(x => x.LoginId == LoginId).FirstOrDefault().EmpId;
                tbl_LoginCount tr = new tbl_LoginCount()
                {
                    LoginId = LoginId,
                    CreateBy = EmapId,
                    CreateDate = System.DateTime.Now,
                    IpAddress = IpAddress,
                };
                db.tbl_LoginCount.Add(tr);
                db.SaveChanges();
                LockCount = db.tbl_LoginCount.Where(x => x.LoginId == LoginId).ToList().Count;
            }
            return LockCount;
        }
        public UserAuthenticationE CheckLoginuser(string LoginId,string Password)
        {
            UserAuthenticationE obj = new UserAuthenticationE();
            using (var db = new HRDataEntities())
            {
                var data = db.tbl_LoginMaster.Where(x => x.LoginId == LoginId && x.Password==Password && x.IsActive==1).FirstOrDefault();
                if(data!=null)
                {
                    obj.EmpId = data.EmpId;
                    obj.LoginId = data.LoginId;
                    obj.Password = data.Password;
                    obj.EmpCode = data.EmpCode;
                }
            }
            return obj;
        }
        public UserDetail_Entity GetLoginUserDetail(int EmpId, string EmpCode,string LoginId)
        {
            UserDetail_Entity obj = new UserDetail_Entity();
            using (var db = new HRDataEntities())
            {
                var s = db.tbl_UserDetail.Where(x => x.EmpId==EmpId && x.EmpCode==x.EmpCode).FirstOrDefault();
                if (s != null)
                {                    
                    obj.UserID = s.EmpId;
                    obj.UserName = s.EmpName;
                    obj.EmpCode = s.EmpCode;
                    obj.MobileNo = s.MobileNo.ToString();
                    obj.EmailID = s.OfficialEmailId;
                    obj.UpdateBy = s.UpdateBy;
                    obj.Title = s.Title;
                    obj.ProfileUpdated = s.ProfileUpdated;
                    obj.DepartmenId = s.DepartmentId;
                    obj.DesigantionId = s.DesignationId;
                    obj.DepartmenName = "Dept Name";
                    obj.DesigantionName = "Dept Name";
                    obj.Gender = s.Gender;
                    obj.BirthDate = s.BirthDate;
                    obj.AlternateEmailId = s.AlternateEmailId;
                    obj.PersonalEmailId = s.PersonalEmailId;
                    obj.OfficialEmailId = s.OfficialEmailId;
                    obj.ReportingManager = s.ReportingManager;
                    obj.isReportingmgr = db.tbl_UserDetail.Where(x => x.ReportingManager == EmpId).ToList().Count>0?1:0;
                    obj.isTestingL1 = db.tbl_RoleMapping.Where(x => x.UserId == EmpId && x.RoleId==3).ToList().Count > 0 ? 1 : 0;
                    obj.isTestingL2 = db.tbl_RoleMapping.Where(x => x.UserId == EmpId && x.RoleId == 4).ToList().Count > 0 ? 1 : 0;
                    obj.isSubAdmin = db.tbl_RoleMapping.Where(x => x.UserId == EmpId && x.RoleId == 9).ToList().Count > 0 ? 1 : 0;
                    obj.isAdmin = Convert.ToInt32(s.UserType)==3?1:0;
                    obj.UserType = Convert.ToInt32(s.UserType);
                    obj.CompanyId = Convert.ToInt32(db.tbl_LoginMaster.Where(x => x.EmpId == EmpId).Select(x => x.CompanyTypeId).FirstOrDefault());
                    obj.UserImage = (s.UserImage == "" || s.UserImage == null) ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_ProfileImage + "/" + s.UserImage;
                    var delete = db.tbl_LoginCount.Where(x => x.LoginId == LoginId).ToList();
                    if (delete.Count != 0)
                    {
                        db.tbl_LoginCount.RemoveRange(delete);
                        db.SaveChanges();
                    }
                }
            }
            return obj;
        }
        public UserDetail_Entity GetLoginUserDetailByAdmin(int EmpId)
        {
            UserDetail_Entity obj = new UserDetail_Entity();
            using (var db = new HRDataEntities())
            {
                var s = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).FirstOrDefault();
                if (s != null)
                {
                    obj.UserID = s.EmpId;
                    obj.UserName = s.EmpName;
                    obj.EmpCode = s.EmpCode;
                    obj.MobileNo = s.MobileNo.ToString();
                    obj.EmailID = s.OfficialEmailId;
                    obj.UpdateBy = s.UpdateBy;
                    obj.Title = s.Title;
                    obj.ProfileUpdated = s.ProfileUpdated;
                    obj.DepartmenId = s.DepartmentId;
                    obj.DesigantionId = s.DesignationId;
                    obj.DepartmenName = "Dept Name";
                    obj.DesigantionName = "Dept Name";
                    obj.Gender = s.Gender;
                    obj.BirthDate = s.BirthDate;
                    obj.AlternateEmailId = s.AlternateEmailId;
                    obj.PersonalEmailId = s.PersonalEmailId;
                    obj.OfficialEmailId = s.OfficialEmailId;
                    obj.ReportingManager = s.ReportingManager;
                    obj.isReportingmgr = db.tbl_UserDetail.Where(x => x.ReportingManager == EmpId).ToList().Count > 0 ? 1 : 0;
                    obj.isTestingL1 = db.tbl_RoleMapping.Where(x => x.UserId == EmpId && x.RoleId == 3).ToList().Count > 0 ? 1 : 0;
                    obj.isTestingL2 = db.tbl_RoleMapping.Where(x => x.UserId == EmpId && x.RoleId == 4).ToList().Count > 0 ? 1 : 0;
                    obj.isSubAdmin = db.tbl_RoleMapping.Where(x => x.UserId == EmpId && x.RoleId == 9).ToList().Count > 0 ? 1 : 0;
                    obj.isAdmin = Convert.ToInt32(s.UserType) == 3 ? 1 : 0;
                    obj.UserType = Convert.ToInt32(s.UserType);
                    obj.CompanyId = Convert.ToInt32(db.tbl_LoginMaster.Where(x => x.EmpId == EmpId).Select(x => x.CompanyTypeId).FirstOrDefault());
                    obj.UserImage = (s.UserImage == "" || s.UserImage == null) ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_ProfileImage + "/" + s.UserImage;
                }
            }
            return obj;
        }
        public int CheckRoleExists(int EmpId)
        {
            int Msg = 0 ;
            using (var db = new HRDataEntities())
            {
                Msg = db.tbl_RoleMapping.Where(x => x.UserId == EmpId).Select(y => new { RoleID = y.RoleId }).Distinct().ToList().Count;
                
            }
            return Msg;
        }
        public string InvalidUserLogin(string LoginId,string Password,string IpAddress)
        {
            string Result = string.Empty;
            using (var db = new HRDataEntities())
            {
                if (db.tbl_LoginMaster.Where(x => x.LoginId == LoginId && x.IsActive == 1).FirstOrDefault() == null)
                    Result = CommonMessage.InvalidLoginId;
                else if (db.tbl_LoginMaster.Where(x => x.LoginId == LoginId && x.IsActive == 1 && x.Password==Password).FirstOrDefault() == null)
                {
                    tbl_LoginCount ins = new tbl_LoginCount();
                    ins.LoginId = LoginId;
                    ins.IpAddress = IpAddress;
                    ins.CreateBy = db.tbl_LoginMaster.Where(x => x.LoginId == LoginId && x.IsActive == 1).FirstOrDefault().EmpId;
                    ins.CreateDate = System.DateTime.Now;
                    db.tbl_LoginCount.Add(ins);
                    db.SaveChanges();
                    Result = CommonMessage.InvalidPassword;
                }

                else
                    Result = CommonMessage.InvalidLoginPassword;
            }
                return Result;

        }

        public List<MenuList> BindMenuList(int UserId)
        {
            List<MenuList> ls = new List<MenuList>();
            using (var db = new HRDataEntities())
            {
                var dualRole = db.tbl_RoleMapping.Where(x => x.UserId == UserId).Select(y => y.RoleId).ToList();
                {

                    var Data1 = db.tbl_MenuAccessMaster.Where(x => dualRole.Contains(x.RoleId)).Select(x => x.MenuId).Distinct().ToList();

                    var ListOfMenu = db.tbl_MenuMaster.Where(x => Data1.Contains(x.MenuId) && x.Visible == 1).Select(x => new { SortOrder = x.SortOrder, MenuId = x.MenuId, DisplayName = x.DisplayName, ParentId = x.ParentId, Url = x.Url, Level = x.Level }).OrderBy(x => x.SortOrder).ToList();
                    ls = (from s in ListOfMenu
                          select new MenuList
                          {
                              MenuId = s.MenuId,
                              DisplayName = s.DisplayName,
                              ParentId = Convert.ToInt32(s.ParentId),
                              Url = s.Url,
                              Level = Convert.ToInt32(s.Level),
                              SortOrder = Convert.ToInt32(s.SortOrder)
                          }).ToList();
                }
            }
            
            return ls.OrderBy(x=>x.Level).ThenBy(x=>x.SortOrder).ToList();
        }
    }
}
