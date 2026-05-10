using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class DocumentTypeModel
    {
        
        public string DocumentName { get; set; }
        [Required(ErrorMessage = "Please Enter Deparment")]
        public string DocumentType { get; set; }
        public int DptId { get; set; }
        public List<DocumentTypeList> DocumentTypeLists { get; set; }
    }
    public class DocumentTypeList
    {
        public int Did { get; set; }
        public string DocumentType { get; set; }
        public int? CreateBy { get; set; }
        public string CreateByName { get; set; }
        public DateTime CreateDate { get; set; }

    }
    
}
