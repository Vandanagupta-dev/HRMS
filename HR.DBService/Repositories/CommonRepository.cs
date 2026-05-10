using HR.DataBase;
using HR.SharedService;
using HRModel.Admin;
using HRModel.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace HR.DBService.Repositories
{

    public class CommonRepository
    {
        IFormatProvider culture = new CultureInfo("en-GB", true);
        string result = "";
        HRDataEntities db = new HRDataEntities();
        public List<DocumentfileList> GetDocumentAPPList(int DocId, int SubDocId)
        {
            List<DocumentfileList> lt = new List<DocumentfileList>();
            List<tbl_DocumentDetail> rs = new List<tbl_DocumentDetail>();
            if (DocId > 0 && SubDocId > 0)
                rs = db.tbl_DocumentDetail.Where(x => x.DocumentId == DocId && x.SubDocumentId == SubDocId && (x.ApprovedBy == 0 || x.IsDraft == 1)).OrderByDescending(z => z.CreateDate).ToList();
            else if (DocId > 0 && SubDocId == 0)
                rs = db.tbl_DocumentDetail.Where(x => x.DocumentId == DocId && (x.ApprovedBy == 0 || x.IsDraft == 1)).OrderByDescending(z => z.CreateDate).ToList();
            else if (DocId == 0 && SubDocId > 0)
                rs = db.tbl_DocumentDetail.Where(x => x.SubDocumentId == SubDocId && (x.ApprovedBy == 0 || x.IsDraft == 1)).OrderByDescending(z => z.CreateDate).ToList();
            else
                rs = db.tbl_DocumentDetail.Where(x => (x.ApprovedBy == 0 || x.IsDraft == 1)).OrderByDescending(z => z.CreateDate).ToList();
            if (rs != null && rs.Count > 0)
            {
                foreach (var s in rs)
                {
                    DocumentfileList t = new DocumentfileList()
                    {
                        DocumentId = s.DocumentId,
                        DocumentTypeName = s.DocumentId > 0 ? db.tbl_DocumentType.Where(x => x.Id == s.DocumentId).FirstOrDefault().DocumentType : "",
                        SubDocumentId = s.SubDocumentId,
                        SubDocumentTypeName = s.SubDocumentId > 0 ? db.tbl_SubDocumentType.Where(x => x.Id == s.SubDocumentId).FirstOrDefault().SubDocumentType : "",
                        SubSubDocumentId = s.SubSubDocumentId,
                        SubSubDocumentTypeName = s.SubSubDocumentId > 0 ? db.tbl_SubSubDocumentType.Where(x => x.ID == s.SubSubDocumentId).Select(x => x.SubSubDocumentType).FirstOrDefault() : "",
                        DocumentFile = PhysicalFilePath.ActualPathName + "/" + PhysicalFilePath.Folder_PD + "/" + s.DocumentFile,
                        DocumentDate = s.DocumentDate != null ? Convert.ToDateTime(s.DocumentDate, culture).ToString("dd/MM/yyyy") : "",
                        DocumentOF = s.EmpId > 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.EmpId).FirstOrDefault().EmpName : "",
                        ApprovedBy = s.ApprovedBy > 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.ApprovedBy).FirstOrDefault().EmpName : "",
                        ApprovedDate = s.ApprovedDate != null ? Convert.ToDateTime(s.ApprovedDate, culture).ToString("dd/MM/yyyy") : "",
                        CreateBy = s.CreateBy > 0 ? db.tbl_UserDetail.Where(x => x.EmpId == s.CreateBy).FirstOrDefault().EmpName : "",
                        CreateDate = s.CreateDate != null ? Convert.ToDateTime(s.CreateDate, culture).ToString("dd/MM/yyyy") : "",
                        Id = s.Id,
                        EmpId = s.EmpId,
                        EmpName = s.EmpId > 0 ? db.tbl_UserDetail.Where(z => z.EmpId == s.EmpId).Select(x => x.EmpName).FirstOrDefault() : "",
                        DocumentFor = s.DocumentFor,
                        ClientDetail = s.CompanyId > 0 ? db.tbl_CompanyDetail.Where(x => x.Id == s.CompanyId).Select(x => x.CompanyName).FirstOrDefault() : "",
                        UpdateDocumentType = "Upload",
                    };
                    lt.Add(t);
                }
            }
            return lt;
        }
        public int ApprovedDocumentData(int Ids, int UserId, string Ipaddress)
        {
            int Id = 0;
            var s = db.tbl_DocumentDetail.Where(x => x.Id == Ids).FirstOrDefault();
            if (s != null)
            {
                tbl_DocumentDetailHistory h = new tbl_DocumentDetailHistory();
                h.Id = s.Id;
                h.EmpId = s.EmpId;
                h.DocumentDate = s.DocumentDate;
                h.DocumentFile = s.DocumentFile;
                h.ApprovedBy = s.ApprovedBy;
                h.ApprovedDate = s.ApprovedDate;
                h.CreateBy = s.CreateBy;
                h.CreateDate = s.CreateDate;
                h.DocumentId = s.DocumentId;
                h.DocumentFor = s.DocumentFor;
                h.SubDocumentId = s.SubDocumentId;
                h.IpAddress = s.IpAddress;
                h.UpdateBy = s.UpdateBy;
                h.UpdateOn = s.UpdateOn;
                h.HCreateBy = UserId;
                h.HCreateDate = System.DateTime.Now;
                h.HIpAddress = Ipaddress;
                db.tbl_DocumentDetailHistory.Add(h);
                s.ApprovedBy = UserId;
                s.ApprovedDate = System.DateTime.Now;
                s.UpdateBy = UserId;
                s.UpdateOn = System.DateTime.Now;
                s.IpAddress = Ipaddress;
                db.Entry(s).State = EntityState.Modified;
                db.SaveChanges();
                Id = 1;
            }
            return Id;
        }
        public List<DocumentfileList> GetDocumentPDList(int EmpId)
        {
            List<DocumentfileList> lt = new List<DocumentfileList>();
            List<DocumentfileList> rs = new List<DocumentfileList>();
            if (EmpId > 0)
                rs = db.Database.SqlQuery<DocumentfileList>("GetDocumentPDList").Where(x => x.EmpId == EmpId).ToList();
            //db.tbl_DocumentDetail.Where(x => x.EmpId == EmpId).OrderByDescending(z => z.CreateDate).ToList();
            else
                rs = db.Database.SqlQuery<DocumentfileList>("GetDocumentPDList").ToList();
            //db.tbl_DocumentDetail.OrderByDescending(z => z.CreateDate).ToList();
            if (rs != null && rs.Count > 0)
            {
                foreach (var s in rs)
                {
                    DocumentfileList t = new DocumentfileList()
                    {
                        DocumentId = s.DocumentId,
                        DocumentTypeName = s.DocumentTypeName,
                        SubDocumentId = s.SubDocumentId,
                        SubDocumentTypeName = s.SubDocumentTypeName,
                        SubSubDocumentId = s.SubSubDocumentId,
                        SubSubDocumentTypeName = s.SubSubDocumentTypeName,
                        DocumentFile = (s.DocumentFile == null ? "" : s.DocumentFile == "" ? "" : PhysicalFilePath.ActualPathName + "/" + PhysicalFilePath.Folder_PD + "/" + s.DocumentFile),
                        DocumentDate = s.DocumentDate,
                        DocumentOF = s.DocumentOF,
                        ApprovedBy = s.ApprovedBy,
                        ApprovedDate = s.ApprovedDate,
                        CreateBy = s.CreateBy,
                        CreateEmpId = s.CreateEmpId,
                        CreateDate = s.CreateDate,
                        Id = s.Id,
                        EmpId = s.EmpId,
                        EmpName = s.EmpName,
                        DocumentFor = s.DocumentFor,
                        ClientDetail = s.ClientDetail,
                        IsDraft = s.IsDraft,
                        QualificationTypeId = s.QualificationTypeId,
                        OtherTypeId = s.OtherTypeId,
                        AddressTypeId = s.AddressTypeId,
                        UpdateDocumentType = s.UpdateDocumentType
                    };
                    lt.Add(t);
                }
            }
            return lt;
        }
        public string InsertDocumentPD(DocumentModel obj, int UserId, string IpAddress)
        {
            try
            {
                if (obj.UpdateId == 0)//Direct Save
                {
                    #region Direct Upload
                    if (Convert.ToInt32(obj.SubSubDocumentId) == 1)//Address Detail
                    {
                        tbl_UserAddressDetail b = new tbl_UserAddressDetail();
                        b.AddressType = obj.AddressTypeId;
                        b.Address = obj.DocumentFor;
                        b.ApprovedBy = UserId;
                        b.ApproveDate = System.DateTime.Now;
                        b.EmpId = obj.EmpIdId;
                        b.CreateBy = UserId;
                        b.CreateDate = System.DateTime.Now;
                        b.IpAddress = IpAddress;
                        if (!string.IsNullOrEmpty(obj.DocumentFile))
                        {
                            b.RefDocument = obj.DocumentFile;
                        }
                        db.tbl_UserAddressDetail.Add(b);
                        db.SaveChanges();
                    }
                    else if (Convert.ToInt32(obj.SubSubDocumentId) == 2)//Bank Detail
                    {
                        tbl_UserBankDetail b = new tbl_UserBankDetail();
                        b.BankName = obj.DocumentFor;
                        b.ApprovedBy = UserId;
                        b.ApproveDate = System.DateTime.Now;
                        b.EmpId = obj.EmpIdId;
                        b.CreateBy = UserId;
                        b.CreateDate = System.DateTime.Now;
                        b.IpAddress = IpAddress;
                        if (!string.IsNullOrEmpty(obj.DocumentFile))
                        {
                            b.RefDocument = obj.DocumentFile;
                        }
                        db.tbl_UserBankDetail.Add(b);
                        db.SaveChanges();
                    }
                    else if (Convert.ToInt32(obj.SubSubDocumentId) == 4)//Education Detail
                    {
                        tbl_EducationDetail Insert = new tbl_EducationDetail();
                        Insert.EducationType = db.tbl_QualificationMaster.Where(x => x.QId == obj.QualificationTypeId).Select(x => x.EducationTypeId).FirstOrDefault();
                        Insert.Qualification = obj.QualificationTypeId;
                        Insert.Stream = obj.DocumentFor;//check
                        Insert.Marks = null;
                        Insert.PassingYear = null;
                        if (!string.IsNullOrEmpty(obj.DocumentFile))
                        {
                            Insert.Document = obj.DocumentFile;
                        }
                        Insert.InstituteName = null;
                        Insert.CreateBy = UserId;
                        Insert.CreateDate = System.DateTime.Now;
                        Insert.IpAddress = IpAddress;
                        Insert.EmpId = obj.EmpIdId;
                        Insert.FullMarks = null;
                        db.tbl_EducationDetail.Add(Insert);
                        db.SaveChanges();
                    }
                    else if (Convert.ToInt32(obj.SubSubDocumentId) == 3)//Other Detail
                    {
                        tbl_UserOtherDetail b = new tbl_UserOtherDetail();
                        b.DetailTypeId = obj.OtherTypeId;
                        b.DetailType = obj.DocumentFor;
                        b.ContactName = null;
                        b.ApprovedBy = UserId;
                        b.ApproveDate = System.DateTime.Now;
                        b.EmpId = obj.EmpIdId;
                        b.CreateBy = UserId;
                        b.CreateDate = System.DateTime.Now;
                        b.IpAddress = IpAddress;
                        if (!string.IsNullOrEmpty(obj.DocumentFile))
                        {
                            b.RefDocument = obj.DocumentFile;
                        }
                        db.tbl_UserOtherDetail.Add(b);
                        db.SaveChanges();
                    }
                    else
                    {
                        tbl_DocumentDetail s = new tbl_DocumentDetail();
                        s.DocumentId = obj.DocumentId;
                        s.SubDocumentId = obj.SubDocumentId;
                        s.SubSubDocumentId = obj.SubSubDocumentId;
                        s.EmpId = Convert.ToInt32(obj.EmpIdId);
                        s.DocumentFor = obj.DocumentFor;
                        s.DocumentFile = obj.DocumentFile;
                        s.DocumentDate = System.DateTime.Now;
                        s.CreateBy = UserId;
                        s.CreateDate = System.DateTime.Now;
                        if (UserId == obj.EmpIdId || UserId == obj.VEmpIdId)
                        {
                            s.ApprovedBy = 0;
                        }
                        else
                        {
                            s.ApprovedBy = UserId;
                            s.ApprovedDate = System.DateTime.Now;
                        }
                        s.CompanyId = obj.CompanyId;
                        s.IpAddress = IpAddress;
                        s.IsDraft = 0;
                        db.tbl_DocumentDetail.Add(s);
                        db.SaveChanges();
                    }
                    #endregion
                    return "Document Uploaded successfully.";
                }
                else if (obj.UpdateId == -1)
                {
                    tbl_DocumentDetail s = new tbl_DocumentDetail();
                    s.DocumentId = obj.DocumentId;
                    s.SubDocumentId = obj.SubDocumentId;
                    s.SubSubDocumentId = obj.SubSubDocumentId;
                    s.EmpId = Convert.ToInt32(obj.EmpIdId);
                    s.DocumentFor = obj.DocumentFor;
                    s.DocumentFile = obj.DocumentFile;
                    s.DocumentDate = System.DateTime.Now;
                    s.CreateBy = UserId;
                    s.CreateDate = System.DateTime.Now;
                    if (UserId == obj.EmpIdId || UserId == obj.VEmpIdId)
                    {
                        s.ApprovedBy = 0;
                    }
                    else
                    {
                        s.ApprovedBy = UserId;
                        s.ApprovedDate = System.DateTime.Now;
                    }
                    s.CompanyId = obj.CompanyId;
                    s.IpAddress = IpAddress;
                    s.IsDraft = 1;
                    db.tbl_DocumentDetail.Add(s);
                    db.SaveChanges();
                    return "Document Uploaded successfully in Draft.";
                }
                else
                {
                    if (obj.UpdateDocumentType == "UpdateDraft")
                    {
                        var s = db.tbl_DocumentDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();

                        s.DocumentId = obj.DocumentId;
                        s.SubDocumentId = obj.SubDocumentId;
                        s.SubSubDocumentId = obj.SubSubDocumentId;
                        s.EmpId = Convert.ToInt32(obj.EmpIdId);
                        s.DocumentFor = obj.DocumentFor;
                        if (!string.IsNullOrEmpty(obj.DocumentFile))
                        {
                            s.DocumentFile = obj.DocumentFile;
                        }
                        s.UpdateBy = UserId;
                        s.UpdateOn = System.DateTime.Now;
                        s.ApprovedBy = UserId;
                        s.ApprovedDate = System.DateTime.Now;
                        s.CompanyId = obj.CompanyId;
                        s.IpAddress = IpAddress;
                        s.IsDraft = obj.IsDraft;
                        db.SaveChanges();
                    }
                    if (obj.UpdateDocumentType == "Upload")
                    {
                        #region Upload
                        if (Convert.ToInt32(obj.SubSubDocumentId) == 1)//Address Detail
                        {
                            var s = db.tbl_DocumentDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.DocumentFile;
                            }
                            var result = db.tbl_DocumentDetail.Remove(s);

                            tbl_UserAddressDetail b = new tbl_UserAddressDetail();
                            b.AddressType = obj.AddressTypeId;
                            b.Address = obj.DocumentFor;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserAddressDetail.Add(b);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 2)//Bank Detail
                        {
                            var s = db.tbl_DocumentDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.DocumentFile;
                            }
                            var result = db.tbl_DocumentDetail.Remove(s);

                            tbl_UserBankDetail b = new tbl_UserBankDetail();
                            b.BankName = obj.DocumentFor;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserBankDetail.Add(b);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 4)//Education Detail
                        {
                            var s = db.tbl_DocumentDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.DocumentFile;
                            }
                            var result = db.tbl_DocumentDetail.Remove(s);

                            tbl_EducationDetail Insert = new tbl_EducationDetail();
                            Insert.EducationType = db.tbl_QualificationMaster.Where(x => x.QId == obj.QualificationTypeId).Select(x => x.EducationTypeId).FirstOrDefault();
                            Insert.Qualification = obj.QualificationTypeId;
                            Insert.Stream = obj.DocumentFor;//check
                            Insert.Marks = null;
                            Insert.PassingYear = null;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                Insert.Document = obj.DocumentFile;
                            }
                            Insert.InstituteName = null;
                            Insert.CreateBy = UserId;
                            Insert.CreateDate = System.DateTime.Now;
                            Insert.IpAddress = IpAddress;
                            Insert.EmpId = obj.EmpIdId;
                            Insert.FullMarks = null;
                            db.tbl_EducationDetail.Add(Insert);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 3)//Other Detail
                        {
                            var s = db.tbl_DocumentDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.DocumentFile;
                            }
                            var result = db.tbl_DocumentDetail.Remove(s);

                            tbl_UserOtherDetail b = new tbl_UserOtherDetail();
                            b.DetailTypeId = obj.OtherTypeId;
                            b.DetailType = obj.DocumentFor;
                            b.ContactName = null;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserOtherDetail.Add(b);
                            db.SaveChanges();
                        }
                        else
                        {
                            var s = db.tbl_DocumentDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            s.DocumentId = obj.DocumentId;
                            s.SubDocumentId = obj.SubDocumentId;
                            s.SubSubDocumentId = obj.SubSubDocumentId;
                            s.EmpId = Convert.ToInt32(obj.EmpIdId);
                            s.DocumentFor = obj.DocumentFor;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                s.DocumentFile = obj.DocumentFile;
                            }
                            s.UpdateBy = UserId;
                            s.UpdateOn = System.DateTime.Now;
                            s.ApprovedBy = UserId;
                            s.ApprovedDate = System.DateTime.Now;
                            s.CompanyId = obj.CompanyId;
                            s.IpAddress = IpAddress;
                            s.IsDraft = obj.IsDraft;
                            db.SaveChanges();
                        }
                        #endregion
                    }
                    if (obj.UpdateDocumentType == "Address")
                    {
                        #region Address
                        if (Convert.ToInt32(obj.SubSubDocumentId) == 1)//Address Detail
                        {
                            var b = db.tbl_UserAddressDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            b.AddressType = obj.AddressTypeId;
                            b.Address = obj.DocumentFor;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 2)//Bank Detail
                        {
                            var s = db.tbl_UserAddressDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.RefDocument;
                            }
                            var result = db.tbl_UserAddressDetail.Remove(s);

                            tbl_UserBankDetail b = new tbl_UserBankDetail();
                            b.BankName = obj.DocumentFor;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserBankDetail.Add(b);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 4)//Education Detail
                        {
                            var s = db.tbl_UserAddressDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.RefDocument;
                            }
                            var result = db.tbl_UserAddressDetail.Remove(s);

                            tbl_EducationDetail Insert = new tbl_EducationDetail();
                            Insert.EducationType = db.tbl_QualificationMaster.Where(x => x.QId == obj.QualificationTypeId).Select(x => x.EducationTypeId).FirstOrDefault();
                            Insert.Qualification = obj.QualificationTypeId;
                            Insert.Stream = obj.DocumentFor;//check
                            Insert.Marks = null;
                            Insert.PassingYear = null;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                Insert.Document = obj.DocumentFile;
                            }
                            Insert.InstituteName = null;
                            Insert.CreateBy = UserId;
                            Insert.CreateDate = System.DateTime.Now;
                            Insert.IpAddress = IpAddress;
                            Insert.EmpId = obj.EmpIdId;
                            Insert.FullMarks = null;
                            db.tbl_EducationDetail.Add(Insert);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 3)//Other Detail
                        {
                            var s = db.tbl_UserAddressDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.RefDocument;
                            }
                            var result = db.tbl_UserAddressDetail.Remove(s);

                            tbl_UserOtherDetail b = new tbl_UserOtherDetail();
                            b.DetailTypeId = obj.OtherTypeId;
                            b.DetailType = obj.DocumentFor;
                            b.ContactName = null;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserOtherDetail.Add(b);
                            db.SaveChanges();
                        }
                        else
                        {
                            var s1 = db.tbl_UserAddressDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s1.RefDocument;
                            }
                            var result = db.tbl_UserAddressDetail.Remove(s1);

                            tbl_DocumentDetail s = new tbl_DocumentDetail();
                            s.DocumentId = obj.DocumentId;
                            s.SubDocumentId = obj.SubDocumentId;
                            s.SubSubDocumentId = obj.SubSubDocumentId;
                            s.EmpId = Convert.ToInt32(obj.EmpIdId);
                            s.DocumentFor = obj.DocumentFor;
                            s.DocumentFile = obj.DocumentFile;
                            s.DocumentDate = System.DateTime.Now;
                            s.CreateBy = UserId;
                            s.CreateDate = System.DateTime.Now;
                            if (UserId == obj.EmpIdId || UserId == obj.VEmpIdId)
                            {
                                s.ApprovedBy = 0;
                            }
                            else
                            {
                                s.ApprovedBy = UserId;
                                s.ApprovedDate = System.DateTime.Now;
                            }
                            s.CompanyId = obj.CompanyId;
                            s.IpAddress = IpAddress;
                            s.IsDraft = 0;
                            db.tbl_DocumentDetail.Add(s);
                            db.SaveChanges();
                        }
                        #endregion
                    }
                    if (obj.UpdateDocumentType == "Bank")
                    {
                        #region Bank
                        if (Convert.ToInt32(obj.SubSubDocumentId) == 1)//Address Detail
                        {
                            var s = db.tbl_UserBankDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.RefDocument;
                            }
                            var result = db.tbl_UserBankDetail.Remove(s);

                            tbl_UserAddressDetail b = new tbl_UserAddressDetail(); ;
                            b.AddressType = obj.AddressTypeId;
                            b.Address = obj.DocumentFor;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserAddressDetail.Add(b);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 2)//Bank Detail
                        {
                            var b = db.tbl_UserBankDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = b.RefDocument;
                            }
                            b.BankName = obj.DocumentFor;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 4)//Education Detail
                        {
                            var s = db.tbl_UserBankDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.RefDocument;
                            }
                            var result = db.tbl_UserBankDetail.Remove(s);

                            tbl_EducationDetail Insert = new tbl_EducationDetail();
                            Insert.EducationType = db.tbl_QualificationMaster.Where(x => x.QId == obj.QualificationTypeId).Select(x => x.EducationTypeId).FirstOrDefault();
                            Insert.Qualification = obj.QualificationTypeId;
                            Insert.Stream = obj.DocumentFor;//check
                            Insert.Marks = null;
                            Insert.PassingYear = null;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                Insert.Document = obj.DocumentFile;
                            }
                            Insert.InstituteName = null;
                            Insert.CreateBy = UserId;
                            Insert.CreateDate = System.DateTime.Now;
                            Insert.IpAddress = IpAddress;
                            Insert.EmpId = obj.EmpIdId;
                            Insert.FullMarks = null;
                            db.tbl_EducationDetail.Add(Insert);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 3)//Other Detail
                        {
                            var s = db.tbl_UserBankDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.RefDocument;
                            }
                            var result = db.tbl_UserBankDetail.Remove(s);

                            tbl_UserOtherDetail b = new tbl_UserOtherDetail();
                            b.DetailTypeId = obj.OtherTypeId;
                            b.DetailType = obj.DocumentFor;
                            b.ContactName = null;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserOtherDetail.Add(b);
                            db.SaveChanges();
                        }
                        else
                        {
                            var s1 = db.tbl_UserBankDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s1.RefDocument;
                            }
                            var result = db.tbl_UserBankDetail.Remove(s1);

                            tbl_DocumentDetail s = new tbl_DocumentDetail();
                            s.DocumentId = obj.DocumentId;
                            s.SubDocumentId = obj.SubDocumentId;
                            s.SubSubDocumentId = obj.SubSubDocumentId;
                            s.EmpId = Convert.ToInt32(obj.EmpIdId);
                            s.DocumentFor = obj.DocumentFor;
                            s.DocumentFile = obj.DocumentFile;
                            s.DocumentDate = System.DateTime.Now;
                            s.CreateBy = UserId;
                            s.CreateDate = System.DateTime.Now;
                            if (UserId == obj.EmpIdId || UserId == obj.VEmpIdId)
                            {
                                s.ApprovedBy = 0;
                            }
                            else
                            {
                                s.ApprovedBy = UserId;
                                s.ApprovedDate = System.DateTime.Now;
                            }
                            s.CompanyId = obj.CompanyId;
                            s.IpAddress = IpAddress;
                            s.IsDraft = 0;
                            db.tbl_DocumentDetail.Add(s);
                            db.SaveChanges();
                        }
                        #endregion
                    }
                    if (obj.UpdateDocumentType == "Other")
                    {
                        #region Other
                        if (Convert.ToInt32(obj.SubSubDocumentId) == 1)//Address Detail
                        {
                            var s = db.tbl_UserOtherDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.RefDocument;
                            }
                            var result = db.tbl_UserOtherDetail.Remove(s);

                            tbl_UserAddressDetail b = new tbl_UserAddressDetail();
                            b.AddressType = obj.AddressTypeId;
                            b.Address = obj.DocumentFor;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserAddressDetail.Add(b);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 2)//Bank Detail
                        {
                            var s = db.tbl_UserOtherDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.RefDocument;
                            }
                            var result = db.tbl_UserOtherDetail.Remove(s);

                            tbl_UserBankDetail b = new tbl_UserBankDetail();
                            b.BankName = obj.DocumentFor;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserBankDetail.Add(b);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 4)//Education Detail
                        {
                            var s = db.tbl_UserOtherDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.RefDocument;
                            }
                            var result = db.tbl_UserOtherDetail.Remove(s);

                            tbl_EducationDetail Insert = new tbl_EducationDetail();
                            Insert.EducationType = db.tbl_QualificationMaster.Where(x => x.QId == obj.QualificationTypeId).Select(x => x.EducationTypeId).FirstOrDefault();
                            Insert.Qualification = obj.QualificationTypeId;
                            Insert.Stream = obj.DocumentFor;//check
                            Insert.Marks = null;
                            Insert.PassingYear = null;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                Insert.Document = obj.DocumentFile;
                            }
                            Insert.InstituteName = null;
                            Insert.CreateBy = UserId;
                            Insert.CreateDate = System.DateTime.Now;
                            Insert.IpAddress = IpAddress;
                            Insert.EmpId = obj.EmpIdId;
                            Insert.FullMarks = null;
                            db.tbl_EducationDetail.Add(Insert);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 3)//Other Detail
                        {
                            var b = db.tbl_UserOtherDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            b.DetailTypeId = obj.OtherTypeId;
                            b.DetailType = obj.DocumentFor;
                            b.ContactName = null;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.SaveChanges();
                        }
                        else
                        {
                            var s1 = db.tbl_UserOtherDetail.Where(x => x.Id == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s1.RefDocument;
                            }
                            var result = db.tbl_UserOtherDetail.Remove(s1);

                            tbl_DocumentDetail s = new tbl_DocumentDetail();
                            s.DocumentId = obj.DocumentId;
                            s.SubDocumentId = obj.SubDocumentId;
                            s.SubSubDocumentId = obj.SubSubDocumentId;
                            s.EmpId = Convert.ToInt32(obj.EmpIdId);
                            s.DocumentFor = obj.DocumentFor;
                            s.DocumentFile = obj.DocumentFile;
                            s.DocumentDate = System.DateTime.Now;
                            s.CreateBy = UserId;
                            s.CreateDate = System.DateTime.Now;
                            if (UserId == obj.EmpIdId || UserId == obj.VEmpIdId)
                            {
                                s.ApprovedBy = 0;
                            }
                            else
                            {
                                s.ApprovedBy = UserId;
                                s.ApprovedDate = System.DateTime.Now;
                            }
                            s.CompanyId = obj.CompanyId;
                            s.IpAddress = IpAddress;
                            s.IsDraft = 0;
                            db.tbl_DocumentDetail.Add(s);
                            db.SaveChanges();
                        }
                        #endregion
                    }
                    if (obj.UpdateDocumentType == "Education")
                    {
                        #region Education
                        if (Convert.ToInt32(obj.SubSubDocumentId) == 1)//Address Detail
                        {
                            var s = db.tbl_EducationDetail.Where(x => x.EDId == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.Document;
                            }
                            var result = db.tbl_EducationDetail.Remove(s);

                            tbl_UserAddressDetail b = new tbl_UserAddressDetail();
                            b.AddressType = obj.AddressTypeId;
                            b.Address = obj.DocumentFor;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserAddressDetail.Add(b);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 2)//Bank Detail
                        {
                            var s = db.tbl_EducationDetail.Where(x => x.EDId == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.Document;
                            }
                            var result = db.tbl_EducationDetail.Remove(s);

                            tbl_UserBankDetail b = new tbl_UserBankDetail();
                            b.BankName = obj.DocumentFor;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserBankDetail.Add(b);
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 4)//Education Detail
                        {
                            var Insert = db.tbl_EducationDetail.Where(x => x.EDId == obj.UpdateId).FirstOrDefault();
                            Insert.EducationType = db.tbl_QualificationMaster.Where(x => x.QId == obj.QualificationTypeId).Select(x => x.EducationTypeId).FirstOrDefault();
                            Insert.Qualification = obj.QualificationTypeId;
                            Insert.Stream = obj.DocumentFor;//check
                            Insert.Marks = null;
                            Insert.PassingYear = null;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                Insert.Document = obj.DocumentFile;
                            }
                            Insert.InstituteName = null;
                            Insert.CreateBy = UserId;
                            Insert.CreateDate = System.DateTime.Now;
                            Insert.IpAddress = IpAddress;
                            Insert.EmpId = obj.EmpIdId;
                            Insert.FullMarks = null;
                            db.SaveChanges();
                        }
                        else if (Convert.ToInt32(obj.SubSubDocumentId) == 3)//Other Detail
                        {
                            var s = db.tbl_EducationDetail.Where(x => x.EDId == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s.Document;
                            }
                            var result = db.tbl_EducationDetail.Remove(s);

                            tbl_UserOtherDetail b = new tbl_UserOtherDetail();
                            b.DetailTypeId = obj.OtherTypeId;
                            b.DetailType = obj.DocumentFor;
                            b.ContactName = null;
                            b.ApprovedBy = UserId;
                            b.ApproveDate = System.DateTime.Now;
                            b.EmpId = obj.EmpIdId;
                            b.CreateBy = UserId;
                            b.CreateDate = System.DateTime.Now;
                            b.IpAddress = IpAddress;
                            if (!string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                b.RefDocument = obj.DocumentFile;
                            }
                            db.tbl_UserOtherDetail.Add(b);
                            db.SaveChanges();
                        }
                        else
                        {
                            var s1 = db.tbl_EducationDetail.Where(x => x.EDId == obj.UpdateId).FirstOrDefault();
                            if (string.IsNullOrEmpty(obj.DocumentFile))
                            {
                                obj.DocumentFile = s1.Document;
                            }
                            var result = db.tbl_EducationDetail.Remove(s1);

                            tbl_DocumentDetail s = new tbl_DocumentDetail();
                            s.DocumentId = obj.DocumentId;
                            s.SubDocumentId = obj.SubDocumentId;
                            s.SubSubDocumentId = obj.SubSubDocumentId;
                            s.EmpId = Convert.ToInt32(obj.EmpIdId);
                            s.DocumentFor = obj.DocumentFor;
                            s.DocumentFile = obj.DocumentFile;
                            s.DocumentDate = System.DateTime.Now;
                            s.CreateBy = UserId;
                            s.CreateDate = System.DateTime.Now;
                            if (UserId == obj.EmpIdId || UserId == obj.VEmpIdId)
                            {
                                s.ApprovedBy = 0;
                            }
                            else
                            {
                                s.ApprovedBy = UserId;
                                s.ApprovedDate = System.DateTime.Now;
                            }
                            s.CompanyId = obj.CompanyId;
                            s.IpAddress = IpAddress;
                            s.IsDraft = 0;
                            db.tbl_DocumentDetail.Add(s);
                            db.SaveChanges();
                        }
                        #endregion
                    }
                    return "Document Uploaded successfully.";
                }
            }
            catch
            {
                return "Issue on Uploading Document.";
            }
        }
        public string AddModule(string ModuleName, int CreateBy, string IpAddress)
        {

            var C = db.tbl_ModuleMaster.Where(x => x.ModuleName == ModuleName).FirstOrDefault();
            if (C == null)
            {
                tbl_ModuleMaster In = new tbl_ModuleMaster();
                In.ModuleName = ModuleName;
                In.IsActive = 1;
                In.CreateBy = CreateBy;
                In.CreateDate = DateTime.Now;
                In.IpAddress = IpAddress;
                db.tbl_ModuleMaster.Add(In);
                db.SaveChanges();
                result = "Module Addedd Successfully";
            }
            else
            {
                result = "Module alredy exist";
            }
            return result;
        }
        public string UpdateModule(int ModuleId, string ModuleName, int CreateBy)
        {
            var CheckModule = db.tbl_ModuleMaster.Where(x => x.ModuleName == ModuleName && x.ModuleId != ModuleId).FirstOrDefault();
            if (CheckModule == null)
            {
                var UpdateModule = db.tbl_ModuleMaster.Where(x => x.ModuleId == ModuleId).FirstOrDefault();
                UpdateModule.ModuleName = ModuleName;
                UpdateModule.UpdateBy = CreateBy;
                UpdateModule.UpdateDate = DateTime.Now;
                db.Entry(UpdateModule).State = EntityState.Modified;
                db.SaveChanges();
                result = "Module Name Updated Successfully";
            }
            else
            {
                result = "Module Name Already Exist";
            }
            return result;
        }
        public List<SelectListItem> GetModuleDD()
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_ModuleMaster.OrderBy(x => x.ModuleName)
                       select new SelectListItem
                       {
                           Value = s.ModuleId.ToString(),
                           Text = s.ModuleName,
                       }).ToList();
            return EmpList;
        }

        public List<SelectListItem> GetSubModuleDD(int ModuleId)
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_SubModuleMaster.Where(x => x.ModuleId == ModuleId).OrderBy(x => x.SubModuleName)
                       select new SelectListItem
                       {
                           Value = s.SubModuleId.ToString(),
                           Text = s.SubModuleName,
                       }).ToList();
            return EmpList;
        }
        public List<SelectListItem> GetActiveEmployee(int? EmpId)
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName)
                       select new SelectListItem
                       {
                           Value = s.EmpId.ToString(),
                           Text = s.EmpName,
                           Selected = s.EmpId == EmpId ? true : false,
                       }).ToList();
            return EmpList;
        }
        public List<SelectListItem> GetAllEmployee(int? EmpId)
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_UserDetail.OrderBy(x => x.EmpName)
                       select new SelectListItem
                       {
                           Value = s.EmpId.ToString(),
                           Text = s.EmpName,
                           Selected = s.EmpId == EmpId ? true : false,
                       }).ToList();
            return EmpList;

            //List<SelectListItem> list = new List<SelectListItem>();
            //Dictionary<int, SelectListGroup> groups = new Dictionary<int, SelectListGroup>();
            //var region = (from s in db.tbl_UserDetail.OrderBy(x => x.EmpName)
            //              select new
            //              {
            //                  EmpId = s.EmpId,
            //                  EmpName = s.EmpName,
            //                  Selected = s.EmpId == EmpId ? true : false,
            //                  RegionId = s.InJob == 1 ? "Active Employee" : "Close Employee"
            //              }).ToList();
            //foreach (var item in region)
            //{
            //    groups.Add(item.EmpId, new SelectListGroup() { Name = item.RegionId });
            //}
            //var city = db.tbl_UserDetail.ToList();
            //foreach (var item in city)
            //{
            //    list.Add(new SelectListItem() { Text = item.EmpName, Value = item.EmpId.ToString(), Selected = item.EmpId == EmpId ? true : false, Group = groups[item.EmpId] });
            //}
            //return list;
        }
        public List<SelectListItem> GetActiveEmployeeWithSupport(int EmpId)
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            SelectListItem obj = new SelectListItem();
            obj.Value = "-1";
            obj.Text = "Support Team";
            obj.Selected = -1 == EmpId ? true : false;
            EmpList.Add(obj);
            var EmpList1 = (from s in db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName)
                            select new SelectListItem
                            {
                                Value = s.EmpId.ToString(),
                                Text = s.EmpName,
                                Selected = s.EmpId == EmpId ? true : false,
                            }).ToList();
            EmpList.AddRange(EmpList1);
            return EmpList;
        }
        public List<SelectListItem> GetMyTeamEmployee(int? RMId, int? EmpId)
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_UserDetail.Where(x => x.InJob == 1 && x.ReportingManager == RMId).OrderBy(x => x.EmpName)
                       select new SelectListItem
                       {
                           Value = s.EmpId.ToString(),
                           Text = s.EmpName,
                           Selected = s.EmpId == EmpId ? true : false,
                       }).ToList();
            return EmpList;
        }
        public List<TaskStatusCount> GetTaskStatusCountList()
        {
            var TaskList = db.Database.SqlQuery<TaskStatusCount>("SP_GetTaskDetail_YTS_IP_PFT_Count").ToList();
            return TaskList;
        }
        public string AddSubModule(int ModuleId, string SubModuleName, int CreateBy, string IpAddress)
        {
            var C = db.tbl_SubModuleMaster.Where(x => x.SubModuleName == SubModuleName && x.ModuleId == ModuleId).FirstOrDefault();
            if (C == null)
            {
                tbl_SubModuleMaster In = new tbl_SubModuleMaster();
                In.ModuleId = ModuleId;
                In.SubModuleName = SubModuleName;
                In.IsActive = 1;
                In.CreateBy = CreateBy;
                In.CreateDate = DateTime.Now;
                In.IpAddress = IpAddress;
                db.tbl_SubModuleMaster.Add(In);
                db.SaveChanges();
                result = "Sub Module Added Successfully";
            }
            else
            {
                result = "Sub Module Alredy Exist";
            }
            return result;
        }
        public string UpdateSubModule(int SubModuleId, int ModuleId, string SubModuleName, int CreateBy)
        {
            var CheckSubModule = db.tbl_SubModuleMaster.Where(x => x.SubModuleName == SubModuleName && x.ModuleId == ModuleId && x.SubModuleId != SubModuleId).FirstOrDefault();
            if (CheckSubModule == null)
            {
                var UpdateSubModule = db.tbl_SubModuleMaster.Where(x => x.SubModuleId == SubModuleId).FirstOrDefault();
                UpdateSubModule.SubModuleName = SubModuleName;
                UpdateSubModule.UpdateBy = CreateBy;
                UpdateSubModule.UpdateDate = DateTime.Now;
                db.Entry(UpdateSubModule).State = EntityState.Modified;
                db.SaveChanges();
                result = "Sub Module Name Updated Successfully";
            }
            else
            {
                result = "Sub Module Name Already Exist";
            }
            return result;
        }
        public TaskDropDownMasterModel GetDropDownMasterList(int ModuleId, int SubModuleId)
        {
            var List = db.Sp_GetTaskDropDownList(ModuleId, SubModuleId).ToList();
            var pl = db.tbl_PageNameMaster.ToList();
            TaskDropDownMasterModel obj = new TaskDropDownMasterModel();
            obj.TaskDropDownDataList = (from s in List.ToList()
                                        join p in pl.ToList() on s.PageNameId equals p.PageId
                                        select new TaskDropDownData
                                        {
                                            ModuleId = s.ModuleId,
                                            ModuleName = s.ModuleName,
                                            ModuelStatus = s.ModuleStatus == 1 ? "Active" : "Disable",
                                            SubModuleId = s.SubModuleId,
                                            SubModuleName = s.SubModuleName,
                                            SubModuleStatus = s.SubModuleStatus == 1 ? "Active" : "Disable",
                                            PageNameId = s.PageNameId,
                                            PageName = s.PageName,
                                            PageNameStatus = s.PageNameStatus == 1 ? "Active" : "Disable",
                                            NoOfDD = s.NoOfDropDown,
                                            NoOfTextbox = s.NoOfTextbox,
                                            NoOfFileUpload = s.NoOfFileUpload,
                                            NoofReadioButton = s.NoOfRadioButton,
                                            NoofCheckBox = s.NoOfCheckBox,
                                            OtherNote = s.OtherNote,
                                            ActionBtn = s.NoOfActionButton,
                                            Popup = p.Popup,
                                            Flag = s.Flag,
                                            Flag_Name = s.Flag_Name,
                                            PageFile = p.PageFile == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile,
                                        }).ToList();
            return obj;
        }
        public string CreateDropDownMaster(int? ModuleId, int? SubModuleId, string PageName, int? DDCount, int? TextBoxCount, int? FileUploadCount, int? RadioBtnCount, int? CheckBoxCount, int? ActuionBtnCount, string OtherNote, int PageStatusId, int CreateBy, string Ip, int? popup, string FileName, int Flag)
        {
            var CheckPageName = db.tbl_PageNameMaster.Where(x => x.SubModuleId == SubModuleId && x.PageName == PageName).FirstOrDefault();
            if (CheckPageName == null)
            {
                int Status = PageStatusId == 2 ? 0 : PageStatusId;
                tbl_PageNameMaster objPageName = new tbl_PageNameMaster();
                objPageName.SubModuleId = SubModuleId;
                objPageName.PageName = PageName;
                objPageName.IsActive = Status;
                objPageName.CreateBy = CreateBy;
                objPageName.CreateDate = DateTime.Now;
                objPageName.IpAddress = Ip;
                objPageName.NoOfDropDown = DDCount;
                objPageName.NoOfTextbox = TextBoxCount;
                objPageName.NoOfFileUpload = FileUploadCount;
                objPageName.NoOfRadioButton = RadioBtnCount;
                objPageName.NoOfCheckBox = CheckBoxCount;
                objPageName.NoOfActionButton = ActuionBtnCount;
                objPageName.OtherNote = OtherNote;
                objPageName.Popup = popup;
                objPageName.PageFile = FileName;
                objPageName.Flag = Flag;
                db.tbl_PageNameMaster.Add(objPageName);
                db.SaveChanges();
                result = "Page Name Save Successfully";
            }
            else
            {
                result = "Page Name Already Exist";
            }
            return result;
        }
        public string UpdatePageStatus(int PageStatusId, int PageNameId)
        {
            var u = db.tbl_PageNameMaster.Where(x => x.PageId == PageNameId).FirstOrDefault();
            u.IsActive = PageStatusId;
            db.Entry(u).State = EntityState.Modified;
            db.SaveChanges();
            result = "Page Name Status Updated Successfully";
            return result;
        }
        public string UpdateDropDownMaster(int PageNameId, int ModuleId, int? SubModuleId, string PageName, int? DDCount, int? TextBoxCount, int? FileUploadCount,
            int? RadioBtnCount, int? CheckBoxCount, int? ActuionBtnCount, string OtherNote, int PageStatus, int CreateBy, string Ip, int? popup, string FileName)
        {
            var CheckPageName = db.tbl_PageNameMaster.Where(x => x.SubModuleId == SubModuleId && x.PageName == PageName && x.PageId != PageNameId).FirstOrDefault();
            if (CheckPageName == null)
            {
                var u = db.tbl_PageNameMaster.Where(x => x.PageId == PageNameId).FirstOrDefault();
                tbl_PageNameMasterHistory h = new tbl_PageNameMasterHistory();

                h.PageName = u.PageName;
                h.UpdateBy = u.UpdateBy;
                h.UpdateDate = u.UpdateDate;
                h.NoOfDropDown = u.NoOfDropDown;
                h.NoOfTextbox = u.NoOfTextbox;
                h.NoOfFileUpload = u.NoOfFileUpload;
                h.NoOfRadioButton = u.NoOfRadioButton;
                h.NoOfCheckBox = u.NoOfCheckBox;
                h.OtherNote = u.OtherNote;
                h.Popup = u.Popup;
                h.PageFile = u.PageFile;
                h.PageId = u.PageId;
                h.SubModuleId = u.SubModuleId;
                h.CreateBy = u.CreateBy;
                h.CreateDate = u.CreateDate;
                h.IpAddress = u.IpAddress;
                h.IsActive = u.IsActive;
                h.NoOfActionButton = u.NoOfActionButton;
                h.HCreateBy = CreateBy;
                h.HCreateDate = System.DateTime.Now;
                h.HIpAddress = Ip;
                db.tbl_PageNameMasterHistory.Add(h);

                u.PageName = PageName;
                u.UpdateBy = CreateBy;
                u.UpdateDate = DateTime.Now;
                u.NoOfDropDown = DDCount;
                u.NoOfTextbox = TextBoxCount;
                u.NoOfFileUpload = FileUploadCount;
                u.NoOfRadioButton = RadioBtnCount;
                u.NoOfCheckBox = CheckBoxCount;
                u.OtherNote = OtherNote;
                u.NoOfActionButton = ActuionBtnCount;
                u.Popup = popup;
                if (!string.IsNullOrEmpty(FileName))
                    u.PageFile = FileName;
                db.Entry(u).State = EntityState.Modified;
                db.SaveChanges();
                result = "Page Name Updated Successfully";
            }
            else
            {
                result = "Page Name Already Exist";
            }
            return result;
        }
        //public List<SelectListItem> GetPageName(int SubModuleId)
        //{
        //    List<SelectListItem> EmpList = new List<SelectListItem>();
        //    EmpList = (from s in db.tbl_PageNameMaster.Where(x => x.SubModuleId == SubModuleId).OrderBy(x => x.PageName)
        //               select new SelectListItem
        //               {
        //                   Value = s.PageId.ToString(),
        //                   Text = s.PageName,
        //               }).ToList();
        //    return EmpList;
        //}
        public List<SelectListItem> GetPageName(int SubModuleId)
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_PageNameMaster.Where(x => x.SubModuleId == SubModuleId && x.Flag == 1).OrderBy(x => x.PageName)
                       select new SelectListItem
                       {
                           Value = s.PageId.ToString(),
                           Text = s.PageName,
                       }).ToList();
            return EmpList;
        }

        public string UpdatePagePendancy(int Flag, int PageNameId)
        {
            if (Flag == 2)
            {
                var u = db.tbl_PageNameMaster.Where(x => x.PageId == PageNameId).FirstOrDefault();
                db.tbl_PageNameMaster.Remove(u);
                db.SaveChanges();
                result = "Page Name Rejected Successfully";
            }
            else
            {
                var u = db.tbl_PageNameMaster.Where(x => x.PageId == PageNameId).FirstOrDefault();
                u.Flag = Flag;
                db.SaveChanges();
                result = "Page Name Approve Successfully";
            }
            return result;
        }


        //Create abhishek
        public TaskModel GetTaskListWithDateTemp(string SearchDate, string SearchDate1, int Status, int? EmpId)
        {
            TaskModel obj = new TaskModel();
            DateTime? Dt = null;
            DateTime? Dt1 = null;
            if (!string.IsNullOrEmpty(SearchDate))
            {
                if (SearchDate != "dd/mm/yyyy")
                {
                    Dt = Convert.ToDateTime(SearchDate, culture);
                    if (SearchDate1 != "dd/mm/yyyy")
                    {
                        Dt1 = Convert.ToDateTime(SearchDate1, culture);
                    }
                    else
                    {
                        Dt1 = Convert.ToDateTime(SearchDate, culture);
                    }
                }
            }
            obj.StatusId = Status;
            var parameter = new object[] { Dt, Dt1, Status, EmpId };
            var List = db.Database.SqlQuery<Sp_GetListOfTask_Result>("Sp_GetListOfTask_DateWise {0},{1},{2},{3}", parameter).ToList();
            //var List = db.Sp_GetListOfTask(Dt, Status, EmpId).ToList();

            obj.TaskDataList = (from s in List
                                    // join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                select new TaskData
                                {
                                    TaskId = s.WorkId,
                                    WorkDate = s.WorkDate,
                                    EmpName = s.EmpName,
                                    ModuleName = s.ModuleName,
                                    SubModuleName = s.SubModuleName,
                                    Description = s.DescriptionOfWork,// + " (Task Id-" + s.WorkId + ")",
                                    StartDate = s.DateofStart,
                                    ExpectedTime = s.ExpectedTime,
                                    LastComment = s.LatestComment,
                                    Status = (SharedDropDown.GetDailyWorkStaus().Where(x => x.Value == s.Status.ToString())).Select(x => x.Text).FirstOrDefault(),
                                    StatusId = s.Status,
                                    EmpId = s.EmpId,
                                    IsLive = s.IsLive,
                                    IsTested = s.IsTested,
                                    DateOfTesting = s.DateOfTesting,
                                    DateOfLive = s.LiveDate,
                                    ActualTimeSpent = s.ActualTimeSpent,
                                    CompletionDate = s.CompletionDate,
                                    IsItWillbeLive = s.IsItWillbeLive,
                                    LastVersion = s.VersionNo,
                                    VersionUploadOn = s.VersionUploadDate,
                                    TaskRejectDate = s.TaskRejectDate,
                                    PageNameId = s.PageNameId,
                                    PageName = s.PageName,
                                    PageNameDes = s.PageNameDec,
                                    // PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                    RevisedCompletionDate = s.RevisedCompletionDate,
                                    IsMonthlyReport = s.IsMonthlyReport,
                                    DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.WorkId)
                                                     select new DocumentList
                                                     {
                                                         DocId = q.DocumentId,
                                                         DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                     }).ToList(),
                                }).ToList();
            return obj;
        }


        //Create Abhishek
        public string InsertTaskTemp(int PageNameId, int EmpId, int ModuleId, int SubModuleId, string ExpectedTime, string WorkDescription, string IpAddress, int CreateBy, string PageNameDes, string Date)
        {
            tbl_DailyWorkData In = new tbl_DailyWorkData();
            //var CheckPage = db.tbl_PageNameMaster.Where(x => x.PageId == PageNameId).FirstOrDefault();
            //if (CheckPage.IsActive != 1)
            //{
            //    result = "Alert : You can not add task under " + CheckPage.PageName + " Page Name, Its Disable";
            //    return result;
            //}
            In.EmpId = EmpId;
            In.ModuleId = ModuleId;
            // In.SubModuleId = SubModuleId;
            In.SubModuleId = 0;
            // In.DateOfWork = System.DateTime.Now;
            In.DateOfWork = Convert.ToDateTime(Date , culture);
            In.Status = 1;
            In.ExpectedTimeInMinute = ExpectedTime;
            In.Description = WorkDescription;
            In.CreateDate = DateTime.Now;
            In.CreateBy = CreateBy;
            In.IpAddress = IpAddress;
            In.PageNameId = 0;
            In.PagenameDec = PageNameDes;
            db.tbl_DailyWorkData.Add(In);
            db.SaveChanges();
            result = "Task Added Successfully";
            return result;
        }

        public string UpdateTaskTemp(int WorkId, int PageNameId, int EmpId, int ModuleId, int SubModuleId, string ExpectedTime, string WorkDescription, string IpAddress, int CreateBy, string PageNameDes)
        {
            var In = db.tbl_DailyWorkData.Where(x => x.WorkId == WorkId).FirstOrDefault();
            tbl_DailyWorkDataHistory his = new tbl_DailyWorkDataHistory();
            his.WorkId = In.WorkId;
            his.EmpId = In.EmpId;
            his.ModuleId = In.ModuleId;
            his.SubModuleId = In.SubModuleId;
            his.Description = In.Description;
            his.DateOfWork = In.DateOfWork;
            his.Status = In.Status;
            his.ExpectedTimeInMinute = In.ExpectedTimeInMinute;
            his.CreateDate = In.CreateDate;
            his.CreateBy = In.CreateBy;
            his.UpdateBy = In.UpdateBy;
            his.UpdateDate = In.UpdateDate;
            his.IpAddress = In.IpAddress;
            his.DateOfStart = In.DateOfStart;
            his.ActualTimeSpent = In.ActualTimeSpent;
            his.CompletionDate = In.CompletionDate;
            his.IsTested = In.IsTested;
            his.DateOfTesting = In.DateOfTesting;
            his.IsLive = In.IsLive;
            his.DateOfLive = In.DateOfLive;
            his.IsAcceptedByRM = In.IsAcceptedByRM;
            his.AcceptDate = In.AcceptDate;
            his.UnassignTaskId = In.UnassignTaskId;
            his.IsLavel1Review = In.IsLavel1Review;
            his.IsLavel2Review = In.IsLavel2Review;
            his.IsItWillbeLive = In.IsItWillbeLive;
            his.VersionNo = In.VersionNo;
            his.Lavel1ReviewDate = In.Lavel1ReviewDate;
            his.Lavel2ReviewDate = In.Lavel2ReviewDate;
            his.RevisedCompletionDate = In.RevisedCompletionDate;
            his.PageNameId = In.PageNameId;
            his.ProposedDateForLive = In.ProposedDateForLive;
            his.ActualTimeUpdateComment = In.ActualTimeUpdateComment;
            his.ActualCompletionDate = In.ActualCompletionDate;

            var CheckPage = db.tbl_PageNameMaster.Where(x => x.PageId == PageNameId).FirstOrDefault();
            //if (CheckPage.IsActive != 1)
            //{
            //    result = "Alert : You can not add task under " + CheckPage.PageName + " Page Name, Its Disable";
            //    return result;
            //}


            In.EmpId = EmpId;
            In.ModuleId = ModuleId;
            In.SubModuleId = SubModuleId;
            In.ExpectedTimeInMinute = ExpectedTime;
            In.Description = WorkDescription;
            In.UpdateDate = DateTime.Now;
            In.UpdateBy = CreateBy;
            In.IpAddress = IpAddress;
            In.PageNameId = PageNameId;
            In.PagenameDec = PageNameDes;

            db.tbl_DailyWorkDataHistory.Add(his);
            db.SaveChanges();
            result = "Task Updated Successfully";
            return result;
        }



        public TaskModel GetTaskListWithDate(string SearchDate, string SearchDate1, int Status, int? EmpId)
        {
            TaskModel obj = new TaskModel();
            DateTime? Dt = null;
            DateTime? Dt1 = null;
            if (!string.IsNullOrEmpty(SearchDate))
            {
                if (SearchDate != "dd/mm/yyyy")
                {
                    Dt = Convert.ToDateTime(SearchDate, culture);
                    if (SearchDate1 != "dd/mm/yyyy")
                    {
                        Dt1 = Convert.ToDateTime(SearchDate1, culture);
                    }
                    else
                    {
                        Dt1 = Convert.ToDateTime(SearchDate, culture);
                    }
                }
            }
            obj.StatusId = Status;
            var parameter = new object[] { Dt, Dt1, Status, EmpId };
            var List = db.Database.SqlQuery<Sp_GetListOfTask_Result>("Sp_GetListOfTask_DateWise {0},{1},{2},{3}", parameter).ToList();
            //var List = db.Sp_GetListOfTask(Dt, Status, EmpId).ToList();

            obj.TaskDataList = (from s in List
                                join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                select new TaskData
                                {
                                    TaskId = s.WorkId,
                                    WorkDate = s.WorkDate,
                                    EmpName = s.EmpName,
                                    ModuleName = s.ModuleName,
                                    SubModuleName = s.SubModuleName,
                                    Description = s.DescriptionOfWork,// + " (Task Id-" + s.WorkId + ")",
                                    StartDate = s.DateofStart,
                                    ExpectedTime = s.ExpectedTime,
                                    LastComment = s.LatestComment,
                                    Status = (SharedDropDown.GetDailyWorkStaus().Where(x => x.Value == s.Status.ToString())).Select(x => x.Text).FirstOrDefault(),
                                    StatusId = s.Status,
                                    EmpId = s.EmpId,
                                    IsLive = s.IsLive,
                                    IsTested = s.IsTested,
                                    DateOfTesting = s.DateOfTesting,
                                    DateOfLive = s.LiveDate,
                                    ActualTimeSpent = s.ActualTimeSpent,
                                    CompletionDate = s.CompletionDate,
                                    IsItWillbeLive = s.IsItWillbeLive,
                                    LastVersion = s.VersionNo,
                                    VersionUploadOn = s.VersionUploadDate,
                                    TaskRejectDate = s.TaskRejectDate,
                                    PageNameId = s.PageNameId,
                                    PageName = s.PageName,
                                    PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                    RevisedCompletionDate = s.RevisedCompletionDate,
                                    IsMonthlyReport=s.IsMonthlyReport,
                                    DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.WorkId)
                                                     select new DocumentList
                                                     {
                                                         DocId = q.DocumentId,
                                                         DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                     }).ToList(),
                                }).ToList();
            return obj;
        }
        public TaskModel GetTaskForDelete(int EmpId, int TaskId)
        {
            TaskModel obj = new TaskModel();

            var parameter = new object[] { EmpId, TaskId };
            var List = db.Database.SqlQuery<Sp_GetListOfTask_Result>("Sp_GetListOfTaskDelete {0},{1}", parameter).ToList();
            //var List = db.Sp_GetListOfTask(Dt, Status, EmpId).ToList();
            obj.TaskId = TaskId;
            obj.TaskDataList = (from s in List
                                join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                select new TaskData
                                {
                                    TaskId = s.WorkId,
                                    WorkDate = s.WorkDate,
                                    EmpName = s.EmpName,
                                    ModuleName = s.ModuleName,
                                    SubModuleName = s.SubModuleName,
                                    Description = s.DescriptionOfWork,// + " (Task Id-" + s.WorkId + ")",
                                    StartDate = s.DateofStart,
                                    ExpectedTime = s.ExpectedTime,
                                    LastComment = s.LatestComment,
                                    Status = (SharedDropDown.GetDailyWorkStaus().Where(x => x.Value == s.Status.ToString())).Select(x => x.Text).FirstOrDefault(),
                                    StatusId = s.Status,
                                    EmpId = s.EmpId,
                                    IsLive = s.IsLive,
                                    IsTested = s.IsTested,
                                    DateOfTesting = s.DateOfTesting,
                                    DateOfLive = s.LiveDate,
                                    ActualTimeSpent = s.ActualTimeSpent,
                                    CompletionDate = s.CompletionDate,
                                    IsItWillbeLive = s.IsItWillbeLive,
                                    LastVersion = s.VersionNo,
                                    VersionUploadOn = s.VersionUploadDate,
                                    TaskRejectDate = s.TaskRejectDate,
                                    PageNameId = s.PageNameId,
                                    PageName = s.PageName,
                                    PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                    RevisedCompletionDate = s.RevisedCompletionDate,
                                    IsMonthlyReport = s.IsMonthlyReport,
                                    DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.WorkId)
                                                     select new DocumentList
                                                     {
                                                         DocId = q.DocumentId,
                                                         DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                     }).ToList(),
                                }).ToList();
            return obj;
        }
        public TaskModel GetTaskList(string SearchDate, int Status, int? EmpId)
        {
            TaskModel obj = new TaskModel();
            DateTime? Dt = null;
            if (!string.IsNullOrEmpty(SearchDate))
            {
                if (SearchDate != "dd/mm/yyyy")
                {
                    Dt = Convert.ToDateTime(SearchDate, culture);
                }
            }
            obj.StatusId = Status;
            var List = db.Sp_GetListOfTask(Dt, Status, EmpId).ToList();

            obj.TaskDataList = (from s in List
                                join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                select new TaskData
                                {
                                    TaskId = s.WorkId,
                                    WorkDate = s.WorkDate,
                                    EmpName = s.EmpName,
                                    ModuleName = s.ModuleName,
                                    SubModuleName = s.SubModuleName,
                                    Description = s.DescriptionOfWork,// + " (Task Id-" + s.WorkId + ")",
                                    StartDate = s.DateofStart,
                                    ExpectedTime = s.ExpectedTime,
                                    LastComment = s.LatestComment,
                                    Status = (SharedDropDown.GetDailyWorkStaus().Where(x => x.Value == s.Status.ToString())).Select(x => x.Text).FirstOrDefault(),
                                    StatusId = s.Status,
                                    EmpId = s.EmpId,
                                    IsLive = s.IsLive,
                                    IsTested = s.IsTested,
                                    DateOfTesting = s.DateOfTesting,
                                    DateOfLive = s.LiveDate,
                                    ActualTimeSpent = s.ActualTimeSpent,
                                    CompletionDate = s.CompletionDate,
                                    IsItWillbeLive = s.IsItWillbeLive,
                                    LastVersion = s.VersionNo,
                                    VersionUploadOn = s.VersionUploadDate,
                                    TaskRejectDate = s.TaskRejectDate,
                                    PageNameId = s.PageNameId,
                                    PageName = s.PageName,
                                    PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                    RevisedCompletionDate = s.RevisedCompletionDate,
                                    DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.WorkId)
                                                     select new DocumentList
                                                     {
                                                         DocId = q.DocumentId,
                                                         DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                     }).ToList(),
                                }).ToList();
            return obj;
        }

        public string InsertTask(int PageNameId, int EmpId, int ModuleId, int SubModuleId, string ExpectedTime, string WorkDescription, string IpAddress, int CreateBy)
        {
            tbl_DailyWorkData In = new tbl_DailyWorkData();
            var CheckPage = db.tbl_PageNameMaster.Where(x => x.PageId == PageNameId).FirstOrDefault();
            if (CheckPage.IsActive != 1)
            {
                result = "Alert : You can not add task under " + CheckPage.PageName + " Page Name, Its Disable";
                return result;
            }
            In.EmpId = EmpId;
            In.ModuleId = ModuleId;
            In.SubModuleId = SubModuleId;
            In.DateOfWork = System.DateTime.Now;
            In.Status = 1;
            In.ExpectedTimeInMinute = ExpectedTime;
            In.Description = WorkDescription;
            In.CreateDate = DateTime.Now;
            In.CreateBy = CreateBy;
            In.IpAddress = IpAddress;
            In.PageNameId = PageNameId;
            db.tbl_DailyWorkData.Add(In);
            db.SaveChanges();
            result = "Task Added Successfully";
            return result;
        }

        public string UpdateTask(int WorkId, int PageNameId, int EmpId, int ModuleId, int SubModuleId, string ExpectedTime, string WorkDescription, string IpAddress, int CreateBy)
        {
            var In = db.tbl_DailyWorkData.Where(x => x.WorkId == WorkId).FirstOrDefault();
            tbl_DailyWorkDataHistory his = new tbl_DailyWorkDataHistory();
            his.WorkId = In.WorkId;
            his.EmpId = In.EmpId;
            his.ModuleId = In.ModuleId;
            his.SubModuleId = In.SubModuleId;
            his.Description = In.Description;
            his.DateOfWork = In.DateOfWork;
            his.Status = In.Status;
            his.ExpectedTimeInMinute = In.ExpectedTimeInMinute;
            his.CreateDate = In.CreateDate;
            his.CreateBy = In.CreateBy;
            his.UpdateBy = In.UpdateBy;
            his.UpdateDate = In.UpdateDate;
            his.IpAddress = In.IpAddress;
            his.DateOfStart = In.DateOfStart;
            his.ActualTimeSpent = In.ActualTimeSpent;
            his.CompletionDate = In.CompletionDate;
            his.IsTested = In.IsTested;
            his.DateOfTesting = In.DateOfTesting;
            his.IsLive = In.IsLive;
            his.DateOfLive = In.DateOfLive;
            his.IsAcceptedByRM = In.IsAcceptedByRM;
            his.AcceptDate = In.AcceptDate;
            his.UnassignTaskId = In.UnassignTaskId;
            his.IsLavel1Review = In.IsLavel1Review;
            his.IsLavel2Review = In.IsLavel2Review;
            his.IsItWillbeLive = In.IsItWillbeLive;
            his.VersionNo = In.VersionNo;
            his.Lavel1ReviewDate = In.Lavel1ReviewDate;
            his.Lavel2ReviewDate = In.Lavel2ReviewDate;
            his.RevisedCompletionDate = In.RevisedCompletionDate;
            his.PageNameId = In.PageNameId;
            his.ProposedDateForLive = In.ProposedDateForLive;
            his.ActualTimeUpdateComment = In.ActualTimeUpdateComment;
            his.ActualCompletionDate = In.ActualCompletionDate;

            var CheckPage = db.tbl_PageNameMaster.Where(x => x.PageId == PageNameId).FirstOrDefault();
            if (CheckPage.IsActive != 1)
            {
                result = "Alert : You can not add task under " + CheckPage.PageName + " Page Name, Its Disable";
                return result;
            }


            In.EmpId = EmpId;
            In.ModuleId = ModuleId;
            In.SubModuleId = SubModuleId;
            In.ExpectedTimeInMinute = ExpectedTime;
            In.Description = WorkDescription;
            In.UpdateDate = DateTime.Now;
            In.UpdateBy = CreateBy;
            In.IpAddress = IpAddress;
            In.PageNameId = PageNameId;


            db.tbl_DailyWorkDataHistory.Add(his);
            db.SaveChanges();
            result = "Task Updated Successfully";
            return result;
        }

        public string UpdateTaskStatus(int TaskId, int StatusId, string DocName, string Comment, string ActualTimeSpent, int IsItWillbeLive, int UploadedInTesting, int? CreateBy, string Ip,int isSubAdmin)
        {
            if (!string.IsNullOrEmpty(DocName))
            {
                tbl_TaskDocument objTaskDoc = new tbl_TaskDocument();
                objTaskDoc.WorkId = TaskId;
                objTaskDoc.Document = DocName;
                objTaskDoc.CreateBy = CreateBy;
                objTaskDoc.CreateDate = DateTime.Now;
                objTaskDoc.IpAddress = Ip;
                db.tbl_TaskDocument.Add(objTaskDoc);
                db.SaveChanges();
            }
            var TaskData = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
            if (StatusId == 2)
            {
                if (TaskData.DateOfStart == null)
                    TaskData.DateOfStart = DateTime.Now;
                TaskData.Status = 2;
                //TaskData.IpAddress = Ip;
                TaskData.UpdateBy = CreateBy;
                TaskData.UpdateDate = DateTime.Now;
                db.Entry(TaskData).State = EntityState.Modified;
                db.SaveChanges();
            }
            else if (StatusId == 3)
            {
                if (TaskData.DateOfStart == null)
                    TaskData.DateOfStart = DateTime.Now;
                TaskData.Status = 3;
                TaskData.CompletionDate = DateTime.Now;
                if (TaskData.ActualCompletionDate == null)
                    TaskData.ActualCompletionDate = DateTime.Now;
                TaskData.RevisedCompletionDate = DateTime.Now;
                TaskData.ActualTimeSpent = ActualTimeSpent;
                TaskData.IsItWillbeLive = IsItWillbeLive; //1-No,2-Yes
                //TaskData.IpAddress = Ip;
                if (IsItWillbeLive == 1)
                {
                    TaskData.IsTested = 1;
                    //TaskData.DateOfTesting = DateTime.Now;
                    TaskData.IsLive = 0;
                    //TaskData.DateOfLive = DateTime.Now;
                }
                else
                {
                    TaskData.IsTested = 1;
                    //TaskData.DateOfTesting = DateTime.Now;
                    TaskData.IsLive = 0;
                    TaskData.DateOfLive = DateTime.Now;
                }

                if (UploadedInTesting == 2)
                {
                    TaskData.IsTested = UploadedInTesting; // 1-No,2-Yes
                    TaskData.DateOfTesting = DateTime.Now;

                    if (isSubAdmin == 1)
                    {
                        //new changes
                        TaskData.IsLavel1Review = 1;
                        TaskData.Lavel1ReviewDate = System.DateTime.Now;
                    }
                    else
                    {
                        //new changes
                        TaskData.IsLavel1Review = null;
                        TaskData.Lavel1ReviewDate = null;
                    }
                }
            }
            tbl_DailyWorkCommentBox objComment = new tbl_DailyWorkCommentBox();
            objComment.WorkId = TaskId;
            if (UploadedInTesting == 2)
            {
                objComment.Comment = Comment + (ActualTimeSpent == null ? "" : ActualTimeSpent == "" ? "" : " | Time Spent: " + ActualTimeSpent + " min.");
            }
            else
            {
                objComment.Comment = Comment;
            }
            objComment.CreateBy = CreateBy;
            objComment.CreateDate = DateTime.Now;
            objComment.IpAddress = Ip;
            objComment.EmpId = TaskData.EmpId;
            db.tbl_DailyWorkCommentBox.Add(objComment);
            db.SaveChanges();
            return result;
        }

        public List<Comment> GetMoreCommentOfTask(int TaskId)
        {
            List<Comment> objComment = new List<Comment>();
            objComment = (from s in db.Sp_GetMoreCommentOfTask(TaskId)
                          select new Comment
                          {
                              CommentBy = s.CommentBy,
                              CommentDate = s.CommentDate,
                              Comments = s.Comment
                          }).ToList();
            return objComment;
        }

        public TaskModel GetPendingForUploadTesting(int? EmpId)
        {
            TaskModel obj = new TaskModel();

            var data = db.SP_GetPendingForUploadTestingTask(EmpId)
                         .Where(x => x != null)
                         .ToList();

            obj.TaskDataList = (
                from s in data
                join p in db.tbl_PageNameMaster.ToList()
                    on (s.PageNameId) equals p.PageId into pj
                from p in pj.DefaultIfEmpty()
                select new TaskData
                {
                    TaskId = s.WorkId,
                    WorkDate = s.WorkDate,
                    EmpName = s.EmpName ?? "",
                    ModuleName = s.ModuleName ?? "",
                    SubModuleName = s.SubModuleName ?? "",
                    Description = s.DescriptionOfWork ?? "",
                    StartDate = s.DateofStart,
                    ExpectedTime = s.ExpectedTime,
                    LastComment = s.LatestComment ?? "",
                    StatusId = s.Status ?? 0,
                    Status = SharedDropDown.GetDailyWorkStaus()
                                .Where(x => x.Value == s.Status.ToString())
                                .Select(x => x.Text)
                                .FirstOrDefault(),
                    EmpId = s.EmpId ?? 0,
                    ActualTimeSpent = s.ActualTimeSpent,
                    CompletionDate = s.CompletionDate,
                    RevisedCompletionDate = s.RevisedCompletionDate,
                    VersionUploadOn = s.VersionUploadDate,

                    // ✅ SAFE
                    LastVersion = s.VersionNoe ?? "",

                    TaskRejectDate = s.TaskRejectDate,
                    PageNameId = s.PageNameId,
                    PageName = s.PageName ?? "",
                    PageNameDes = s.PageNameDec ?? "",

                    PageFile = s.PageNameId == 0
                        ? (!string.IsNullOrEmpty(s.PageName)
                            ? PhysicalFilePath.ActualPathName +
                              PhysicalFilePath.Folder_DailyTaskDocument + "/" + s.PageName
                            : "")
                        : (p != null && !string.IsNullOrEmpty(p.PageFile)
                            ? PhysicalFilePath.ActualPathName +
                              PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile
                            : ""),

                    DocumentLists = db.tbl_TaskDocument
                                     .Where(x => x.WorkId == s.WorkId)
                                     .Select(q => new DocumentList
                                     {
                                         DocId = q.DocumentId,
                                         DocName = PhysicalFilePath.ActualPathName +
                                                   PhysicalFilePath.Folder_DailyTaskDocument + "/" +
                                                   q.Document
                                     }).ToList()
                }
            ).ToList();

            return obj;
        }

        public List<TaskData> GetPendingForUploadTestingByAdmin(int EmpId, int Status)
        {
            var Parameters = new object[] { EmpId, Status };

            // We use the Custom class here to bypass EDMX validation
            var Data = db.Database.SqlQuery<CustomTaskResult>("SP_GetTaskDetail_YTS_IP_PFT {0},{1}", Parameters).ToList();

            var TaskDataList = (from s in Data
                                join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                select new TaskData
                                {
                                    TaskId = s.WorkId,
                                    WorkDate = s.WorkDate,
                                    EmpName = s.EmpName,
                                    ModuleName = s.ModuleName,
                                    SubModuleName = s.SubModuleName,
                                    Description = s.DescriptionOfWork,
                                    StartDate = s.DateofStart,
                                    ExpectedTime = s.ExpectedTime,
                                    LastComment = s.LatestComment,
                                    Status = (SharedDropDown.GetDailyWorkStaus().Where(x => x.Value == s.Status.ToString())).Select(x => x.Text).FirstOrDefault(),
                                    StatusId = s.Status,
                                    EmpId = s.EmpId,
                                    ActualTimeSpent = s.ActualTimeSpent,
                                    CompletionDate = s.CompletionDate,
                                    RevisedCompletionDate = s.RevisedCompletionDate,
                                    VersionUploadOn = s.VersionUploadDate,
                                    LastVersion = s.VersionNoe ?? "",
                                    TaskRejectDate = s.TaskRejectDate,
                                    PageNameId = s.PageNameId,
                                    PageName = s.PageName,
                                    PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                    DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.WorkId)
                                                     select new DocumentList
                                                     {
                                                         DocId = q.DocumentId,
                                                         DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                     }).ToList(),
                                }).ToList();

            return TaskDataList;
        }

        public string UpdatePendingForUploadTestingA(int TaskId, int Status, int IsLive, string Document, string VersionNo, string Comment, int CreateBy, string IpAddress, string btnname)
        {
            if (!string.IsNullOrEmpty(Document))
            {
                tbl_TaskDocument objTaskDoc = new tbl_TaskDocument();
                objTaskDoc.WorkId = TaskId;
                objTaskDoc.Document = Document;
                objTaskDoc.CreateBy = CreateBy;
                objTaskDoc.CreateDate = DateTime.Now;
                objTaskDoc.IpAddress = IpAddress;
                db.tbl_TaskDocument.Add(objTaskDoc);
                db.SaveChanges();
            }

            if (btnname == "2")// For Inprogress
            {
                var TaskData = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
                if (TaskData.DateOfStart == null)
                    TaskData.DateOfStart = DateTime.Now;
                TaskData.Status = 2;
                TaskData.IpAddress = IpAddress;
                TaskData.UpdateBy = CreateBy;
                TaskData.UpdateDate = DateTime.Now;
                db.Entry(TaskData).State = EntityState.Modified;
                db.SaveChanges();
            }
            if (btnname == "3")// For Completed
            {
                var TaskData = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
                if (TaskData.DateOfStart == null)
                    TaskData.DateOfStart = DateTime.Now;
                TaskData.Status = 3;
                TaskData.CompletionDate = DateTime.Now;
                if (TaskData.ActualCompletionDate == null)
                    TaskData.ActualCompletionDate = DateTime.Now;
                TaskData.RevisedCompletionDate = DateTime.Now;
                TaskData.IsItWillbeLive = 2; //1-No,2-Yes
                TaskData.IpAddress = IpAddress;
                TaskData.IsTested = 1;
                //TaskData.DateOfTesting = DateTime.Now;
                TaskData.IsLive = 2;
                TaskData.DateOfLive = DateTime.Now;

            }
            if (btnname == "4")// For Sent in Testing
            {
                var TaskData = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
                if (TaskData.DateOfStart == null)
                    TaskData.DateOfStart = DateTime.Now;
                TaskData.Status = 3;

                TaskData.IsItWillbeLive = 2; //1-No,2-Yes
                TaskData.IpAddress = IpAddress;
                TaskData.IsLive = 2;
                TaskData.DateOfLive = DateTime.Now;

                TaskData.IsTested = 2; // 1-No,2-Yes
                TaskData.DateOfTesting = DateTime.Now;

                TaskData.IsLavel1Review = null;
                TaskData.Lavel1ReviewDate = null;

                TaskData.IsLavel2Review = null;
                TaskData.Lavel2ReviewDate = null;

            }
            if (btnname == "5")// For Send to Admin
            {
                var D1 = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
                D1.IsLavel1Review = CreateBy;
                D1.Lavel1ReviewDate = System.DateTime.Now;
                D1.IsLavel2Review = null;
                D1.Lavel2ReviewDate = null;
                db.SaveChanges();
            }

            //chandan




            tbl_DailyWorkCommentBox objComment = new tbl_DailyWorkCommentBox();
            objComment.WorkId = TaskId;
            objComment.Comment = Comment;
            objComment.CreateBy = CreateBy;
            objComment.CreateDate = DateTime.Now;
            objComment.IpAddress = IpAddress;
            objComment.EmpId = CreateBy;
            db.tbl_DailyWorkCommentBox.Add(objComment);
            db.SaveChanges();
            result = "Task Status Updated Successfully";
            return result;
        }

        public string UpdatePendingForUploadTesting(int TaskId, int Status, int IsLive, string Document, string VersionNo, string Comment, int CreateBy, string IpAddress, int isSubAdmin)
        {
            if (!string.IsNullOrEmpty(Document))
            {
                tbl_TaskDocument objTaskDoc = new tbl_TaskDocument();
                objTaskDoc.WorkId = TaskId;
                objTaskDoc.Document = Document;
                objTaskDoc.CreateBy = CreateBy;
                objTaskDoc.CreateDate = DateTime.Now;
                objTaskDoc.IpAddress = IpAddress;
                db.tbl_TaskDocument.Add(objTaskDoc);
                db.SaveChanges();
            }
            var D1 = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
            if (IsLive == 2)
            {
                Decimal VersionNo1 = Convert.ToDecimal(VersionNo);
                D1.VersionNo = VersionNo;
                D1.IsTested = 2;
                D1.DateOfTesting = DateTime.Now;
                D1.IsLive = 2;
                D1.ProposedDateForLive = DateTime.Now;
            }
            else
            {
                D1.IsTested = 2;
                D1.DateOfTesting = DateTime.Now;
                if (isSubAdmin == 1)
                {
                    //new changes
                    D1.IsLavel1Review = 1;
                    D1.Lavel1ReviewDate = System.DateTime.Now;
                }
                else
                {
                    //new changes
                    D1.IsLavel1Review = null;
                    D1.Lavel1ReviewDate = null;
                }
            }
            if (Status != 0)
                D1.Status = Status;
            db.Entry(D1).State = EntityState.Modified;
            db.SaveChanges();

            tbl_DailyWorkCommentBox objComment = new tbl_DailyWorkCommentBox();
            objComment.WorkId = TaskId;
            //objComment.Comment = Comment;
            objComment.Comment = Comment + (D1.ActualTimeSpent == null ? "" : D1.ActualTimeSpent == "" ? "" : " | Time Spent: " + D1.ActualTimeSpent + " min.");
            objComment.CreateBy = CreateBy;
            objComment.CreateDate = DateTime.Now;
            objComment.IpAddress = IpAddress;
            objComment.EmpId = CreateBy;
            db.tbl_DailyWorkCommentBox.Add(objComment);
            db.SaveChanges();
            result = "Task Status Updated Successfully";
            return result;
        }
       
        
        //create abhishek
        
        
        public TaskModel GetTaskForProposedForLive(int ModuleId)
        {
            var Data = db.Sp_GetTaskListProposedForLive(ModuleId).ToList();

            TaskModel obj = new TaskModel();
            obj.TaskDataList = (from s in Data
                                    // join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId into pj
                                from p in pj.DefaultIfEmpty()
                                select new TaskData
                                {
                                    TaskId = s.WorkId,
                                    WorkDate = s.WorkDate,
                                    EmpName = s.EmpName,
                                    ModuleName = s.ModuleName,
                                    SubModuleName = s.SubModuleName,
                                    Description = s.DescriptionOfWork + " (Task Id-" + s.WorkId + ")",
                                    StartDate = s.DateofStart,
                                    ExpectedTime = s.ExpectedTime,
                                    LastComment = s.LatestComment,
                                    Status = (SharedDropDown.GetDailyWorkStaus().Where(x => x.Value == s.Status.ToString())).Select(x => x.Text).FirstOrDefault(),
                                    StatusId = s.Status,
                                    EmpId = s.EmpId,
                                    ActualTimeSpent = s.ActualTimeSpent,
                                    CompletionDate = s.CompletionDate,
                                    RevisedCompletionDate = s.RevisedCompletionDate,
                                    VersionUploadOn = s.VersionUploadDate,
                                    LastVersion = s.VersionNoe,
                                    TaskRejectDate = s.TaskRejectDate,
                                    PageNameId = s.PageNameId,
                                    PageName = s.PageName,
                                    PageNameDes = s.PageNameDec,
                                    //PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                    PageFile = s.PageNameId == 0
                                                     ? (s.PageName != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + s.PageName : "")
                                                     : (p != null && p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : ""),



                                    DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.WorkId)
                                                     select new DocumentList
                                                     {
                                                         DocId = q.DocumentId,
                                                         DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                     }).ToList(),
                                }).ToList();
            return obj;
        }

        public string UpdatePendingForProposedForLive(int TaskId, string Document, string VersionNo, string Comment, int CreateBy, string IpAddress)
        {
            if (!string.IsNullOrEmpty(Document))
            {
                tbl_TaskDocument objTaskDoc = new tbl_TaskDocument();
                objTaskDoc.WorkId = TaskId;
                objTaskDoc.Document = Document;
                objTaskDoc.CreateBy = CreateBy;
                objTaskDoc.CreateDate = DateTime.Now;
                objTaskDoc.IpAddress = IpAddress;
                db.tbl_TaskDocument.Add(objTaskDoc);
                db.SaveChanges();
            }
            var D1 = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
            D1.VersionNo = VersionNo.Replace(" ", "");
            D1.IsLive = 2;
            D1.ProposedDateForLive = DateTime.Now;
            db.Entry(D1).State = EntityState.Modified;
            db.SaveChanges();

            #region Mail and Notification send 

            var MN = db.tbl_ModuleMaster.Where(x => x.ModuleId == D1.ModuleId).FirstOrDefault();
            var EmpN = db.tbl_UserDetail.Where(x => x.EmpId == D1.EmpId).FirstOrDefault();
            var EmpAdmin = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
            var AdminMailId = db.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.OfficialEmailId).FirstOrDefault();

            MailString.UpdatePendingForProposedForLiveByEmp(AdminMailId, D1.VersionNo, MN.ModuleName, EmpN.EmpName, EmpAdmin.EmpName);


            var AdminDetail = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
            if (AdminDetail.TokenId != null)
            {
                string Message = "A code of " + MN.ModuleName + " having version number " + D1.VersionNo + " is sent for live by " + EmpN.EmpName + ".";
                PushAndroidNotication objp = new PushAndroidNotication();
                objp.GetPushNotficationHR(AdminDetail.TokenId, Message, "Submission for Live", "SubmissionforLive ");
            }
            #endregion

            result = "Task Status Updated Successfully";
            return result;
        }
        public string UpdatePendingForProposedForLive_Employee(int TaskId, string Document, string VersionNoTotal, string Comment, int CreateBy, string IpAddress)
        {
            if (!string.IsNullOrEmpty(Document))
            {
                tbl_TaskDocument objTaskDoc = new tbl_TaskDocument();
                objTaskDoc.WorkId = TaskId;
                objTaskDoc.Document = Document;
                objTaskDoc.CreateBy = CreateBy;
                objTaskDoc.CreateDate = DateTime.Now;
                objTaskDoc.IpAddress = IpAddress;
                db.tbl_TaskDocument.Add(objTaskDoc);
                db.SaveChanges();
            }
            var D1 = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
            D1.VersionNo = VersionNoTotal.Replace(" ", "");
            D1.IsLive = 2;
            D1.ProposedDateForLive = DateTime.Now;
            db.Entry(D1).State = EntityState.Modified;
            db.SaveChanges();

            result = "Task Status Updated Successfully";
            return result;
        }
        public TaskRepositoryModel TaskPendingForRepository(int? EmpId, int SearchType)
        {
            TaskRepositoryModel obj = new TaskRepositoryModel();
            var RepositoryData = db.Sp_GetTaskPendingforRepository(EmpId, SearchType).ToList();
            obj.RepositoryDataList = (from s in RepositoryData
                                      select new RepositoryData
                                      {
                                          EmpId = s.EmpId,
                                          EmpName = s.EmpName,
                                          ModuleId = s.ModuleId,
                                          ModuleName = s.ModuleName,
                                          VersionNo = s.VersionNo,
                                          MultipleWorkId = s.MultipleWorkId,
                                          LiveDate = s.LiveDate,
                                          RejectReason = s.RejectReason
                                      }).ToList();
            return obj;
        }

        public string PostTaskPendingForRepository(string RepositoryDate, string VersionNo, int ModuleId, int? CreateBy, string IpAddress)
        {
            DateTime Date = Convert.ToDateTime(RepositoryDate, culture);
            db.sp_InsertTaskRepositoryDetail(VersionNo, Date, CreateBy, IpAddress, ModuleId);

            var MN = db.tbl_ModuleMaster.Where(x => x.ModuleId == ModuleId).FirstOrDefault();
            var EmpID = db.tbl_TaskRepositoryDetail.Where(x => x.ModuleId == ModuleId && x.VersionNo == VersionNo).FirstOrDefault();
            var EmpName = db.tbl_UserDetail.Where(x => x.EmpId == EmpID.EmpId).FirstOrDefault();
            var EmpAdmin = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
            var AdminMailId = db.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.OfficialEmailId).FirstOrDefault();

            MailString.PostTaskPendingForRepositoryEmp(AdminMailId, VersionNo, MN.ModuleName, EmpName.EmpName, EmpAdmin.EmpName);

            var AdminDetail = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
            if (AdminDetail.TokenId != null)
            {
                string Message = "A code of " + MN.ModuleName + " having version number " + VersionNo + " is deposited in repository by " + EmpName.EmpName + ".";
                PushAndroidNotication objp = new PushAndroidNotication();
                objp.GetPushNotficationHR(AdminDetail.TokenId, Message, "Repository Submission", "SubmissionNotification");
            }

            result = "Reposity sent for acceptance Successfully";
            return result;
        }

        #region RepositoryAccept


        public RepositoryAcceptModel GetListRepositoryAccept(int? EmpId)
        {
            RepositoryAcceptModel obj = new RepositoryAcceptModel();
            var VersionData = db.Sp_GetTaskPendingforAcceptance(EmpId).ToList();
            obj.RepositoryAcceptDataList = (from s in VersionData
                                            select new RepositoryData
                                            {
                                                EmpId = s.EmpId,
                                                EmpName = s.EmpName,
                                                ModuleId = s.ModuleId,
                                                ModuleName = s.ModuleName,
                                                VersionNo = s.VersionNo,
                                                MultipleWorkId = s.MultipleWorkId,
                                                LiveDate = s.LiveDate,
                                                RepositoryDate = s.RepositoryDate,
                                            }).ToList();
            return obj;
        }
        public string PostRepositoryAccept(string VersionNo, string btn, int EmpId, int ModuleId, int? CreateBy, string RejectReason, string IpAddress)
        {
            string VersionNo_VersionNo = VersionNo;
            string Action = "";
            string sb = "";

            if (btn == "Yes")
            {
                Action = "A";
                sb = "Accepted";

                var TD = db.tbl_DailyWorkData.Where(x => x.ModuleId == ModuleId && x.VersionNo == VersionNo_VersionNo).FirstOrDefault();
                var MN = db.tbl_ModuleMaster.Where(x => x.ModuleId == ModuleId).FirstOrDefault();
                var EmpN = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).FirstOrDefault();
                var AdminMailId = db.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.OfficialEmailId).FirstOrDefault();
                var EmpMailId = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();

                MailString.PostRepositoryAccept(AdminMailId, EmpMailId, VersionNo_VersionNo, MN.ModuleName, EmpN.EmpName);


                var EmpDetail_E = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).FirstOrDefault();

                if (EmpDetail_E.TokenId != null)
                {
                    string Message = "A code of " + MN.ModuleName + " having version number " + VersionNo_VersionNo + " deposited by you in repository is found & accepted.";
                    PushAndroidNotication objp = new PushAndroidNotication();
                    objp.GetPushNotficationHR(EmpDetail_E.TokenId, Message, "Repository Approval", "RepositoryApproval");
                }
            }
            else if (btn == "Reject")
            {
                Action = "R";
                sb = "Rejected";

                var TD = db.tbl_DailyWorkData.Where(x => x.ModuleId == ModuleId && x.VersionNo == VersionNo_VersionNo).FirstOrDefault();
                var MN = db.tbl_ModuleMaster.Where(x => x.ModuleId == ModuleId).FirstOrDefault();
                var EmpN = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).FirstOrDefault();

                var AdminMailId = db.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.OfficialEmailId).FirstOrDefault();
                var EmpMailId = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();

                MailString.PostRepositoryReject(AdminMailId, EmpMailId, VersionNo_VersionNo, MN.ModuleName, EmpN.EmpName, RejectReason);


                var EmpDetail_E = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).FirstOrDefault();

                if (EmpDetail_E.TokenId != null)
                {
                    string Message = "A code of " + MN.ModuleName + " having version number " + VersionNo_VersionNo + " deposited by you in repository is not found. Please redeposit the same.";
                    PushAndroidNotication objp = new PushAndroidNotication();
                    objp.GetPushNotficationHR(EmpDetail_E.TokenId, Message, "Repository Rejection", "RepositoryRejection");
                }
            }


            var d = db.Sp_UpdateVersionAcceptance(VersionNo, CreateBy, Action, EmpId, ModuleId, RejectReason, IpAddress).FirstOrDefault();

            result = "Version " + sb + " Successfully";
            return result;
        }
        #endregion
        public TaskPendingForAcceptanceModel TaskPendingForLiveAcceptance()
        {
            TaskPendingForAcceptanceModel obj = new TaskPendingForAcceptanceModel();
            var D1 = db.Sp_ListAcceptanceForLive(null).ToList();
            obj.RepositoryDataList = (from s in D1
                                      select new RepositoryData
                                      {
                                          ModuleId = s.ModuleId,
                                          ModuleName = s.ModuleName,
                                          VersionNo = s.VersionNo,
                                          MultipleWorkId = s.MultipleWorkId,
                                          LiveDate = s.LiveDate,
                                      }).ToList();
            return obj;
        }

        public string UpdateForLiveAcceptance(int ModuleId, string VersionNo, string btnAction, int? CreateBy, string Ip)
        {
            string VersionNo_VersionNo = VersionNo;
            var EmpID = db.tbl_DailyWorkData.Where(x => x.ModuleId == ModuleId && x.VersionNo == VersionNo_VersionNo).FirstOrDefault();

            db.Sp_UpdateVersionLiveAcceptance(ModuleId, VersionNo, btnAction, CreateBy, Ip);


            if (btnAction == "Accept")
            {
                var TD = db.tbl_DailyWorkData.Where(x => x.ModuleId == ModuleId && x.VersionNo == VersionNo_VersionNo).FirstOrDefault();
                var MN = db.tbl_ModuleMaster.Where(x => x.ModuleId == ModuleId).FirstOrDefault();
                var EmpN = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).FirstOrDefault();
                var EmpAdmin = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
                var AdminMailId = db.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.OfficialEmailId).FirstOrDefault();
                var EmpMailId = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();

                MailString.UpdateForLiveAcceptanceBymailAccept(AdminMailId, EmpMailId, VersionNo_VersionNo, MN.ModuleName, EmpN.EmpName, EmpAdmin.EmpName);


                var EmpDetail_E = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).FirstOrDefault();

                if (EmpDetail_E.TokenId != null)
                {
                    string Message = "A code of " + MN.ModuleName + " having version number " + VersionNo_VersionNo + " sent by you is accepted and live.";
                    PushAndroidNotication objp = new PushAndroidNotication();
                    objp.GetPushNotficationHR(EmpDetail_E.TokenId, Message, "Live Approval", "LiveApproval ");
                }
            }
            else if (btnAction == "Reject")
            {
                var MN = db.tbl_ModuleMaster.Where(x => x.ModuleId == ModuleId).FirstOrDefault();
                var EmpN = db.tbl_UserDetail.Where(x => x.EmpId == EmpID.EmpId).FirstOrDefault();
                var EmpAdmin = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
                var AdminMailId = db.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.OfficialEmailId).FirstOrDefault();
                var EmpMailId = db.tbl_UserDetail.Where(x => x.EmpId == EmpID.EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();

                MailString.UpdateForLiveAcceptanceBymailReject(AdminMailId, EmpMailId, VersionNo_VersionNo, MN.ModuleName, EmpN.EmpName, EmpAdmin.EmpName);

                var EmpDetail_E = db.tbl_UserDetail.Where(x => x.EmpId == EmpID.EmpId).FirstOrDefault();

                if (EmpDetail_E.TokenId != null)
                {
                    string Message = "A code of " + MN.ModuleName + " having version number " + VersionNo_VersionNo + " sent by you is rejected. Please check and resubmit. ";
                    PushAndroidNotication objp = new PushAndroidNotication();
                    objp.GetPushNotficationHR(EmpDetail_E.TokenId, Message, "Live Rejection", "LiveRejection");
                }
            }

            result = "Status Updated Successfully";
            return result;
        }

        public List<TaskInDetail> GetTaskInDetail(string VersionNo, int ModuleId, int EmpId)
        {
            List<TaskInDetail> TaskList = new List<TaskInDetail>();
            var Data = db.tbl_DailyWorkData.Where(x => x.VersionNo == VersionNo && x.ModuleId == ModuleId && x.EmpId == EmpId).OrderByDescending(x => x.DateOfLive).ToList();
            TaskList = (from s in Data
                        select new TaskInDetail
                        {
                            TaskId = s.WorkId,
                            Description = s.Description,
                            TestingDate = Convert.ToDateTime(s.DateOfTesting, culture).ToString("dd/MM/yyyy"),
                            LiveDate = Convert.ToDateTime(s.ProposedDateForLive, culture).ToString("dd/MM/yyyy")
                        }).ToList();
            return TaskList;
        }
        //public List<TaskInDetail> GetTaskInRepositroyDetail()
        //{
        //    List<TaskInDetail> TaskList = new List<TaskInDetail>();
        //    var Data = db.tbl_TaskRepositoryDetail.Where(x => x.VersionNo !=null && x.ApproveBy == null && x.IsReject==2).OrderByDescending(x => x.RepositoryDate).ToList();
        //    TaskList = (from s in Data
        //                select new TaskInDetail
        //                {
        //                    TaskId = s.Id,
        //                    Description = s.Description,
        //                    TestingDate = Convert.ToDateTime(s.DateOfTesting, culture).ToString("dd/MM/yyyy"),
        //                    LiveDate = Convert.ToDateTime(s.ProposedDateForLive, culture).ToString("dd/MM/yyyy")
        //                }).ToList();
        //    return TaskList;
        //}

        //create abhishek
        public ReviewTaskModel GetL1TestingTaskList(int? ReportingManagerId, int? EmpId)
        {
            ReviewTaskModel obj = new ReviewTaskModel();
            var D2 = db.SP_GetL1TestingTask(ReportingManagerId, EmpId).ToList();

            // Change to left join to handle cases where PageNameId == 0
            obj.ReviewTaskDataList = (from s in D2
                                          // join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                      join p in db.tbl_PageNameMaster on s.PageNameId equals p.PageId into pj
                                      from p in pj.DefaultIfEmpty()
                                      select new ReviewTaskData
                                      {
                                          EmpId = s.EmpId,
                                          EmpName = s.EmpName,
                                          ModuleName = s.ModuleName,
                                          SubModuleName = s.SubModuleName,
                                          Description = s.Description,
                                          DateOfStart = s.DateOfStart,
                                          CompetionDate = s.CompetionDate,
                                          RevisedCompletionDate = s.RevisedCompletionDate,
                                          ExpectedTime = s.ExpectedTime,
                                          ActulaTime = s.ActulaTime,
                                          IsLive = s.IsLive,
                                          IsTesting = s.IsTesting,
                                          LatestComment = s.LatestCommnet,
                                          TaskId = s.TaskId,
                                          TestingDate = s.TestingDate,
                                          PageName = s.PageName,
                                          PageNameId = s.PageNameId,
                                          PageNameDes = s.PageNameDec,
                                          IsMonthlyReport = s.IsMonthlyReport,
                                          // Conditional logic for PageFile
                                          //PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",

                                          PageFile = s.PageNameId == 0
                                                     ? (s.PageName != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + s.PageName : "")
                                                     : (p != null && p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : ""),
                                          DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.TaskId)
                                                           select new DocumentList
                                                           {
                                                               DocId = q.DocumentId,
                                                               DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                           }).ToList(),
                                      }).ToList();
            return obj;
        }

        public string SubmitTestingReview(int TaskId, string Comment, string btnSent, int? CreateBy, string Ip, int TestingLevel, string ActualTimeSpent, int? IsItWillbeLive)
        {
            if (btnSent == "NotLive")
            {
                tbl_DailyWorkCommentBox cmt = new tbl_DailyWorkCommentBox();
                cmt.Comment = Comment + (ActualTimeSpent == null ? "" : ActualTimeSpent == "" ? "" : " | Time Spent: " + ActualTimeSpent + " min.");
                cmt.WorkId = TaskId;
                cmt.EmpId = CreateBy;
                cmt.CreateBy = CreateBy;
                cmt.CreateDate = DateTime.Now;
                cmt.IpAddress = Ip;
                cmt.TimeSpent = (ActualTimeSpent == null ? 0 : ActualTimeSpent == "" ? 0 : Convert.ToInt32(ActualTimeSpent));
                db.tbl_DailyWorkCommentBox.Add(cmt);

                var D1 = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
                D1.IsLavel1Review = CreateBy;
                D1.Lavel1ReviewDate = DateTime.Now;
                D1.IsItWillbeLive = 1;
                D1.IsTested = 2;
                db.SaveChanges();

                //delete fail task                
                if (TestingLevel == 2)
                {
                    var fail_task = db.Tbl_FailTask.Where(x => x.TaskId == TaskId).ToList();
                    foreach (var item in fail_task)
                    {
                        db.Tbl_FailTask.Remove(item);
                        db.SaveChanges();
                    }
                }
                else
                {
                    if (CreateBy == 1)
                    {
                        var fail_task = db.Tbl_FailTask.Where(x => x.TaskId == TaskId).ToList();
                        foreach (var item in fail_task)
                        {
                            db.Tbl_FailTask.Remove(item);
                            db.SaveChanges();
                        }
                    }
                }

                tbl_MonthlyReportTask tblins = new tbl_MonthlyReportTask();
                tblins.TaskId = TaskId;
                tblins.CreateBy = CreateBy;
                tblins.CreateDate = DateTime.Now;
                tblins.IPAddress = Ip;
                db.tbl_MonthlyReportTask.Add(tblins);
                db.SaveChanges();
            }
            else
            {
                if (string.IsNullOrEmpty(btnSent) || btnSent == "Reject")
                {
                    tbl_DailyWorkCommentBox cmt = new tbl_DailyWorkCommentBox();
                    cmt.Comment = Comment + (ActualTimeSpent == null ? "" : ActualTimeSpent == "" ? "" : " | Time Spent: " + ActualTimeSpent + " min.");
                    cmt.WorkId = TaskId;
                    cmt.EmpId = CreateBy;
                    cmt.CreateBy = CreateBy;
                    cmt.CreateDate = DateTime.Now;
                    cmt.IpAddress = Ip;
                    cmt.TimeSpent = (ActualTimeSpent == null ? 0 : ActualTimeSpent == "" ? 0 : Convert.ToInt32(ActualTimeSpent));
                    db.tbl_DailyWorkCommentBox.Add(cmt);
                    db.SaveChanges();
                }
                else
                {
                    tbl_DailyWorkCommentBox cmt = new tbl_DailyWorkCommentBox();
                    cmt.Comment = "Submit Without Comment" + (ActualTimeSpent == null ? "" : ActualTimeSpent == "" ? "" : " | Time Spent: " + ActualTimeSpent + " min.");
                    cmt.WorkId = TaskId;
                    cmt.EmpId = CreateBy;
                    cmt.CreateBy = CreateBy;
                    cmt.CreateDate = DateTime.Now;
                    cmt.IpAddress = Ip;
                    cmt.TimeSpent = (ActualTimeSpent == null ? 0 : ActualTimeSpent == "" ? 0 : Convert.ToInt32(ActualTimeSpent));
                    db.tbl_DailyWorkCommentBox.Add(cmt);
                    db.SaveChanges();
                }
                if (btnSent == "Reject")
                {
                    tbl_DailyWorkDataReject In = new tbl_DailyWorkDataReject();
                    var D1 = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
                    In.WorkId = D1.WorkId;
                    In.EmpId = D1.EmpId;
                    In.ModuleId = D1.ModuleId;
                    In.SubModuleId = D1.SubModuleId;
                    In.Description = D1.Description;
                    In.DateOfWork = D1.DateOfWork;
                    In.Status = D1.Status;
                    In.ExpectedTimeInMinute = D1.ExpectedTimeInMinute;
                    In.CreateDate = D1.CreateDate;
                    In.CreateBy = D1.CreateBy;
                    In.UpdateBy = D1.UpdateBy;
                    In.UpdateDate = D1.UpdateDate;
                    In.IpAddress = D1.IpAddress;
                    In.DateOfStart = D1.DateOfStart;
                    In.ActualTimeSpent = D1.ActualTimeSpent;
                    In.CompletionDate = D1.CompletionDate;
                    In.IsTested = D1.IsTested;
                    In.DateOfTesting = D1.DateOfTesting;
                    In.IsLive = D1.IsLive;
                    In.DateOfLive = D1.DateOfLive;
                    In.IsAcceptedByRM = D1.IsAcceptedByRM;
                    In.AcceptDate = D1.AcceptDate;
                    In.UnassignTaskId = D1.UnassignTaskId;
                    In.IsLavel1Review = D1.IsLavel1Review;
                    In.IsLavel2Review = D1.IsLavel2Review;
                    In.IsItWillbeLive = D1.IsItWillbeLive;
                    In.VersionNo = D1.VersionNo;
                    In.RejectBy = CreateBy;
                    In.RejectDate = DateTime.Now;
                    In.ActualCompletionDate = D1.ActualCompletionDate;
                    db.tbl_DailyWorkDataReject.Add(In);
                    db.SaveChanges();
                    if (D1.Status == 3 && TestingLevel == 1)
                    {
                        D1.RevisedCompletionDate = null;
                        D1.IsLive = null;
                        D1.Status = 2;
                        D1.DateOfLive = null;
                        D1.IsLavel1Review = null;
                        D1.IsLavel2Review = null;
                        D1.Lavel1ReviewDate = null;
                        D1.Lavel2ReviewDate = null;
                        D1.VersionNo = null;
                        D1.IsTested = null;
                        D1.DateOfTesting = null;
                        if (CreateBy == 1)
                        {
                            D1.IsLavel2Review = null;
                            D1.Lavel2ReviewDate = null;
                        }
                        db.Entry(D1).State = EntityState.Modified;
                        db.SaveChanges();

                        #region Mail fire task fail L 1

                        var TD = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
                        var EmpN = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).FirstOrDefault();
                        var EmpMailId = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();
                        var RoleL2 = db.tbl_RoleMapping.Where(x => x.RoleId == 4).FirstOrDefault();
                        var AdminMailId = db.tbl_UserDetail.Where(x => x.EmpId == RoleL2.UserId).Select(x => x.OfficialEmailId).FirstOrDefault();

                        MailString.MailFireOnTaskFail_L1(AdminMailId, EmpMailId, EmpN.EmpName, TaskId, Comment);

                        var EmpDetail_E = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).FirstOrDefault();

                        if (EmpDetail_E.TokenId != null)
                        {
                            string Message = "Task Id " + TaskId + " is failed during testing at Level 1 due to <i>" + Comment + "</i>. Please take corrective action accordingly and resubmit the same.";
                            PushAndroidNotication objp = new PushAndroidNotication();
                            // objp.GetPushNotficationHR(EmpDetail_E.TokenId, Message, "Task Id " + TaskId + " Failed", "TaskIdFailed");
                        }

                        #endregion
                    }
                    else if (D1.Status == 3 && TestingLevel == 2)
                    {
                        D1.DateOfLive = null;
                        D1.IsLavel1Review = null;
                        D1.IsLavel2Review = null;
                        D1.Lavel1ReviewDate = null;
                        D1.Lavel2ReviewDate = null;
                        D1.VersionNo = null;

                        //New Changes

                        int EmpId = Convert.ToInt32(D1.EmpId);
                        int isSubAdmin = db.tbl_RoleMapping.Where(x => x.UserId == EmpId && x.RoleId == 9).ToList().Count > 0 ? 1 : 0;
                        if (isSubAdmin == 1)
                        {
                            D1.DateOfTesting = null;
                            D1.Status = 2;
                        }
                        D1.IsItWillbeLive = 2;// IsItWillbeLive;
                        D1.IsTested = 2;//new changes

                        db.Entry(D1).State = EntityState.Modified;
                        db.SaveChanges();

                        if (isSubAdmin == 1)
                        {
                            if (TestingLevel == 2)
                            {
                                //insert fail task
                                Tbl_FailTask ft = new Tbl_FailTask();
                                ft.EmpId = D1.EmpId;
                                ft.TaskId = D1.WorkId;
                                ft.RejectDate = DateTime.Now;
                                ft.CreateBy = CreateBy;
                                ft.CreateDate = DateTime.Now;
                                ft.IpAddress = Ip;
                                db.Tbl_FailTask.Add(ft);
                                db.SaveChanges();
                            }
                        }

                        #region Mail fire task fail L 2

                        var TD = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
                        var EmpMailId = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();
                        var RoleL1 = db.tbl_RoleMapping.Where(x => x.RoleId == 3).FirstOrDefault();
                        var AdminMailId = db.tbl_UserDetail.Where(x => x.EmpId == RoleL1.UserId).Select(x => x.OfficialEmailId).FirstOrDefault();
                        var EmpN = db.tbl_UserDetail.Where(x => x.EmpId == RoleL1.UserId).FirstOrDefault();

                        MailString.MailFireOnTaskFail_L2(AdminMailId, EmpMailId, EmpN.EmpName, TaskId, Comment);

                        var EmpDetail_E = db.tbl_UserDetail.Where(x => x.EmpId == TD.EmpId).FirstOrDefault();

                        if (EmpDetail_E.TokenId != null)
                        {
                            string Message = "Task Id " + TaskId + " is failed during testing at Level 2 due to <i>" + Comment + "</i>. Please check it again.";
                            PushAndroidNotication objp = new PushAndroidNotication();
                            // objp.GetPushNotficationHR(EmpDetail_E.TokenId, Message, "Task Id " + TaskId + " Failed", "RepositoryRejection");
                        }

                        #endregion
                    }
                    db.Entry(D1).State = EntityState.Modified;
                    db.SaveChanges();


                    if (TestingLevel == 1)
                    {
                        //insert fail task
                        Tbl_FailTask ft = new Tbl_FailTask();
                        ft.EmpId = D1.EmpId;
                        ft.TaskId = D1.WorkId;
                        ft.RejectDate = DateTime.Now;
                        ft.CreateBy = CreateBy;
                        ft.CreateDate = DateTime.Now;
                        ft.IpAddress = Ip;
                        db.Tbl_FailTask.Add(ft);
                        db.SaveChanges();
                    }
                }
                else
                {
                    var D1 = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
                    if (D1.Status == 3 && TestingLevel == 1)
                    {
                        D1.IsItWillbeLive = IsItWillbeLive;
                        D1.IsLavel1Review = CreateBy;
                        D1.Lavel1ReviewDate = System.DateTime.Now;
                        if (CreateBy == 1)
                        {
                            D1.IsLavel2Review = CreateBy;
                            D1.Lavel2ReviewDate = DateTime.Now;
                            //delete fail task
                            var fail_task_1 = db.Tbl_FailTask.Where(x => x.TaskId == TaskId).ToList();
                            foreach (var item in fail_task_1)
                            {
                                db.Tbl_FailTask.Remove(item);
                                db.SaveChanges();
                            }
                        }
                        db.Entry(D1).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                    else if (D1.Status == 3 && TestingLevel == 2)
                    {
                        D1.IsItWillbeLive = IsItWillbeLive;
                        D1.IsLavel2Review = CreateBy;
                        D1.Lavel2ReviewDate = DateTime.Now;
                        db.Entry(D1).State = EntityState.Modified;
                        db.SaveChanges();

                        tbl_MonthlyReportTask tblins = new tbl_MonthlyReportTask();
                        tblins.TaskId = TaskId;
                        tblins.CreateBy = CreateBy;
                        tblins.CreateDate = DateTime.Now;
                        tblins.IPAddress = Ip;
                        db.tbl_MonthlyReportTask.Add(tblins);
                        db.SaveChanges();
                    }
                    //delete fail task
                    if (TestingLevel == 2)
                    {
                        var fail_task = db.Tbl_FailTask.Where(x => x.TaskId == TaskId).ToList();
                        foreach (var item in fail_task)
                        {
                            db.Tbl_FailTask.Remove(item);
                            db.SaveChanges();
                        }
                    }
                }
            }
            return result;
        }


        public ReviewTaskModel GetL2TestingTaskList(int? EmpId)
        {
            ReviewTaskModel obj = new ReviewTaskModel();
            var D2 = db.SP_GetL2TestingTask(EmpId).ToList();
            obj.ReviewTaskDataList = (from s in D2
                                      join p in db.tbl_PageNameMaster on s.PageNameId equals p.PageId into pj
                                      from p in pj.DefaultIfEmpty()
                                          // join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                      select new ReviewTaskData
                                      {
                                          EmpId = s.EmpId,
                                          EmpName = s.EmpName,
                                          ModuleName = s.ModuleName,
                                          SubModuleName = s.SubModuleName,
                                          Description = s.Description,
                                          DateOfStart = s.DateOfStart,
                                          CompetionDate = s.CompetionDate,
                                          RevisedCompletionDate = s.RevisedCompletionDate,
                                          ExpectedTime = s.ExpectedTime,
                                          ActulaTime = s.ActulaTime,
                                          IsLive = s.IsLive,
                                          IsTesting = s.IsTesting,
                                          LatestComment = s.LatestCommnet,
                                          TaskId = s.TaskId,
                                          TestingDate = s.TestingDate,
                                          PageName = s.PageName,
                                          PageNameId = s.PageNameId,
                                          IsMonthlyReport = s.IsMonthlyReport,
                                          PageNameDes = s.PageNameDec,
                                          PageFile = s.PageNameId == 0
                                                     ? (s.PageName != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + s.PageName : "")
                                                     : (p != null && p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : ""),

                                          // PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                          DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.TaskId)
                                                           select new DocumentList
                                                           {
                                                               DocId = q.DocumentId,
                                                               DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                           }).ToList(),
                                      }).ToList();
            return obj;
        }
        public string CreateUnAssignTask(int ModuleId, int SubModuleId, int PageNameId, string ExpectedTime, string TaskDescription, int? CreateBy, string Ip)
        {
            tbl_UnAssignTask objUnassign = new tbl_UnAssignTask();
            objUnassign.ModuleId = ModuleId;
            objUnassign.SubModuleId = SubModuleId;
            objUnassign.PageNameId = PageNameId;
            objUnassign.ExpectedTime = ExpectedTime;
            objUnassign.TaskDescription = TaskDescription;
            objUnassign.CreateBy = CreateBy;
            objUnassign.CreateDate = DateTime.Now;
            objUnassign.IpAddress = Ip;
            db.tbl_UnAssignTask.Add(objUnassign);
            db.SaveChanges();
            result = "Task Created Successfully";
            return result;
        }
        public string UpdateUnAssignTask(int UnAssignTaskId, int ModuleId, int SubModuleId, string TaskDescription, int? CreateBy, string Ip)
        {
            var D1 = db.tbl_UnAssignTask.Where(x => x.ModuleId == ModuleId && x.SubModuleId == SubModuleId && x.TaskDescription == TaskDescription && x.UnAssignTaskId == UnAssignTaskId).FirstOrDefault();
            if (D1 != null)
                result = "Task Already Exist";
            else
            {
                var Update = db.tbl_UnAssignTask.Where(x => x.UnAssignTaskId == UnAssignTaskId).FirstOrDefault();

                Update.ModuleId = ModuleId;
                Update.SubModuleId = SubModuleId;
                Update.TaskDescription = TaskDescription;
                Update.UpdateBy = CreateBy;
                Update.UpdateDate = DateTime.Now;
                Update.IpAddress = Ip;
                db.Entry(Update).State = EntityState.Modified;
                db.SaveChanges();
                result = "Task Updated Successfully";
            }

            return result;
        }
        public UnAssignTaskModel GetListUnAssignTask(int ModuleId)
        {
            UnAssignTaskModel obj = new UnAssignTaskModel();
            var List = db.Sp_GetUnassignTaskList(ModuleId).ToList();
            obj.UnAssignTaskDataList = (from s in List
                                        select new UnAssignTaskData
                                        {
                                            UnAssignTaskId = s.UnAssignTaskId,
                                            ModuleId = s.ModuleId,
                                            SubModuleId = s.SubModuleId,
                                            TaskDescription = s.TaskDescription,
                                            CreateDate = s.CreateDate,
                                            ModuleName = s.ModuleName,
                                            SubModuleName = s.SubModuleName,

                                        }).ToList();
            return obj;
        }

        #region Leave
        public LeaveModel GetLeave(int? EmpId)
        {
            var D1 = db.tbl_LeaveMaster.Where(x => x.EmpId == EmpId).OrderByDescending(x => x.CreateDate).ToList();
            LeaveModel obj = new LeaveModel();
            obj.LeaveDataList = (from s in D1
                                 select new LeaveData
                                 {
                                     LeaveId = s.LeaveId,
                                     LeaveFor = SharedDropDown.GetLeaveFor().Where(x => x.Value == s.LeaveFor.ToString()).Select(x => x.Text).FirstOrDefault(),
                                     LeaveType = SharedDropDown.GetLeaveType().Where(x => x.Value == s.LeaveType.ToString()).Select(x => x.Text).FirstOrDefault(),
                                     LeaveDate = Convert.ToDateTime(s.LeaveDate).ToString("dd/MM/yyyy"),
                                     LeaveRemark = s.Remark,
                                     LeaveComment = s.ApproveRejectCommnet,
                                     AppliedDate = Convert.ToDateTime(s.CreateDate).ToString("dd/MM/yyyy hh:mm tt"),
                                     ActionDate = s.AproveRejectOn == null ? null : Convert.ToDateTime(s.AproveRejectOn).ToString("dd/MM/yyyy hh:mm tt"),
                                     Status = (s.Status == 1 ? "Withdraw" : s.Status == 2 ? "Approved" : s.Status == 3 ? "Withdrow" : s.Status == 4 ? "Reject" : ""), // 1- Applied,2- Approve,3-Withdrow,4-Reject
                                     StatusId = s.Status,

                                 }).ToList();


            return obj;
        }
        public string CreateLeave(int? EmpId, int LeaveFor, int LeaveType, string LeaveFrom, string LeaveTo, string Remark, int? CreateBy, string IpAddress)
        {
            var strCurrentTime = DateTime.Now.TimeOfDay.ToString();
            DateTime dtr = Convert.ToDateTime(LeaveFrom + " " + strCurrentTime, culture);
            DateTime dtr1 = Convert.ToDateTime(LeaveFrom + " " + strCurrentTime, culture);
            DateTime dt = Convert.ToDateTime(LeaveTo + " " + strCurrentTime, culture);
            TimeSpan sp = dt - dtr;
            int nd = Convert.ToInt32(sp.TotalDays + 1);
            DateTime FromDate = Convert.ToDateTime(LeaveFrom, culture);
            DateTime ToDate = Convert.ToDateTime(LeaveTo, culture);
            for (int i = 0; i < nd; i++)
            {
                if (db.tbl_HolidayMaster.Where(x => DbFunctions.TruncateTime(x.HolidayDate) == DbFunctions.TruncateTime(dtr1) && x.HolidayType == 1).Count() == 0 && dtr1.DayOfWeek.ToString() != "Sunday")
                {
                    var Data = db.tbl_LeaveMaster.Where(x => DbFunctions.TruncateTime(x.LeaveDate) == DbFunctions.TruncateTime(dtr1) && x.EmpId == EmpId).FirstOrDefault();
                    if (Data != null)
                    {
                        if (Data.Status == 1 || Data.Status == 2)
                        {
                            return result = "Yor are already apllied leave on " + dtr1.ToString("dd/MM/yyyy");
                        }
                    }

                }
                dtr1 = dtr1.AddDays(01);
            }
            for (int i = 0; i < nd; i++)
            {
                if (db.tbl_HolidayMaster.Where(x => DbFunctions.TruncateTime(x.HolidayDate) == DbFunctions.TruncateTime(dtr) && x.HolidayType == 1).Count() == 0 && dtr.DayOfWeek.ToString() != "Sunday")
                {
                    var Data = db.tbl_LeaveMaster.Where(x => DbFunctions.TruncateTime(x.LeaveDate) == DbFunctions.TruncateTime(dtr) && x.EmpId == EmpId).FirstOrDefault();
                    if (Data == null || Data.Status == 3 || Data.Status == 4)
                    {
                        db.Sp_InsertLeave(EmpId, LeaveFor, LeaveType, dtr, Remark, CreateBy, IpAddress);
                        result = "Leave Applied Successfully";
                    }

                }
                dtr = dtr.AddDays(01);
            }

            #region Mail
            var d = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).FirstOrDefault();
            var d1 = db.tbl_UserDetail.Where(x => x.EmpId == d.ReportingManager).FirstOrDefault();
            var LeaveFor1 = LeaveFor;
            var LeaveType1 = LeaveType;
            var DayCount1 = sp.TotalDays;
            var From = FromDate.ToString("dd/MM/yyyy");
            var To = ToDate.ToString("dd/MM/yyyy");
            var Remark1 = Remark;
            var EmpName = SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(d.Title)) + " " + d.EmpName + " (Emp Id " + d.EmpCode + ")";
            var ReportingManager = d1.EmpName;
            var RepotManagerMailId = d1.OfficialEmailId;
            var EmpMailId = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();
            MailString.LeaveApplyMailString(LeaveFor, LeaveType, DayCount1, From, To, Remark, EmpName, ReportingManager, RepotManagerMailId, EmpMailId);

            using (var dbnew = new HRDataEntities())
            {
                string Message = "";
                var EmpName_new = dbnew.tbl_UserDetail.Where(x => x.EmpId == EmpId).FirstOrDefault();

                string Leave = "";

                if (LeaveFor == 1)
                    Leave = "Full Day";
                else if (LeaveFor == 2)
                    Leave = "First Half Day";
                else if (LeaveFor == 3)
                    Leave = "Second Half Day";

                if (DayCount1 == 1 || DayCount1 == Convert.ToDouble(0.5))
                {
                    if (EmpName_new.Title == 1)
                        Message = "Mr. " + EmpName_new.EmpName + " has applied leave for " + FromDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " (" + Leave + ")" + ".";
                    else if (EmpName_new.Title == 2)
                        Message = "Ms. " + EmpName_new.EmpName + " has applied leave for " + FromDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " (" + Leave + ")" + ".";
                    else if (EmpName_new.Title == 3)
                        Message = "Mrs. " + EmpName_new.EmpName + " has applied leave for " + FromDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " (" + Leave + ")" + ".";
                    else
                        Message = EmpName_new.EmpName + " has applied leave for " + FromDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " (" + Leave + ")" + ".";
                }
                else
                {
                    if (EmpName_new.Title == 1)
                        Message = "Mr. " + EmpName_new.EmpName + " has applied leave from " + FromDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " to " + ToDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " (" + Leave + ")";
                    else if (EmpName_new.Title == 2)
                        Message = "Ms. " + EmpName_new.EmpName + " has applied leave from " + FromDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " to " + ToDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " (" + Leave + ")";
                    else if (EmpName_new.Title == 3)
                        Message = "Mrs. " + EmpName_new.EmpName + " has applied leave from " + FromDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " to " + ToDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " (" + Leave + ")";
                    else
                        Message = EmpName_new.EmpName + " has applied leave from " + FromDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " to " + ToDate.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " (" + Leave + ")";
                }

                var SenderData = dbnew.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();

                var EmpRM = dbnew.tbl_UserDetail.Where(x => x.EmpId == EmpId).FirstOrDefault();
                var SenderData1 = dbnew.tbl_UserDetail.Where(x => x.EmpId == EmpRM.ReportingManager).FirstOrDefault();
                string adminToken = dbnew.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.TokenId).FirstOrDefault();
                PushAndroidNotication objp = new PushAndroidNotication();
                if (SenderData.TokenId != null)
                {
                    objp.GetPushNotficationHR(SenderData.TokenId, Message, "Apply Leave", "Leave");
                }
                if (SenderData1.TokenId != null && SenderData1.EmpId != SenderData.EmpId)
                {
                    objp.GetPushNotficationHR(SenderData1.TokenId, Message, "Apply Leave", "Leave");

                }
            }

            #endregion
            return result;
        }
        public string LeaveWithDraw(int LeaveIdUpdate, string WithDrawResaon, int? CreateBy)
        {
            var Data = db.tbl_LeaveMaster.Where(x => x.LeaveId == LeaveIdUpdate).FirstOrDefault();
            Data.Status = 3;
            Data.ApproveRejectCommnet = WithDrawResaon;
            Data.AproveRejectOn = DateTime.Now;
            Data.ApproveRejectBy = CreateBy;
            db.Entry(Data).State = EntityState.Modified;
            db.SaveChanges();
            result = "Leave Withdrow Sucessfully";
            return result;
        }
        #endregion

        public PickTaskModel GetPickTaskList(int? ModuleId)
        {
            PickTaskModel obj = new PickTaskModel();
            var D1 = db.Sp_GetListUnassignTask(ModuleId);
            obj.PickTaskDataList = (from s in D1
                                    select new PickTaskData
                                    {
                                        UnAssignTaskId = s.UnAssignTaskId,
                                        ModuleId = s.ModuleId,
                                        ModuleName = s.ModuleName,
                                        SubModuleId = s.SubModuleId,
                                        SubModuleName = s.SubModuleName,
                                        CreateDate = s.CreateDate,
                                        TaskDescription = s.TaskDescription,
                                        PageNameId = s.PageNameId,
                                        ExpectedTime = s.ExpectedTime,
                                    }).ToList();
            obj.ModuleId = ModuleId;
            return obj;
        }
        public string InsertPickTask(int UnAssignTaskId, int? EmpId, int? ModuleId, int SubModuleId, int PageNameId, string TaskDescription, string ExpecetedTime, int? CreateBy, string IpAddress)
        {
            db.Sp_InsertNewTaskFromUnassign(UnAssignTaskId, EmpId, ModuleId, SubModuleId, PageNameId, TaskDescription, ExpecetedTime, CreateBy, IpAddress);
            result = "Task Assign Successfully";
            return result;
        }

        //create abhishek
        public TaskReportForAdminModel TaskReportForAdmin(int EmpId, int SearchType)
        {
            TaskReportForAdminModel obj = new TaskReportForAdminModel();
            var D1 = db.Sp_GetTaskReportForAdminByStatus(EmpId, SearchType);
            obj.TaskReportForAdminList = (from s in D1
                                          join t in db.tbl_DailyWorkData.ToList() on s.TaskId equals t.WorkId
                                          //join p in db.tbl_PageNameMaster.ToList() on t.PageNameId equals p.PageId
                                          join p in db.tbl_PageNameMaster.ToList() on t.PageNameId equals p.PageId into pj
                                          from p in pj.DefaultIfEmpty()
                                          select new TaskReportForAdmin
                                          {
                                              TaskId = s.TaskId,
                                              EmpId = s.EmpId,
                                              EmpName = s.EmpName,
                                              Module = s.ModuleName,
                                              SubModule = s.SubModuleName,
                                              WorkDescription = s.Description,
                                              StartDate = s.DateOfStart,
                                              CompetionDate = s.CompetionDate,
                                              TestingDate = s.TestingDate,
                                              LiveDate = s.LiveDate,
                                              ExpectedTime = s.ExpectedTime,
                                              ActualTime = s.ActulaTime,
                                              LatestComment = s.LatestCommnet,
                                              PageName = p?.PageName ?? "",
                                              PageNameId = t.PageNameId,
                                              PageNameDes = t.PagenameDec,
                                              PageFile = t.PageNameId == 0
                                                    ? (p != null && p.PageName != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageName : "")
                                                    : (p != null && p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : ""),

                                              // PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",

                                          }).ToList();
            obj.EmpId = EmpId;
            obj.SearchType = SearchType;
            return obj;
        }




       
        #region MonthEndAttendanceReport
        public MonthEndAttendanceReportModel GetListAttendanceReport(int? EmpId)
        {
            int Month = DateTime.Now.AddMonths(-1).Month;
            int Year = DateTime.Now.AddMonths(-1).Year;
            if (!db.tbl_MonthEndAttendanceReport.Any(x => x.EmpId == EmpId && x.Month == Month && x.Year == Year))
            {
                var D1 = db.Sp_GetMonthlyReport_FortheMonthEnd(EmpId, Year, Month).ToList();
            }
            var D2 = db.tbl_MonthEndAttendanceReport.Where(x => x.EmpId == EmpId && x.Month == Month && x.Year == Year).ToList();
            MonthEndAttendanceReportModel obj = new MonthEndAttendanceReportModel();
            obj.MonthEndAttendanceReportDataList = (from s in D2
                                                    select new MonthEndAttendanceReportData
                                                    {
                                                        ReportId = s.ReportId,
                                                        EmpId = s.EmpId,
                                                        EmpName = s.EmpName,
                                                        WorkDate = Convert.ToDateTime(s.WorkDate, culture).ToString("dd/MM/yyyy"),
                                                        Location = s.WorkLocation,
                                                        FirstInTime = s.FirstInTime.ToString() == "00:00:00" ? null : s.FirstInTime.ToString(),
                                                        LastOutTime = s.LastOutTime.ToString() == "00:00:00" ? null : s.LastOutTime.ToString(),
                                                        LocationId = s.WorkLocationId,
                                                        InTimeGPSLocation = s.InTimeGPSLocation,
                                                        OutTimeGPSLocation = s.OutTimeGPSLocation,
                                                        TimeSpent = s.TimeSpent.ToString() == "00:00:00" ? null : s.TimeSpent.ToString(),
                                                        SystemStatus = s.SystemStatus,
                                                        StatusByRM = s.RMStatus,
                                                        StatusByEmp = s.StatusByEmployee,
                                                        StatusByAdmin = s.AdminStatus,
                                                        IsMultipleInTime = s.IsMultipleInTime
                                                    }).ToList();
            obj.MoreCheck = 0;
            obj.TotalDay = obj.MonthEndAttendanceReportDataList.Count();
            obj.FullDay = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Full Day").Count();
            obj.HalfDay = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Half Day").Count();
            obj.Holiday = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Holiday").Count();
            obj.Leave = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Leave").Count();
            obj.Sunday = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Sunday").Count();
            obj.Absent = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Absent").Count();
            var MonthlyComments = db.tbl_MonthEndAttendanceReportComment.Where(x => x.Month == Month && x.Year == Year && x.EmpId == EmpId).OrderByDescending(x => x.CommentDate).ToList();
            obj.CommentDataList = (from s in MonthlyComments
                                   select new CommentData
                                   {
                                       Comment = s.Comment,
                                       CommentDate = Convert.ToDateTime(s.CommentDate, culture).ToString("dd/MM/yyyy hh:mm tt"),
                                       CommnetBy = db.tbl_UserDetail.Where(x => x.EmpId == s.CommentByEmpId).Select(x => x.EmpName).FirstOrDefault(),
                                       CommnetByPerson = s.CommentBy
                                   }).ToList();
            var Ab = db.tbl_MonthEndAttendanceReportStaus.Where(x => x.Year == Year && x.Month == Month && x.EmpId == EmpId).FirstOrDefault();
            if (Ab != null && Ab.StatusByEmpId == "Forword")
                obj.IsSentToRM = 1;
            return obj;
        }

        public string PostAttendanceReport(MonthEndAttendanceReportModel obj, int? EmpId, string IpAddress)
        {
            for (int i = 0; i < obj.MonthEndAttendanceReportDataList.Count; i++)
            {
                int ReportId = obj.MonthEndAttendanceReportDataList[i].ReportId;
                var d1 = db.tbl_MonthEndAttendanceReport.Where(x => x.ReportId == ReportId).FirstOrDefault();
                if (obj.MonthEndAttendanceReportDataList[i].StatusByEmp != null)
                {
                    d1.StatusByEmployee = obj.MonthEndAttendanceReportDataList[i].StatusByEmp;
                }
                db.Entry(d1).State = EntityState.Modified;
                db.SaveChanges();

            }
            int Month = DateTime.Now.AddMonths(-1).Month;
            int Year = DateTime.Now.AddMonths(-1).Year;
            var D3 = db.tbl_MonthEndAttendanceReportStaus.Where(x => x.EmpId == EmpId && x.Year == Year && x.Month == Month).FirstOrDefault();
            if (D3 == null)
            {
                tbl_MonthEndAttendanceReportStaus In = new tbl_MonthEndAttendanceReportStaus();
                In.EmpId = EmpId;
                In.Month = Month;
                In.Year = Year;
                In.StatusByEmpId = "Forword";
                In.CreateDate = DateTime.Now;
                In.IpAddress = IpAddress;
                In.StatusByRM = "Pending Forword";
                db.tbl_MonthEndAttendanceReportStaus.Add(In);
            }
            else
            {
                D3.StatusByEmpId = "Forword";
                D3.StatusByRM = "Pending Forword";
                db.Entry(D3).State = EntityState.Modified;
            }
            string MonthName = SharedDropDown.GetMonth().Where(x => x.Value == Month.ToString()).Select(x => x.Text).FirstOrDefault() + "  " + Year.ToString();
            //var EmpDetail = helpObj.GetEmpDetailById(UserEntity.UserID);
            //MailString.MonthEndAttendanceSentByEmployee(MonthName, EmpDetail.TodayDateTime, EmpDetail.EmpName, EmpDetail.ReportingManagerName, EmpDetail.ReportingManagerMailId, EmpDetail.EmailId, EmpDetail.EmpCode);
            db.SaveChanges();
            tbl_MonthEndAttendanceReportComment InObj = new tbl_MonthEndAttendanceReportComment();
            InObj.EmpId = EmpId;
            InObj.Month = DateTime.Now.AddMonths(-1).Month;
            InObj.Year = DateTime.Now.AddMonths(-1).Year;
            InObj.Comment = obj.Comment;
            InObj.CommentDate = DateTime.Now;
            InObj.CommentBy = "Employee";
            InObj.CommentByEmpId = EmpId;
            db.tbl_MonthEndAttendanceReportComment.Add(InObj);
            db.SaveChanges();
            result = "Attendance report sent to repoting manager successfully";
            return result;
        }
        #endregion
        #region MonthEndAttendanceReportRM
        public MonthEndAttendanceReportModel GetMonthEndAttendanceReportRM(MonthEndAttendanceReportModel obj, int? EmpId)
        {
            obj.Month = obj.Month == 0 ? System.DateTime.Now.AddMonths(-1).Month : obj.Month;
            obj.Year = obj.Year == 0 ? System.DateTime.Now.AddMonths(-1).Year : obj.Year;

            var D1 = db.tbl_MonthEndAttendanceReport.Where(x => x.EmpId == obj.EmpId && x.Year == obj.Year && x.Month == obj.Month).ToList();
            obj.MonthEndAttendanceReportDataList = (from s in D1
                                                    select new MonthEndAttendanceReportData
                                                    {
                                                        ReportId = s.ReportId,
                                                        EmpId = s.EmpId,
                                                        EmpName = s.EmpName,
                                                        WorkDate = Convert.ToDateTime(s.WorkDate, culture).ToString("dd/MM/yyyy"),
                                                        Location = s.WorkLocation,
                                                        FirstInTime = s.FirstInTime.ToString() == "00:00:00" ? null : s.FirstInTime.ToString(),
                                                        LastOutTime = s.LastOutTime.ToString() == "00:00:00" ? null : s.LastOutTime.ToString(),
                                                        LocationId = s.WorkLocationId,
                                                        InTimeGPSLocation = s.InTimeGPSLocation,
                                                        OutTimeGPSLocation = s.OutTimeGPSLocation,
                                                        TimeSpent = s.TimeSpent.ToString() == "00:00:00" ? null : s.TimeSpent.ToString(),
                                                        SystemStatus = s.SystemStatus,
                                                        StatusByRM = s.RMStatus,
                                                        StatusByEmp = s.StatusByEmployee,
                                                        StatusByAdmin = s.AdminStatus,
                                                        IsMultipleInTime = s.IsMultipleInTime
                                                    }).ToList();
            obj.MoreCheck = 0;
            var D2 = db.tbl_MonthEndAttendanceReportComment.Where(x => x.Month == obj.Month && x.Year == obj.Year && x.EmpId == obj.EmpId).OrderByDescending(x => x.CommentDate).ToList();
            obj.CommentDataList = (from s in D2
                                   select new CommentData
                                   {
                                       Comment = s.Comment,
                                       CommentDate = Convert.ToDateTime(s.CommentDate).ToString("dd/MM/yyyy hh:mm tt"),
                                       CommnetBy = db.tbl_UserDetail.Where(x => x.EmpId == s.CommentByEmpId).Select(x => x.EmpName).FirstOrDefault(),

                                   }).ToList();
            obj.TotalDay = obj.MonthEndAttendanceReportDataList.Count();
            obj.FullDay = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Full Day").Count();
            obj.HalfDay = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Half Day").Count();
            obj.Holiday = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Holiday").Count();
            obj.Leave = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Leave").Count();
            obj.Sunday = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Sunday").Count();
            obj.Absent = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Absent").Count();
            return obj;
        }
        #endregion
        #region Sales Book
        public List<HSN_CodeE> GetHSNCode(int FinYear, int? Month)
        {
            var parameters = new object[] { FinYear, Month };
            var Result = db.Database.SqlQuery<HSN_CodeE>("Sp_GetHSNCode {0},{1}", parameters).ToList();
            return Result;
        }
        public List<SateOfSupplyE> GetSateOfSupply()
        {
            var Result = db.Database.SqlQuery<SateOfSupplyE>("Sp_GetSateOfSupply").ToList();
            return Result;
        }
        public List<QuantityTypeE> GetQuantityType()
        {
            var Result = db.Database.SqlQuery<QuantityTypeE>("Sp_GetQuantityType").ToList();
            return Result;
        }
        public List<SalesBookModel> GetClientDetails(string ClientDetail)
        {
            var parameters = new object[] { ClientDetail };
            var Result = db.Database.SqlQuery<SalesBookModel>("Sp_GetClientDetails {0}", parameters).ToList();
            return Result;
        }
        public SalesBookModel GetSalesBookDetails(SalesBookModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.SearchClientDetail, obj.SearchHSN_Code };
            obj.SalesBookDetailsList = db.Database.SqlQuery<SalesBookEList>("Sp_GetSalesBookDetail {0},{1},{2},{3}", parameters).ToList();
            return obj;
        }
        public SalesBookModel GetSalesBookForUpdate(int SaleBookId)
        {
            var parameters = new object[] { SaleBookId };
            SalesBookModel obj = new SalesBookModel();
            var data = db.Database.SqlQuery<SalesBookModel>("Sp_GetSalesBookForUpdate {0}", parameters).FirstOrDefault();
            obj.SaleBookId = data.SaleBookId;
            obj.ClientId = data.ClientId;
            obj.ClientDetail = data.ClientDetail;
            obj.SalesDate = data.SalesDate;
            obj.SalesDate_Txt = data.SalesDate_Txt;
            obj.BillNo = data.BillNo;
            obj.ConsolidateBillNo = data.ConsolidateBillNo;
            obj.ForTheYearBillNo = data.ForTheYearBillNo;
            obj.ReportingBillNo = data.ReportingBillNo;
            obj.HSN_Code = data.HSN_Code;
            obj.BaseAmount = data.BaseAmount;
            obj.IGST_Tax = data.IGST_Tax;
            obj.CGST_Tax = data.CGST_Tax;
            obj.SGST_Tax = data.SGST_Tax;
            obj.IGST_Amount = data.IGST_Amount;
            obj.CGST_Amount = data.CGST_Amount;
            obj.SGST_Amount = data.SGST_Amount;
            obj.TotalAmount = data.TotalAmount;
            obj.OrderNo = data.OrderNo;
            obj.OrderDate = data.OrderDate;
            obj.OrderDate_Txt = data.OrderDate_Txt;
            obj.SateOfSupplyId = data.SateOfSupplyId;
            obj.QuantityTypeId = data.QuantityTypeId;
            obj.Quantity = data.Quantity;
            return obj;
        }
        public string UpdateSalesBook(SalesBookModel obj, int CreateBy, string IPAddress)
        {
            if (obj.SalesDate_Txt != null && obj.SalesDate_Txt != "dd/mm/yyyy")
                obj.SalesDate = Convert.ToDateTime(obj.SalesDate_Txt, culture);
            if (obj.OrderDate_Txt != null && obj.OrderDate_Txt != "dd/mm/yyyy")
                obj.OrderDate = Convert.ToDateTime(obj.OrderDate_Txt, culture);
            var parameters = new object[] { obj.SaleBookId,obj.ClientId,obj.SalesDate,obj.BillNo,obj.ConsolidateBillNo,obj.ForTheYearBillNo,obj.ReportingBillNo,obj.HSN_Code,obj.BaseAmount,obj.IGST_Tax,obj.CGST_Tax,
                obj.SGST_Tax,obj.IGST_Amount,obj.CGST_Amount,obj.SGST_Amount,obj.TotalAmount,obj.OrderNo,obj.OrderDate,obj.SateOfSupplyId,obj.QuantityTypeId,
                obj.Quantity,CreateBy,IPAddress};

            var data = db.Database.SqlQuery<int>("Sp_UpdateSalesBook {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22}", parameters).FirstOrDefault();

            result = "Update Successfully";
            return result;
        }
        public bool ExistsBillNo(string BillNo, int SaleBookId)
        {
            bool exists = false;
            if (SaleBookId == 0)
            {
                var parameters = new object[] { BillNo };
                var data = db.Database.SqlQuery<int>("select count(*) from tbl_SaleBook where BillNo={0}", parameters).FirstOrDefault();
                if (data != 0)
                    exists = true;
            }
            else
            {
                var parameters = new object[] { BillNo, SaleBookId };
                var data = db.Database.SqlQuery<int>("select count(*) from tbl_SaleBook where BillNo={0} and SaleBookId<>{1}", parameters).FirstOrDefault();
                if (data != 0)
                    exists = true;
            }
            return exists;
        }
        #endregion

        #region
        public List<GetAccountHeadA> GetAccountHead()
        {
            var Result = db.Database.SqlQuery<GetAccountHeadA>("Sp_GetAccountHead").ToList();
            return Result;
        }

        public List<SalesBookModel> GetExpenseDetails(string ClientDetail)
        {
            var parameters = new object[] { ClientDetail };
            var Result = db.Database.SqlQuery<SalesBookModel>("Sp_GetClientDetails {0}", parameters).ToList();
            return Result;
        }
        public List<DocumentTypeIdList> GetDocumentTypeId()
        {
            var Result = db.Database.SqlQuery<DocumentTypeIdList>("Sp_GetDocumentType_OB").ToList();
            return Result;
        }

        #endregion
        #region Ticket Master
        public UpdateStatusE InsertTicket(TicketModel obj, string IpAddress, int CreateBy, string UpdationType, string Url_Scheme, string Url_Authority)
        {
            UpdateStatusE objR = new UpdateStatusE();
            tbl_TicketDetail objinsert = new tbl_TicketDetail();

            var parameter = new object[] { obj.ProjectId, obj.CommunicationModeId };
            string TicketNumber = db.Database.SqlQuery<string>("Sp_GetTicketNumber {0},{1}", parameter).FirstOrDefault();

            objinsert.TicketNumber = TicketNumber;
            objinsert.CommunicationModeId = obj.CommunicationModeId;
            objinsert.ProjectId = obj.ProjectId;
            objinsert.RequestFromId = obj.RequestFromId;
            objinsert.UserName = obj.UserName;
            objinsert.EmailID = obj.EmailID;
            if (!string.IsNullOrEmpty(obj.MobileNo))
            {
                try
                {
                    objinsert.MobileNo = Convert.ToInt64(obj.MobileNo);
                }
                catch
                {
                    objR.Result = false;
                    objR.MsgType = "MobileNo";
                    objR.Message = "Mobile No not Currect";
                    return objR;
                }
            }
            objinsert.OfficeId = obj.OfficeId;
            objinsert.OfficeName = obj.OfficeName;
            objinsert.Subject = obj.Subject;
            if (!string.IsNullOrEmpty(obj.CommunicationTime))
            {
                try
                {
                    objinsert.CommunicationTime = Convert.ToDateTime(obj.CommunicationTime, culture);
                }
                catch
                {
                    objR.Result = false;
                    objR.MsgType = "CommunicationTime";
                    objR.Message = "Communication Time not Currect";
                    return objR;
                }
            }
            objinsert.Description = obj.Description;
            objinsert.Attachment = obj.Attachment;
            objinsert.AssignId = obj.AssignId;
            objinsert.Status = "Open";
            objinsert.Createby = CreateBy;
            objinsert.CreateDate = DateTime.Now;
            objinsert.IPAddress = IpAddress;
            if (UpdationType == "I")
            {
                db.tbl_TicketDetail.Add(objinsert);
                db.SaveChanges();
                int TicketId = db.tbl_TicketDetail.Max(x => x.TicketId);
                if (!string.IsNullOrEmpty(obj.EmailID))
                {
                    #region Mail Formatting
                    using (var ddb = new HRDataEntities())
                    {
                        string Subject = "";
                        if (string.IsNullOrEmpty(obj.Subject))
                            Subject = "Id: " + TicketNumber + " - Open";
                        else
                            Subject = "Id: " + TicketNumber + " - " + obj.Subject + " - Open";
                        string Strtable = "";
                        Strtable += "<table>";
                        Strtable += "<tr><td>Dear Sir/Madam,</td></tr>";
                        Strtable += "<tr><td style='padding:5px;'></td></tr>";
                        Strtable += "<tr><td>Greetings from Support Team.</td></tr>";
                        Strtable += "<tr><td style='padding:5px;'></td></tr>";
                        if (string.IsNullOrEmpty(obj.Subject))
                            Strtable += "<tr><td>We have registered your concern vide ref no. " + TicketNumber + "</td></tr>";
                        else
                            Strtable += "<tr><td>We have registered your concern vide ref no. " + TicketNumber + " regarding " + obj.Subject + "</td></tr>";
                        Strtable += "<tr><td style='padding:5px;'></td></tr>";
                        Strtable += "<tr><td><i>" + obj.Description + "</i></td></tr>";
                        if (!string.IsNullOrEmpty(obj.Attachment))
                        {
                            List<string> AttachmentList = new List<string>();
                            if (!string.IsNullOrEmpty(obj.Attachment))
                            {
                                string[] S_Attachment = obj.Attachment.Split(',');
                                foreach (string Attachment in S_Attachment)
                                {
                                    AttachmentList.Add(Attachment);
                                }
                            }
                            if (AttachmentList.Count == 1)
                            {
                                Strtable += "<tr><td style='padding:5px;'></td></tr>";
                                string AttachmentPath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Ticket + "\\" + AttachmentList[0];
                                Strtable += "<tr><td><a href=" + AttachmentPath + " style='color:blue;' target='_blank' download='download'>Click here to download attachment</a></td></tr>";
                            }
                            else
                            {
                                Strtable += "<tr><td style='padding:5px;'></td></tr>";

                                Strtable += "<tr><td>Click here to download attachment";
                                for (int x = 0; x <= AttachmentList.Count - 1; x++)
                                {
                                    string AttachmentPath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Ticket + "\\" + AttachmentList[x];
                                    Strtable += "&nbsp;<a href=" + AttachmentPath + " style='color:blue;' target='_blank' download='download'>File " + (x + 1) + "</a>";
                                }
                                Strtable += "</td></tr>";
                            }
                        }
                        Strtable += "<tr><td style='padding:5px;'></td></tr>";
                        Strtable += "<tr><td>Please mention this reference no in case of any further query.</td></tr>";
                        Strtable += "<tr><td style='padding:5px;'></td></tr>";
                        Strtable += "<tr><td>Regards,</td></tr>";
                        Strtable += "<tr><td>Support Team</td></tr>";
                        Strtable += "<tr><td style='padding:5px;'></td></tr>";
                        Strtable += "<tr><td><i>This is a system generated email.</i></td></tr>";
                        Strtable += "</table>";
                        var MainSender = new MailingUtility();
                        List<string> strcc = new List<string>();
                        List<string> lstto = new List<string>();
                        if (!string.IsNullOrEmpty(obj.EmailID))
                        {
                            lstto.Add(obj.EmailID);
                        }

                        MainSender.Send(lstto, strcc, Subject, Strtable, true, obj.RequestFromId);

                        tbl_TicketCommunicationMaintainEmail objinsert1 = new tbl_TicketCommunicationMaintainEmail();
                        objinsert1.TicketId = TicketId;
                        objinsert1.Subject = Subject;
                        objinsert1.Contents = Strtable.ToString();
                        objinsert1.SendTo = obj.EmailID;
                        objinsert1.SendBy = CreateBy;
                        objinsert1.SendDate = DateTime.Now;
                        objinsert1.IPAddress = IpAddress;
                        ddb.tbl_TicketCommunicationMaintainEmail.Add(objinsert1);

                        ddb.SaveChanges();
                    }
                    #endregion
                }
                using (var ddb = new HRDataEntities())
                {
                    string Url = "/Common/TicketReply?ProjectId=" + obj.ProjectId + "&SearchStatus=Open&TicketId=" + TicketId + "&ByMailUrl=Yes";
                    string encryptedUrl = Url_Scheme + "://" + Url_Authority + QueryStringModule.Encrypt(Url);

                    #region Assign Mail
                    string Subject_Assign = "";
                    if (string.IsNullOrEmpty(obj.Subject))
                        Subject_Assign = "Id: " + TicketNumber + " - Open";
                    else
                        Subject_Assign = "Id: " + TicketNumber + " - " + obj.Subject + " - Open";
                    string Strtable_Assign = "";
                    Strtable_Assign += "<table>";
                    Strtable_Assign += "<tr><td>Dear Sir/Madam,</td></tr>";
                    Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                    Strtable_Assign += "<tr><td>Greetings from Support Team.</td></tr>";
                    Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                    if (string.IsNullOrEmpty(obj.Subject))
                        Strtable_Assign += "<tr><td>A communication is assigned to you having ref no. " + TicketNumber + "</td></tr>";
                    else
                        Strtable_Assign += "<tr><td>A communication is assigned to you having ref no. " + TicketNumber + " regarding " + obj.Subject + "</td></tr>";
                    Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                    Strtable_Assign += "<tr><td><i>" + obj.Description + "</i></td></tr>";
                    if (!string.IsNullOrEmpty(obj.Attachment))
                    {
                        List<string> AttachmentList = new List<string>();
                        if (!string.IsNullOrEmpty(obj.Attachment))
                        {
                            string[] S_Attachment = obj.Attachment.Split(',');
                            foreach (string Attachment in S_Attachment)
                            {
                                AttachmentList.Add(Attachment);
                            }
                        }
                        if (AttachmentList.Count == 1)
                        {
                            Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                            string AttachmentPath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Ticket + "\\" + AttachmentList[0];
                            Strtable_Assign += "<tr><td><a href=" + AttachmentPath + " style='color:blue;' target='_blank' download='download'>Click here to download attachment</a></td></tr>";
                        }
                        else
                        {
                            Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";

                            Strtable_Assign += "<tr><td>Click here to download attachment";
                            for (int x = 0; x <= AttachmentList.Count - 1; x++)
                            {
                                string AttachmentPath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Ticket + "\\" + AttachmentList[x];
                                Strtable_Assign += "&nbsp;<a href=" + AttachmentPath + " style='color:blue;' target='_blank' download='download'>File " + (x + 1) + "</a>";
                            }
                            Strtable_Assign += "</td></tr>";
                        }
                    }
                    Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                    Strtable_Assign += "<tr><td><a href=" + encryptedUrl + " style='color:blue;' target='_blank'>Click here to take your action</a></td></tr>";

                    Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                    Strtable_Assign += "<tr><td>Please mention this reference no in case of any further query.</td></tr>";
                    Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                    Strtable_Assign += "<tr><td>Regards,</td></tr>";
                    Strtable_Assign += "<tr><td>Support Team</td></tr>";
                    Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                    Strtable_Assign += "<tr><td><i>This is a system generated email.</i></td></tr>";
                    Strtable_Assign += "</table>";
                    var MainSender_Assign = new MailingUtility();
                    List<string> strcc_Assign = new List<string>();
                    List<string> lstto_Assign = new List<string>();

                    var parameter_1 = new object[] { obj.AssignId };
                    var TicketAssignEmailId = db.Database.SqlQuery<string>("Sp_GetTicketAssignEmailId {0}", parameter_1).ToList();
                    foreach (var EmailID in TicketAssignEmailId)
                    {
                        if (!string.IsNullOrEmpty(EmailID))
                        {
                            lstto_Assign.Add(EmailID);
                        }
                    }
                    if (lstto_Assign.Count != 0)
                    {
                        MainSender_Assign.Send(lstto_Assign, strcc_Assign, Subject_Assign, Strtable_Assign, true, null);

                        var ToMailIds = new StringBuilder();
                        foreach (string strTo in lstto_Assign)
                        {
                            ToMailIds.Append(strTo + ",");
                        }
                        var ToMailIds_S = "";
                        if (ToMailIds.ToString() != "")
                        {
                            ToMailIds_S = ToMailIds.ToString().Substring(0, ToMailIds.Length - 1);
                        }
                        tbl_TicketCommunicationMaintainEmail objinsert2 = new tbl_TicketCommunicationMaintainEmail();
                        objinsert2.TicketId = TicketId;
                        objinsert2.Subject = Subject_Assign;
                        objinsert2.Contents = Strtable_Assign.ToString();
                        objinsert2.SendTo = ToMailIds_S;
                        objinsert2.SendBy = CreateBy;
                        objinsert2.SendDate = DateTime.Now;
                        objinsert2.IPAddress = IpAddress;
                        ddb.tbl_TicketCommunicationMaintainEmail.Add(objinsert2);
                        ddb.SaveChanges();
                    }
                    #endregion
                }
            }
            objR.Result = true;
            objR.MsgType = "Success";
            objR.Message = "Ticket Added Successfully";
            return objR;
        }
        public UpdateStatusE ReOpenTicket(TicketModel obj, string IpAddress, int CreateBy, string UpdationType)
        {
            UpdateStatusE objR = new UpdateStatusE();

            var tt = db.tbl_TicketDetail.Where(x => x.TicketId == obj.TicketId).FirstOrDefault();
            if (UpdationType == "R")
            {
                tbl_TicketDetailHistory objh = new tbl_TicketDetailHistory();
                objh.TicketId = tt.TicketId;
                objh.TicketNumber = tt.TicketNumber;
                objh.CommunicationModeId = tt.CommunicationModeId;
                objh.ProjectId = tt.ProjectId;
                objh.UserName = tt.UserName;
                objh.EmailID = tt.EmailID;
                objh.MobileNo = tt.MobileNo;
                objh.OfficeId = tt.OfficeId;
                objh.OfficeName = tt.OfficeName;
                objh.Subject = tt.Subject;
                objh.CommunicationTime = tt.CommunicationTime;
                objh.Description = tt.Description;
                objh.Attachment = tt.Attachment;
                objh.AssignId = tt.AssignId;
                objh.Status = tt.Status;
                objh.Createby = tt.Createby;
                objh.CreateDate = tt.CreateDate;
                objh.UpdateBy = CreateBy;
                objh.UpdateOn = DateTime.Now;
                objh.IPAddress = IpAddress;
                db.tbl_TicketDetailHistory.Add(objh);
            }
            if (!string.IsNullOrEmpty(obj.CommunicationTime))
            {
                try
                {
                    tt.CommunicationTime = Convert.ToDateTime(obj.CommunicationTime, culture);
                }
                catch
                {
                    objR.Result = false;
                    objR.MsgType = "CommunicationTime";
                    objR.Message = "Communication Time not Currect";
                    return objR;
                }
            }

            if (UpdationType == "R")
            {
                tbl_TicketReOpenHistory objrr1 = new tbl_TicketReOpenHistory();
                objrr1.TicketId = obj.TicketId;
                objrr1.CommunicationTime = tt.CommunicationTime;
                objrr1.Description = obj.Description;
                objrr1.Attachment = tt.Attachment;
                objrr1.AssignId = tt.AssignId;
                objrr1.Status = "ReOpen";
                objrr1.Createby = CreateBy;
                objrr1.CreateDate = DateTime.Now;
                objrr1.IPAddress = IpAddress;
                db.tbl_TicketReOpenHistory.Add(objrr1);

                tt.Status = "Open";
                //tt.Description = obj.Description;
                tt.UpdateBy = CreateBy;
                tt.UpdateOn = DateTime.Now;
                tt.IPAddress = IpAddress;
                db.SaveChanges();
            }
            objR.Result = true;
            objR.MsgType = "Success";
            objR.Message = "Ticket Re Open Successfully";
            return objR;
        }
        public TicketModel GetTicketListWithUser(string Status, int? EmpId, int TicketId)
        {
            TicketModel obj = new TicketModel();
            obj.Status = Status;
            var parameter = new object[] { Status, EmpId };
            var List = db.Database.SqlQuery<TicketData>("Sp_GetListOfTicket_UserWise {0},{1}", parameter).ToList();

            obj.TicketDataList = (from s in List.Where(x => (TicketId == 0 || x.TicketId == TicketId))
                                  select new TicketData
                                  {
                                      TicketId = s.TicketId,
                                      TicketNumber = s.TicketNumber,
                                      CommunicationModeId = s.CommunicationModeId,
                                      CommunicationMode = s.CommunicationMode,
                                      ProjectId = s.ProjectId,
                                      ProjectName = s.ProjectName,
                                      UserName = s.UserName,
                                      EmailID = s.EmailID,
                                      MobileNo = s.MobileNo,
                                      OfficeId = s.OfficeId,
                                      OfficeName = s.OfficeName,
                                      Subject = s.Subject,
                                      CommunicationTime = s.CommunicationTime,
                                      Description = s.Description,
                                      Attachment = s.Attachment,
                                      AssignId = s.AssignId,
                                      AssignEmployee = s.AssignEmployee,
                                      Status = s.Status,
                                      LastReply = s.LastReply,
                                      CreateBy = s.CreateBy,
                                      RequestFrom = s.RequestFrom
                                  }).ToList();
            return obj;
        }
        public List<SelectListItem> GetCommunicationMode()
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_TicketCommunicationModeMaster.OrderBy(x => x.CommunicationMode)
                       select new SelectListItem
                       {
                           Value = s.CommunicationModeId.ToString(),
                           Text = s.CommunicationMode,
                       }).ToList();
            return EmpList;
        }
        public List<SelectListItem> GetTicketProject(int ProjectId)
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_TicketProjectMaster.OrderBy(x => x.ProjectName)
                       select new SelectListItem
                       {
                           Value = s.ProjectId.ToString(),
                           Text = s.ProjectName,
                           Selected = s.ProjectId == ProjectId ? true : false,
                       }).ToList();
            return EmpList;
        }
        public List<TicketReplyE> GetTicketReplyDetails(int TicketId)
        {
            List<TicketReplyE> objComment = new List<TicketReplyE>();
            var parameter = new object[] { TicketId };
            objComment = (from s in db.Database.SqlQuery<TicketReplyE>("Sp_GetTicketReplyDetails {0}", parameter).ToList()
                          select new TicketReplyE
                          {
                              TrackId = s.TrackId,
                              ReplyBy = s.ReplyBy,
                              ReplyOn = s.ReplyOn,
                              Description = s.Description,
                              Attachment = s.Attachment,
                              SendEmail = s.SendEmail
                          }).ToList();
            return objComment;
        }
        public TicketModel GetTicketListForPendency(int? ProjectId, string SearchStatus, int? EmpId, int AllPendency, int SearchAssignId, int TicketId)
        {
            TicketModel obj = new TicketModel();
            obj.AllPendency = AllPendency;
            obj.SearchAssignId = SearchAssignId;
            var parameter = new object[] { ProjectId, SearchStatus, EmpId, AllPendency, SearchAssignId };
            var List = db.Database.SqlQuery<TicketData>("Sp_GetListOfTicket_ForPendency {0},{1},{2},{3},{4}", parameter).ToList();

            obj.TicketDataList = (from s in List.Where(x => (TicketId == 0 || x.TicketId == TicketId))
                                  select new TicketData
                                  {
                                      TicketId = s.TicketId,
                                      TicketNumber = s.TicketNumber,
                                      CommunicationModeId = s.CommunicationModeId,
                                      CommunicationMode = s.CommunicationMode,
                                      ProjectId = s.ProjectId,
                                      ProjectName = s.ProjectName,
                                      UserName = s.UserName,
                                      EmailID = s.EmailID,
                                      MobileNo = s.MobileNo,
                                      OfficeId = s.OfficeId,
                                      OfficeName = s.OfficeName,
                                      Subject = s.Subject,
                                      CommunicationTime = s.CommunicationTime,
                                      Description = s.Description,
                                      Attachment = s.Attachment,
                                      AssignId = s.AssignId,
                                      AssignEmployee = s.AssignEmployee,
                                      Status = s.Status,
                                      LastReply = s.LastReply,
                                      CreateBy = s.CreateBy,
                                      RequestFrom = s.RequestFrom
                                  }).ToList();
            return obj;
        }
        public UpdateStatusE InsertTicketReply(TicketModel obj, string IpAddress, int CreateBy)
        {
            UpdateStatusE objR = new UpdateStatusE();

            var tt = db.tbl_TicketDetail.Where(x => x.TicketId == obj.TicketId).FirstOrDefault();
            tbl_TicketDetailHistory objh = new tbl_TicketDetailHistory();
            objh.TicketId = tt.TicketId;
            objh.TicketNumber = tt.TicketNumber;
            objh.CommunicationModeId = tt.CommunicationModeId;
            objh.ProjectId = tt.ProjectId;
            objh.UserName = tt.UserName;
            objh.EmailID = tt.EmailID;
            objh.MobileNo = tt.MobileNo;
            objh.OfficeId = tt.OfficeId;
            objh.OfficeName = tt.OfficeName;
            objh.Subject = tt.Subject;
            objh.CommunicationTime = tt.CommunicationTime;
            objh.Description = tt.Description;
            objh.Attachment = tt.Attachment;
            objh.AssignId = tt.AssignId;
            objh.Status = tt.Status;
            objh.Createby = tt.Createby;
            objh.CreateDate = tt.CreateDate;
            objh.UpdateBy = CreateBy;
            objh.UpdateOn = DateTime.Now;
            objh.IPAddress = IpAddress;
            db.tbl_TicketDetailHistory.Add(objh);

            tt.Status = obj.Status;

            tbl_TicketReply objinsert = new tbl_TicketReply();
            objinsert.TicketId = obj.TicketId;
            objinsert.Description = obj.Description;
            objinsert.Attachment = obj.Attachment;
            objinsert.SendEmail = obj.SendEmail;
            objinsert.CreatedBy = CreateBy;
            objinsert.CreateDate = DateTime.Now;
            objinsert.IPAddress = IpAddress;
            db.tbl_TicketReply.Add(objinsert);

            db.SaveChanges();

            objR.Result = true;
            objR.MsgType = "Success";
            objR.Message = "Ticket Reply Successfully";
            return objR;
        }
        public UpdateStatusE InsertTicketReplyMail(int TicketId, string Subject, string Contents, string EmailID, string IpAddress, int CreateBy)
        {
            UpdateStatusE objR = new UpdateStatusE();

            tbl_TicketCommunicationMaintainEmail objinsert = new tbl_TicketCommunicationMaintainEmail();
            objinsert.TicketId = TicketId;
            objinsert.Subject = Subject;
            objinsert.Contents = Contents;
            objinsert.SendTo = EmailID;
            objinsert.SendBy = CreateBy;
            objinsert.SendDate = DateTime.Now;
            objinsert.IPAddress = IpAddress;
            db.tbl_TicketCommunicationMaintainEmail.Add(objinsert);

            db.SaveChanges();

            objR.Result = true;
            objR.MsgType = "Success";
            objR.Message = "Email maintain successfully";
            return objR;
        }
        public TicketModel GetTicketListForAll(string BtnSearch, int? ProjectId, string SearchStatus, int? EmpId, int AllPendency, int SearchAssignId)
        {
            TicketModel obj = new TicketModel();
            obj.AllPendency = AllPendency;
            obj.SearchAssignId = SearchAssignId;
            if (BtnSearch == "Search")
            {
                var parameter = new object[] { ProjectId, SearchStatus, EmpId, AllPendency, SearchAssignId };
                var List = db.Database.SqlQuery<TicketData>("Sp_GetListOfTicket_ForAll {0},{1},{2},{3},{4}", parameter).ToList();

                obj.TicketDataList = (from s in List
                                      select new TicketData
                                      {
                                          TicketId = s.TicketId,
                                          TicketNumber = s.TicketNumber,
                                          CommunicationModeId = s.CommunicationModeId,
                                          CommunicationMode = s.CommunicationMode,
                                          ProjectId = s.ProjectId,
                                          ProjectName = s.ProjectName,
                                          UserName = s.UserName,
                                          EmailID = s.EmailID,
                                          MobileNo = s.MobileNo,
                                          OfficeId = s.OfficeId,
                                          OfficeName = s.OfficeName,
                                          Subject = s.Subject,
                                          CommunicationTime = s.CommunicationTime,
                                          Description = s.Description,
                                          Attachment = s.Attachment,
                                          AssignId = s.AssignId,
                                          AssignEmployee = s.AssignEmployee,
                                          Status = s.Status,
                                          LastReply = s.LastReply,
                                          CreateBy = s.CreateBy,
                                          RequestFrom = s.RequestFrom
                                      }).ToList();
            }
            return obj;
        }
        public UpdateStatusE ReAssignTicket(int TicketId, int AssignId, string IpAddress, int CreateBy, string Url_Scheme, string Url_Authority)
        {
            UpdateStatusE objR = new UpdateStatusE();
            var tt = db.tbl_TicketDetail.Where(x => x.TicketId == TicketId).FirstOrDefault();
            tbl_TicketDetailHistory objh = new tbl_TicketDetailHistory();
            objh.TicketId = tt.TicketId;
            objh.TicketNumber = tt.TicketNumber;
            objh.CommunicationModeId = tt.CommunicationModeId;
            objh.ProjectId = tt.ProjectId;
            objh.UserName = tt.UserName;
            objh.EmailID = tt.EmailID;
            objh.MobileNo = tt.MobileNo;
            objh.OfficeId = tt.OfficeId;
            objh.OfficeName = tt.OfficeName;
            objh.Subject = tt.Subject;
            objh.CommunicationTime = tt.CommunicationTime;
            objh.Description = tt.Description;
            objh.Attachment = tt.Attachment;
            objh.AssignId = tt.AssignId;
            objh.Status = tt.Status;
            objh.Createby = tt.Createby;
            objh.CreateDate = tt.CreateDate;
            objh.UpdateBy = CreateBy;
            objh.UpdateOn = DateTime.Now;
            objh.IPAddress = IpAddress;
            db.tbl_TicketDetailHistory.Add(objh);

            tt.AssignId = AssignId;
            tt.UpdateBy = CreateBy;
            tt.UpdateOn = DateTime.Now;
            tt.IPAddress = IpAddress;

            db.SaveChanges();

            #region Mail Formatting
            using (var ddb = new HRDataEntities())
            {
                var obj = ddb.tbl_TicketDetail.Where(x => x.TicketId == TicketId).FirstOrDefault();

                string Url = "/Common/TicketReply?ProjectId=" + obj.ProjectId + "&SearchStatus=Open&TicketId=" + obj.TicketId + "&ByMailUrl=Yes";
                string encryptedUrl = Url_Scheme + "://" + Url_Authority + QueryStringModule.Encrypt(Url);

                #region Assign Mail
                string Subject_Assign = "";
                if (string.IsNullOrEmpty(obj.Subject))
                    Subject_Assign = "Id: " + obj.TicketNumber + " - " + obj.Status;
                else
                    Subject_Assign = "Id: " + obj.TicketNumber + " - " + obj.Subject + " - " + obj.Status;
                string Strtable_Assign = "";
                Strtable_Assign += "<table>";
                Strtable_Assign += "<tr><td>Dear Sir/Madam,</td></tr>";
                Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                Strtable_Assign += "<tr><td>Greetings from Support Team.</td></tr>";
                Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                if (string.IsNullOrEmpty(obj.Subject))
                    Strtable_Assign += "<tr><td>A communication is assigned to you having ref no. " + obj.TicketNumber + "</td></tr>";
                else
                    Strtable_Assign += "<tr><td>A communication is assigned to you having ref no. " + obj.TicketNumber + " regarding " + obj.Subject + "</td></tr>";
                Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                Strtable_Assign += "<tr><td><i>" + obj.Description + "</i></td></tr>";
                if (!string.IsNullOrEmpty(obj.Attachment))
                {
                    List<string> AttachmentList = new List<string>();
                    if (!string.IsNullOrEmpty(obj.Attachment))
                    {
                        string[] S_Attachment = obj.Attachment.Split(',');
                        foreach (string Attachment in S_Attachment)
                        {
                            AttachmentList.Add(Attachment);
                        }
                    }
                    if (AttachmentList.Count == 1)
                    {
                        Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                        string AttachmentPath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Ticket + "\\" + AttachmentList[0];
                        Strtable_Assign += "<tr><td><a href=" + AttachmentPath + " style='color:blue;' target='_blank' download='download'>Click here to download attachment</a></td></tr>";
                    }
                    else
                    {
                        Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";

                        Strtable_Assign += "<tr><td>Click here to download attachment";
                        for (int x = 0; x <= AttachmentList.Count - 1; x++)
                        {
                            string AttachmentPath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Ticket + "\\" + AttachmentList[x];
                            Strtable_Assign += "&nbsp;<a href=" + AttachmentPath + " style='color:blue;' target='_blank' download='download'>File " + (x + 1) + "</a>";
                        }
                        Strtable_Assign += "</td></tr>";
                    }
                }

                Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                Strtable_Assign += "<tr><td><a href=" + encryptedUrl + " style='color:blue;' target='_blank'>Click here to take your action</a></td></tr>";

                Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                Strtable_Assign += "<tr><td>Please mention this reference no in case of any further query.</td></tr>";
                Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                Strtable_Assign += "<tr><td>Regards,</td></tr>";
                Strtable_Assign += "<tr><td>Support Team</td></tr>";
                Strtable_Assign += "<tr><td style='padding:5px;'></td></tr>";
                Strtable_Assign += "<tr><td><i>This is a system generated email.</i></td></tr>";
                Strtable_Assign += "</table>";
                var MainSender_Assign = new MailingUtility();
                List<string> strcc_Assign = new List<string>();
                List<string> lstto_Assign = new List<string>();

                var parameter_1 = new object[] { AssignId };
                var TicketAssignEmailId = db.Database.SqlQuery<string>("Sp_GetTicketAssignEmailId {0}", parameter_1).ToList();
                foreach (var EmailID in TicketAssignEmailId)
                {
                    if (!string.IsNullOrEmpty(EmailID))
                    {
                        lstto_Assign.Add(EmailID);
                    }
                }
                if (lstto_Assign.Count != 0)
                {
                    MainSender_Assign.Send(lstto_Assign, strcc_Assign, Subject_Assign, Strtable_Assign, true, null);

                    var ToMailIds = new StringBuilder();
                    foreach (string strTo in lstto_Assign)
                    {
                        ToMailIds.Append(strTo + ",");
                    }
                    var ToMailIds_S = "";
                    if (ToMailIds.ToString() != "")
                    {
                        ToMailIds_S = ToMailIds.ToString().Substring(0, ToMailIds.Length - 1);
                    }
                    tbl_TicketCommunicationMaintainEmail objinsert2 = new tbl_TicketCommunicationMaintainEmail();
                    objinsert2.TicketId = TicketId;
                    objinsert2.Subject = Subject_Assign;
                    objinsert2.Contents = Strtable_Assign.ToString();
                    objinsert2.SendTo = ToMailIds_S;
                    objinsert2.SendBy = CreateBy;
                    objinsert2.SendDate = DateTime.Now;
                    objinsert2.IPAddress = IpAddress;
                    ddb.tbl_TicketCommunicationMaintainEmail.Add(objinsert2);
                    ddb.SaveChanges();
                }
                #endregion                
            }
            #endregion
            objR.Result = true;
            objR.MsgType = "Success";
            objR.Message = "Ticket Re-Assign Successfully";
            return objR;
        }
        #endregion
        #region Page For Uploading
        public UpdateStatusE InsertPageForUploading(PageForUploadModel obj, string IpAddress, int CreateBy)
        {
            UpdateStatusE objR = new UpdateStatusE();
            tbl_PageForUploading objinsert = new tbl_PageForUploading();
            objinsert.ModuleId = obj.ModuleId;
            objinsert.TaskId = obj.TaskId;
            objinsert.FileName = obj.FileName;
            objinsert.Remarks = obj.Remarks;
            objinsert.Status = "Pending";
            objinsert.SendBy = CreateBy;
            objinsert.SendDate = DateTime.Now;
            objinsert.SendIPAddress = IpAddress;

            db.tbl_PageForUploading.Add(objinsert);
            db.SaveChanges();

            #region Mail Formatting
            using (var ddb = new HRDataEntities())
            {
                string Subject = "Page for Uploading for " + db.tbl_ModuleMaster.Where(x => x.ModuleId == obj.ModuleId).Select(x => x.ModuleName).FirstOrDefault();
                string Strtable = "";
                Strtable += "<table>";
                Strtable += "<tr><td>Dear Sir/Madam,</td></tr>";
                Strtable += "<tr><td style='padding:5px;'></td></tr>";
                Strtable += "<tr><td><i>" + obj.Remarks + "</i></td></tr>";
                Strtable += "<tr><td style='padding:5px;'></td></tr>";
                Strtable += "<tr><td><a href=" + PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_OtherDoc + @"\" + obj.FileName + " style='color:blue;' target='_blank'>Click here to download attachment</a></td></tr>";
                Strtable += "<tr><td style='padding:5px;'></td></tr>";
                Strtable += "<tr><td>Regards,</td></tr>";
                Strtable += "<tr><td>Support Team</td></tr>";
                Strtable += "<tr><td style='padding:5px;'></td></tr>";
                Strtable += "<tr><td><i>This is a system generated email.</i></td></tr>";
                Strtable += "</table>";
                var MainSender = new MailingUtility();
                List<string> strcc = new List<string>();
                List<string> lstto = new List<string>();
                string OfficialEmailId = ddb.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.OfficialEmailId).FirstOrDefault();
                if (!string.IsNullOrEmpty(OfficialEmailId))
                {
                    lstto.Add(OfficialEmailId);
                }
                MainSender.Send(lstto, strcc, Subject, Strtable, true, null);
            }
            #endregion

            objR.Result = true;
            objR.MsgType = "Success";
            objR.Message = "Update successfully";
            return objR;
        }
        public PageForUploadModel GetPageForUploadingListWithUser(string Status, int? EmpId)
        {
            PageForUploadModel obj = new PageForUploadModel();
            obj.Status = Status;
            var parameter = new object[] { Status, EmpId };
            var List = db.Database.SqlQuery<PageForUploadingData>("Sp_GetListOfPageForUploading_UserWise {0},{1}", parameter).ToList();

            obj.PageForUploadingDataList = (from s in List
                                            select new PageForUploadingData
                                            {
                                                ID = s.ID,
                                                TaskId = s.TaskId,
                                                ModuleId = s.ModuleId,
                                                ModuleName = s.ModuleName,
                                                FileName = s.FileName != "" ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_OtherDoc + "/" + s.FileName : "",
                                                Remarks = s.Remarks,
                                                ReplyRemarks = s.ReplyRemarks,
                                                Status = s.Status,
                                                UpdateBy = s.UpdateBy,
                                                ReplyBy = s.ReplyBy,
                                                EmpView = s.EmpView
                                            }).ToList();
            return obj;
        }
        public UpdateStatusE InsertPageForUploadingReply(PageForUploadModel obj, string IpAddress, int CreateBy)
        {
            UpdateStatusE objR = new UpdateStatusE();

            var tt = db.tbl_PageForUploading.Where(x => x.ID == obj.ID).FirstOrDefault();
            tt.ReplyRemarks = obj.ReplyRemarks;
            tt.Status = obj.Status;
            tt.UpdateBy = CreateBy;
            tt.UpdateOn = DateTime.Now;
            tt.UpdateIPAddress = IpAddress;
            db.SaveChanges();

            objR.Result = true;
            objR.MsgType = "Success";
            objR.Message = "Update successfully";
            return objR;
        }
        public PageForUploadModel GetPageForUploadingListForPendency(int? EmpId)
        {
            PageForUploadModel obj = new PageForUploadModel();
            var parameter = new object[] { EmpId };
            var List = db.Database.SqlQuery<PageForUploadingData>("Sp_GetListOfPageForUploading_ForPendency {0}", parameter).ToList();

            obj.PageForUploadingDataList = (from s in List
                                            select new PageForUploadingData
                                            {
                                                ID = s.ID,
                                                TaskId = s.TaskId,
                                                ModuleId = s.ModuleId,
                                                ModuleName = s.ModuleName,
                                                FileName = s.FileName != "" ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_OtherDoc + "/" + s.FileName : "",
                                                Remarks = s.Remarks,
                                                ReplyRemarks = s.ReplyRemarks,
                                                Status = s.Status,
                                                UpdateBy = s.UpdateBy,
                                                ReplyBy = s.ReplyBy
                                            }).ToList();
            return obj;
        }
        public UpdateStatusE UpdatePageForUploadingForView(int ID, string IpAddress, int CreateBy)
        {
            UpdateStatusE objR = new UpdateStatusE();

            var tt = db.tbl_PageForUploading.Where(x => x.ID == ID).FirstOrDefault();
            tt.EmpView = 1;
            tt.EmpViewDate = DateTime.Now;
            db.SaveChanges();

            objR.Result = true;
            objR.MsgType = "Success";
            objR.Message = "Seen successfully";
            return objR;
        }
        #endregion
        #region Order No Bind
        public List<SalesBookModel> BindOrderOn(int? ClientID)
        {
            List<SalesBookModel> lst = new List<SalesBookModel>();
            try
            {
                lst = (from O in db.tbl_OrderBook
                       select new SalesBookModel
                       {
                           ClientId = O.ClientId,
                           OrderBookId = O.OrderBookId,
                           OrderNo = O.OrderNo,
                           QuantityTypeId = O.QuantityTypeId,
                           Quantity = O.Quantity
                       }).Where(m => m.ClientId == ClientID).OrderByDescending(m => m.OrderNo).ToList();
            }
            catch (Exception ex)
            {
                string ex_message = ex.Message;
            }
            return lst;
        }
        #endregion        
        #region Work Report List
        public List<WorkReportOfUserNew> Getworkrepotlist(int Md, int SubMd, int PaName, string dtafrom, string dateto, int emId)
        {
            DateTime? Dt = null;
            DateTime? Dt1 = null;
            Dt = Convert.ToDateTime(dtafrom, culture);
            Dt1 = Convert.ToDateTime(dateto, culture);
            var wplist = db.Sp_GetWorkReportList(Md, SubMd, PaName, Dt, Dt1, emId).ToList();
            var WReportList = (from w in wplist
                               select new WorkReportOfUserNew
                               {
                                   ModuleId = w.ModuleId,
                                   ModuleName = w.ModuleName,
                                   SubModuleId = w.SubModuleId,
                                   SubModuleName = w.SubModuleName,
                                   PageNameId = w.PageNameId,
                                   PageName = w.PageName,
                                   ExpectedTimeInMinute = w.ExpectedTimeInMinute,
                                   ActulaTime = w.ActulaTime,
                                   TaskCount = w.TaskCount
                               }).ToList();
            return WReportList;
        }
        public List<WorkReoprListEmpData> GetWorkTaskList(int Md, int SubMd, int PaName, string dtafrom, string dateto)
        {
            DateTime? Dt = null;
            DateTime? Dt1 = null;
            Dt = Convert.ToDateTime(dtafrom, culture);
            Dt1 = Convert.ToDateTime(dateto, culture);

            var D2 = db.Sp_WorkReoprListEmp(Md, SubMd, PaName, Dt, Dt1).ToList();
            var WorkReportLIstOfEmp = (from s in D2
                                       join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                       select new WorkReoprListEmpData
                                       {
                                           EmpId = s.EmpId,
                                           EmpName = s.EmpName,
                                           ModuleName = s.ModuleName,
                                           SubModuleName = s.SubModuleName,
                                           Description = s.Description,
                                           DateOfStart = s.DateOfStart,
                                           CompetionDate = s.CompetionDate,
                                           RevisedCompletionDate = s.RevisedCompletionDate,
                                           ExpectedTime = s.ExpectedTime,
                                           ActulaTime = s.ActulaTime,
                                           IsLive = s.IsLive,
                                           IsTesting = s.IsTesting,
                                           LatestCommnet = s.LatestCommnet,
                                           TaskId = s.TaskId,
                                           TestingDate = s.TestingDate,
                                           PageName = s.PageName,
                                           PageNameId = s.PageNameId,
                                           PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                           DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.TaskId)
                                                            select new DocumentList
                                                            {
                                                                DocId = q.DocumentId,
                                                                DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                            }).ToList(),
                                       }).OrderByDescending(x => x.TaskId).ToList();
            return WorkReportLIstOfEmp;
        }
        #endregion
        #region Get Version No
        public List<SelectListItem> GetVersionNoAPK(int AppIdName_New)
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            EmpList = (from s in db.tbl_MaintainAPK.Where(x => x.AppId == AppIdName_New).OrderBy(x => x.AppId)
                       select new SelectListItem
                       {
                           Value = s.AppId.ToString(),
                           Text = s.ApkVersion,
                       }).ToList();
            return EmpList;
        }
        #endregion

        public List<SelectListItem> GetActivity()
        {
            List<SelectListItem> Activitylist = new List<SelectListItem>();
            Activitylist = (from s in db.Tbl_DailyReportCheckList.OrderBy(x => x.DailyRepChListId_Pk)
                            select new SelectListItem
                            {
                                Value = s.DailyRepChListId_Pk.ToString(),
                                Text = s.Activity,
                            }).ToList();
            return Activitylist;
        }
    }
}
