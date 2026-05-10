using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel.Admin
{
    public class OtherInfoModel
    {
        public int? SearchCategoryId { get; set; }
        public int? SearchTypeId { get; set; }
        public int? SearchSubTypeId { get; set; }
        public string SearchDescription { get; set; }

        public int OtherInfoId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public int SubTypeId { get; set; }
        public string SubTypeName { get; set; }
        public string Description { get; set; }
        public string BtnSearch { get; set; }
        public string SearchUniquePin { get; set; }
        public string ImpDate { get; set; }
        public string ImpRemarks { get; set; }
        public List<OtherInfoMasterE> OtherInfoMasterList { get; set; }
    }
    public class OtherInfoMasterE
    {
        public int OtherInfoId { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? TypeId { get; set; }
        public string TypeName { get; set; }
        public int? SubTypeId { get; set; }
        public string SubTypeName { get; set; }
        public string Description { get; set; }
        public string ImpDate { get; set; }
        public string ImpRemarks { get; set; }
    }
    public class OtherInfo_CategoryMasterE
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
    public class OtherInfo_TypeMasterE
    {
        public int TypeId { get; set; }
        public string TypeName { get; set; }
    }
    public class OtherInfo_SubTypeMasterE
    {
        public int SubTypeId { get; set; }
        public string SubTypeName { get; set; }
    }
}
