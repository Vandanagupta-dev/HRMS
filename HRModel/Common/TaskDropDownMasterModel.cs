using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class TaskDropDownMasterModel
    {
        public int PageNamePendencyId { get; set; }
        public int? PageStatusId { get; set; }
        public string AddPageName { get; set; }
        public int SubModuleId { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleNameS { get; set; }
        public string SubModuleNameS { get; set; }
        public string SubModuleName { get; set; }
        public string PageName { get; set; }
        public int? PageNameId { get; set; }
        public int? NoOfDD { get; set; }
        public int? NoOfTextbox { get; set; }
        public int? NoOfFileUpload { get; set; }
        public int? NoofRadioButton { get; set; }
        public int? NoofCheckBox { get; set; }
        public string OtherNote { get; set; }
        public int? ActionBtn { get; set; }
        public int? NoOfPopUp { get; set; }
        public string PageFile { get; set; }
        public string PageFile1 { get; set; }
        public int Flag { get; set; }
        public List<TaskDropDownData> TaskDropDownDataList { get; set; }
        public List<TaskDropDownPage> TaskDropDownPageList { get; set; }
        public string Search { get; set; }
    }
    public class TaskDropDownData
    {
        public int? ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ModuelStatus { get; set; }
        public int SubModuleId { get; set; }
        public string SubModuleName { get; set; }
        public string SubModuleStatus { get; set; }
        public int? PageNameId { get; set; }
        public string PageName { get; set; }
        public string PageNameStatus { get; set; }
        public string NoOfDD { get; set; }
        public string NoOfTextbox { get; set; }
        public string NoOfFileUpload { get; set; }
        public string NoofReadioButton { get; set; }
        public string NoofCheckBox { get; set; }
        public string OtherNote { get; set; }
        public string ActionBtn { get; set; }
        public int? Popup { get; set; }
        public string PageFile { get; set; }
        public int? Flag { get; set; }
        public string Flag_Name { get; set; }
    }

    public class TaskDropDownPage
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int ModuleStatus { get; set; }
        public int SubModuleId { get; set; }
        public string SubModuleName { get; set; }
        public int SubModuleStatus { get; set; }
        public int? PageNameId { get; set; }
        public string PageName { get; set; }
        public int PageNameStatus { get; set; }
        public string PageNameStatus_N { get; set; }
        public string NoOfDropDown { get; set; }
        public string NoOfTextbox { get; set; }
        public string NoOfFileUpload { get; set; }
        public string NoOfRadioButton { get; set; }
        public string NoOfCheckBox { get; set; }
        public string OtherNote { get; set; }
        public string NoOfActionButton { get; set; }
        public int Flag { get; set; }
        public string Flag_Name { get; set; }
        public int PopupName { get; set; }
        public string PageFileName { get; set; }
        public string EmpName { get; set; }
        public int CreateBy { get; set; }
    }
}
