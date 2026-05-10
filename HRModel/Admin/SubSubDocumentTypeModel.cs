using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class SubSubDocumentTypeModel
    {
        public string SubSubDocumentSearch { get; set; }
        public int DocumentId { get; set; }
        public int SubDocumentId { get; set; }
        public int SubSubDocumentId { get; set; }
        public string SubSubDocumentType { get; set; }

        public List<SubSubDocumentTypeList> SubSubDocumentTypeLists { get; set; }
    }
    public class SubSubDocumentTypeList
    {
        public int SubSubDocumentId { get; set; }
        public int? SubDocumentId { get; set; }
        public int? DocumentId { get; set; }
        public string DocumentType { get; set; }
        public string SubDocumentType { get; set; }
        public string SubSubDocumentType { get; set; }
        public int? CreateBy { get; set; }
        public string CreateByName { get; set; }
        public DateTime CreateDate { get; set; }

    }
}
