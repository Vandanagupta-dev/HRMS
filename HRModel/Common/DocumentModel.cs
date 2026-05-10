using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class DocumentModel
    {
        public int Id { get; set; }
        public int UpdateId { get; set; }
        public int? EmpIdId { get; set; }
        public int IsDraft { get; set; }
        public int CompanyId { get; set; }
        public int VEmpIdId { get; set; }
        public int DocumentId { get; set; }
        public int? ClientId { get; set; }
        public string ClientDetail { get; set; }
        public int SubDocumentId { get; set; }
        public int? SubSubDocumentId { get; set; }
        public int QualificationTypeId { get; set; }
        public int OtherTypeId { get; set; }
        public string AddressTypeId { get; set; }
        public int DocumentFirstType { get; set; }
        public string DocumentFor { get; set; }
        public string DocumentFile { get; set; }
        public string DocumentDate { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedDate { get; set; }
        public string CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public string UpdateOn { get; set; }
        public string IpAddress { get; set; }
        public List<DocumentfileList> DocumentfileLists { get; set; }
        public int isAdmin { get; set; }
        public int? CreateEmpId { get; set; }
        public string SearchCompany { get; set; }
        public int SearchEmpId { get; set; }
        public string UpdateDocumentType { get; set; }
    }
    public class DocumentfileList
    {
        public string ClientDetail { get; set; }
        public int Id { get; set; }
        public int UpdateId { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public int DocumentId { get; set; }
        public int SubDocumentId { get; set; }
        public int? SubSubDocumentId { get; set; }
        public string DocumentTypeName { get; set; }
        public string SubDocumentTypeName { get; set; }
        public string SubSubDocumentTypeName { get; set; }
        public string DocumentFor { get; set; }
        public string DocumentFile { get; set; }
        public string DocumentDate { get; set; }
        public string DocumentOF { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedDate { get; set; }
        public string CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public string UpdateOn { get; set; }
        public string IpAddress { get; set; }
        public Nullable<int> IsDraft { get; set; }
        public int? CreateEmpId { get; set; }
        public int QualificationTypeId { get; set; }
        public int OtherTypeId { get; set; }
        public string AddressTypeId { get; set; }
        public string UpdateDocumentType { get; set; }
    }
}
