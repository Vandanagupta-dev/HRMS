using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class MenuAccessModel
    {
        public int? RoleId { get; set; }
        public int AddRoleId { get; set; }
        public string MenuName { get; set; }
        public int MenuId_N { get; set; }
        public List<MenuAccessData> MenuAccessDataList { get; set; }
        public List<RoleModel> RoleModelList { get; set; }
    }

    public class MenuAccessData
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public int Level { get; set; }
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public string Url { get; set; }
        public int Visible { get; set; }
        public int SortOrder { get; set; }
        public int ParentId { get; set; }
        public List<RoleModel> RoleModelList { get; set; }
    }
}
