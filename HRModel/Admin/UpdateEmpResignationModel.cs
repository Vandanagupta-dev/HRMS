using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class UpdateEmpResignationModel
    {
        public int EmpIdAdd { get; set; }
        public string EmpCode { get; set; }
        public int? EmpId { get; set; }
        public string DateOfResignation { get; set; }
        public string RelievingDateAsPerLetter { get; set; }
        public string RelievingDate { get; set; }
        public string Status { get; set; }
        public List<ResignEmployee> ResignationList { get; set; }

    }
    public partial class getDatDiffResult
    {
     
        public string Diff { get; set; }
    }
    public class ResignEmployee
    {
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public string JoiningDate { get; set; }
        public string JoiningDateAsPerLetter { get; set; }
        public string ResignationDate { get; set; }
        public string RelievingDate { get; set; }
        public string RelievingDateAsPerLetter { get; set; }
        public int EmpId { get; set; }
        public string Duration { get; set; }
        public string NoticePeriodDuration { get; set; }
        public string Status { get; set; }
    }
    public class GetResignationEmpListResult
    {
        public int EmpId { get; set; }
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public string JoiningDate { get; set; }
        public string JoiningDateAsPerLetter { get; set; }
        public string ResignationDate { get; set; }
        public string RelievingDate { get; set; }
        public string RelievingDateAsPerLetter { get; set; }
        public string Status { get; set; }
    }
}
