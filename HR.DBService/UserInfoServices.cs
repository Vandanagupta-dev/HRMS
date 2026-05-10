using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HR.DataBase;
using HR.SharedService;
namespace HR.DBService
{
    public class UserInfoServices
    {
        public string CokkieFormateUser = "{0}<{1}<{2}<{3}<{4}<{5}<{6}<{7}<{8}";
        
        public string CreateUserInfo(tbl_UserDetail user)
        {
            string Cookies = string.Empty;
            Int32 UserId = 0;
            string FullName = string.Empty;
            string ContactNumber = string.Empty; ;
            string Email = string.Empty;
            
            bool UserValidate = false;
            string userImage = string.Empty;
            string BirthDate = string.Empty;
            string EmpCode = string.Empty;
            int ReportingManager = 0;
            

            if (!string.IsNullOrEmpty(user.EmpId.ToString()))
            {
                UserId = user.EmpId;
            
            }
            if (!string.IsNullOrEmpty(user.EmpCode.ToString()))
            {
                EmpCode = user.EmpCode;

            }
            if (!string.IsNullOrEmpty(user.BirthDate.ToString()))
            {
                BirthDate = CommonServices.getFormatedDatetime(user.BirthDate);
            }
            if (!string.IsNullOrEmpty(user.EmpName))
            {
                FullName = SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(user.Title))+" "+ user.EmpName;
            }
            
            if (!string.IsNullOrEmpty(user.MobileNo.ToString()))
            {
                ContactNumber =Convert.ToString(user.MobileNo);
            }
            if (!string.IsNullOrEmpty(user.OfficialEmailId.ToString()))
            {
                Email = user.OfficialEmailId;
            }
            else if (!string.IsNullOrEmpty(user.PersonalEmailId.ToString()))
            {
                Email = user.PersonalEmailId;
            }
            else if (!string.IsNullOrEmpty(user.AlternateEmailId.ToString()))
            {
                Email = user.AlternateEmailId;
            }
            
            if (user.IsActive != null || user.IsActive != 0)
            {
                UserValidate = true;
            }
            if (user.ReportingManager != null || user.ReportingManager != 0)
            {
                ReportingManager =Convert.ToInt32(user.ReportingManager);
            }

            if (!string.IsNullOrEmpty(user.UserImage.ToString()))
            {
                userImage = string.Format(ImagesDirectoryStructure.getImagesPath(ImagesDirectoryNameEnum.UserImages), UserId, user.UserImage.ToString());
            }
            else
            {
                ConstantItems constantItoms = new ConstantItems();
                if (string.Equals(Convert.ToInt32(user.Gender), (Int32)EnumServices.Gender.Female))
                {
                    userImage = constantItoms.defaultImageForFeMale;
                }
                if (string.Equals(Convert.ToInt32(user.Gender), (Int32)EnumServices.Gender.Male))
                {
                    userImage = constantItoms.defaultImageForMale;
                }
                else
                {
                    userImage = constantItoms.defaultImageForMale;
                }
            }

            Cookies = string.Format(CokkieFormateUser, UserId, EmpCode, BirthDate, FullName, ContactNumber, Email, UserValidate, ReportingManager, userImage);


            return Cookies;
        }


        public static string GetUserInfo(string UserCookies, Int32 Index)
        {
            string returnUserUserInfo = string.Empty;
            string[] UserInfo = UserCookies.Split('<');
            returnUserUserInfo = UserInfo[Index];
            return returnUserUserInfo;
        }

    }

    public enum GetUserInfo
    {
        UserId = 0,
        EmpCode = 1,
        BirthDate = 2,
        FullName = 3,
        ContactNumber = 4,
        Email = 5,
        UserValidate = 6,
        ReportingManager = 7,
        userImage = 8
    }
}
