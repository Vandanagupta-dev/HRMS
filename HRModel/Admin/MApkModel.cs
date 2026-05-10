using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class MApkModel
    {
        public int? Id { get; set; }
        [Required(ErrorMessage = "Please Select Apk Name.")]
        public int ApkId { get; set; }
        [Required(ErrorMessage = "Please enter version no.")]
        public string ApkVersion { get; set; }
        public string ApkFile { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public string IpAddress { get; set; }
        public List<ApkModelList> Apklist { get; set; }
    }

    public class ApkModelList
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> AppId { get; set; }
        public string AppName { get; set; }
        public string ApkFile { get; set; }
        public string ApkVersion { get; set; }
        public string CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string Message { get; set; }
        public Nullable<int> MessageType { get; set; }
    }
    
}
