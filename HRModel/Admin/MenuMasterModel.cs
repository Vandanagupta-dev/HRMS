using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class MenuMasterModel
    {
        public int SubMenuId { get; set; }
        public int MenuType { get; set; }
        public string DisplayName { get; set; }
        public string URL { get; set; }
        public int SortOrder { get; set; }
        public string MenuNameS { get; set; }
        public int Id { get; set; }
        public int RoleId { get; set; }
        public List<MenuMasterData> MenuMasterDataList { get; set; }
        public List<MenuMasterData> MenuMasterDataList1 { get; set; }
    }
    public class MenuMasterData
    {
        public int Id { get; set; }
        public int MenuId { get; set; }
        public string DisplayName { get; set; }
        public string Url { get; set; }
        public int ParentId { get; set; }
        public int Level { get; set; }
        public int SortOrder { get; set; }
        public int Visible { get; set; }
        
    }
    public class RoleModel
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }

    public class MenuDetail
    {
        public int ParentId { get; set; }
        public string DispalyName { get; set; }
        public string URL { get; set; }
        public int SortOrder { get; set; }
    }
}
