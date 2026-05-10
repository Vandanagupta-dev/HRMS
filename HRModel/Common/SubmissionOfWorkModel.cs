using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HRModel.Common
{
    public class SubmissionOfWorkModel
    {

        public int TeamWorkId_Pk { get; set; }
        public int ProjectId_fk { get; set; }
        public int AssignUserId_fk { get; set; }
        public int? TaskId { get; set; }
        public string LinkURL { get; set; }
        [Required(ErrorMessage = "Please write Work Description")]
        public string WorkDesc { get; set; }
        public string Document { get; set; }
        public int WorkStatus { get; set; }
        public string Reply { get; set; }
        public int CreateBy_Fk { get; set; }
        public DateTime CreateDate { get; set; }
        public int UpdateBy_Fk { get; set; }
        public DateTime UpdateDate { get; set; }
        public string IPAddress { get; set; }

        public List<SubmissionOfWorkData> SubmissionOfWorkList { get; set; }
    }

    public class SubmissionOfWorkData
    {
        public int TeamWorkId_Pk { get; set; }
        public int ProjectId_fk { get; set; }
        public int AssignUserId_fk { get; set; }
        public int? TaskId { get; set; }
        public string LinkURL { get; set; }
        public string WorkDesc { get; set; }
        public string Document { get; set; }
        public int WorkStatus { get; set; }
        public string Reply { get; set; }
        public int CreateBy_Fk { get; set; }
        public DateTime CreateDate { get; set; }
        public int UpdateBy_Fk { get; set; }
        public DateTime UpdateDate { get; set; }
        public string IPAddress { get; set; }
    }
}
