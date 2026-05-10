using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class WorkLocationModel
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public string LocationNameS{ get; set; }
        public List<WorkLocationDetail> WorkLocationList { get; set; }
    }
    public class WorkLocationDetail
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public DateTime CreateOn { get; set; }
        public int CreateBy { get; set; }
        public string CreateByName { get; set; }
        public int Status { get; set; }
    }
}
