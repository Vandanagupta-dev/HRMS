using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class TaskRepositoryModel
    {
        public string VersionNo { get; set; }
        public int ModuleId { get; set; }
        public string RepositoryDate { get; set; }
        public List<RepositoryData> RepositoryDataList { get; set; }
    }
}
