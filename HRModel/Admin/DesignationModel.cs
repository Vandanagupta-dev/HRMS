using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace HRModel
{
    public class DesignationModel
    {
        public string DesignationSearch { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public string Designation { get; set; }

        public List<DesignationData> DesignationList { get; set; }
    }
    public class DesignationData
    {
        public int DesignationId { get; set; }
        public string DesignationName { get; set; }
        public int Isactive { get; set; }
        public int CreateBy { get; set; }
        public string CreateByName { get; set; }
        public DateTime? CreateDate { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string Status { get; set; }

    }
}
