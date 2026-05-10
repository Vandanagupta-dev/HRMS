using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class AppAuthenticationDataModel
    {
        public int Id { get; set; }
        public string ServiceName { get; set; }
        public string AppLoginId { get; set; }
        public string AppPassword { get; set; }
        public int AppId { get; set; }
        public string AppName { get; set; }
        public int AppId_N { get; set; }
        public List<AppAuthenticationDataModel> AppAuthenticationDataList { get; set; }
    }
    public partial class InsertAPI_AuthenticationData_Result
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public partial class API_AuthenticationData
    {
        public int Id { get; set; }
        public string AppPassword { get; set; }
        public string AppLoginId { get; set; }
        public string WSName { get; set; }
        public int AppId { get; set; }
        public string AppName { get; set; }
    }
}
