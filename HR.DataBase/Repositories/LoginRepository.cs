using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRModel;
using HR.SharedService;

namespace HR.DataBase.Repositories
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
        public int InsertLoginLockTable(string LoginId, string IpAddress)
        {
            int LockCount = 0;
            using (var db = new HRDataEntities())
            {
                int EmapId = db.tbl_LoginMaster.Where(x => x.LoginId == LoginId).FirstOrDefault().EmpId;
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
        public UserAuthenticationE CheckLoginuser(string LoginId, string Password)
        {
            UserAuthenticationE obj = new UserAuthenticationE();
            using (var db = new HRDataEntities())
            {
                var data = db.tbl_LoginMaster.Where(x => x.LoginId == LoginId && x.Password == Password && x.IsActive == 1).FirstOrDefault();
                if (data != null)
                {
                    obj.EmpId = data.EmpId;
                    obj.LoginId = data.LoginId;
                    obj.Password = data.Password;
                    obj.EmpCode = data.EmpCode;
                }
            }
            return obj;
        }
        public UserDetail_Entity GetLoginUserDetail(int EmpId, string EmpCode, string LoginId)
        {
            UserDetail_Entity obj = new UserDetail_Entity();
            using (var db = new HRDataEntities())
            {
                var s = db.tbl_UserDetail.Where(x => x.EmpId == EmpId && x.EmpCode == x.EmpCode).FirstOrDefault();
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
        public int CheckRoleExists(int EmpId)
        {
            int Msg = 0;
            using (var db = new HRDataEntities())
            {
                Msg = db.tbl_RoleMapping.Where(x => x.UserId == EmpId).Select(y => new { RoleID = y.RoleId }).Distinct().ToList().Count;

            }
            return Msg;
        }
        public string InvalidUserLogin(string LoginId, string Password, string IpAddress)
        {
            string Result = string.Empty;
            using (var db = new HRDataEntities())
            {
                if (db.tbl_LoginMaster.Where(x => x.LoginId == LoginId && x.IsActive == 1).FirstOrDefault() == null)
                    Result = CommonMessage.InvalidLoginId;
                else if (db.tbl_LoginMaster.Where(x => x.LoginId == LoginId && x.IsActive == 1 && x.Password == Password).FirstOrDefault() == null)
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
    }
}
