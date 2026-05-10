using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class WorkLocationMappingModel
    {
        public int EmpId { get; set; }
        public int LocationId { get; set; }
        public string FromDate { get; set; }
        public string EmpName { get; set; }
        public List<LocationMappingData> LocationMappingDataList { get; set; }
    }
    public class LocationMappingData
    {
        public int Id { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public int DefaultWorkLocId { get; set; }
        public string Location { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public DateTime? Date { get; set; }
        public int EditType { get; set; }
        public string Type { get; set; }
    }
}
