using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class SubDocumentTypeModel
    {
        public string SubDocumentSearch { get; set; }
        public int DocumentId { get; set; }
        public int SubDocumentId { get; set; }
        public string SubDocumentType { get; set; }

        public List<SubDocumentTypeList> SubDocumentTypeLists { get; set; }
    }
    public class SubDocumentTypeList
    {
        public int Did { get; set; }
        public int DocumentId { get; set; }
        public string DocumentType { get; set; }
        public string SubDocumentType { get; set; }
        public int? CreateBy { get; set; }
        public string CreateByName { get; set; }
        public DateTime CreateDate { get; set; }

    }
}
