using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class SMSTemplateModule
    {
        public int ID { get; set; }
        public string SMSTemplate { get; set; }
        public int ModuleID { get; set; }
        public int TemplateType { get; set; }
        public string EntityId { get; set; }
        public string ResisteredId { get; set; }
        public string ClientName { get; set; }
        public string TemplateId { get; set; }
        public string SMSTemplate_Edit { get; set; }
        public int ModuleID_Edit { get; set; }
        public int TemplateType_Edit { get; set; }
        public string EntityId_Edit { get; set; }
        public string ResisteredId_Edit { get; set; }
        public string TemplateId_Edit { get; set; }
        public string ClientName_Edit { get; set; }
        public string SMSTemplate_Search { get; set; }
        public Nullable<int> IsActive { get; set; }
        public List<SMSTemplateDetail> SMSTemplateDetailList { get; set; }
    }
    public class SMSTemplateDetail
    {
        public int ID { get; set; }
        public string SMSTemplate { get; set; }
        public string Entity_Id { get; set; }
        public string Template_Id { get; set; }
        public string Template_Type { get; set; }
        public string Resistered_TSP { get; set; }
        public string Module_Id { get; set; }
        public string ClientName { get; set; }
        public Nullable<int> IsActive { get; set; }

    }
}
