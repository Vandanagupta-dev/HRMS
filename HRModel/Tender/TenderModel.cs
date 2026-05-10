using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace HRModel
{
    public class TenderReviewViewModel
    {
        public DateTime? ReviewDate { get; set; }
        public string UserName { get; set; }
        public string StateName { get; set; }
        public string Portal { get; set; }
        public string TenderIdFrom { get; set; }
        public string TenderIdTo { get; set; }
    }

    public class TenderPageViewModel
    {
        public DateTime? ReviewDate { get; set; }
        public int UserId_fk { get; set; }
        public int StateId_fk { get; set; }
        public string Portal { get; set; }
        public string TenderId_From { get; set; }
        public string TenderId_To { get; set; }

        //  This list is for Tender_Review
        public List<TenderReviewViewModel> TenderList { get; set; } = new List<TenderReviewViewModel>();
    }

    public class ReviewPotentialTenderPageViewModel
    {
        public int UserId_fk { get; set; }

        public DateTime ReviewDate { get; set; }
        public int? SelectedTenderId { get; set; }
        public int? SelectedStatusId { get; set; }

        //  This list is for Review_Potential_Tender
        public List<PotentialTenderViewModel> TenderList { get; set; } = new List<PotentialTenderViewModel>();
    }

    public class PotentialTenderViewModel
    {
        public int TenderReviewPId_PK { get; set; }

        public DateTime? ReviewDate { get; set; }

        public DateTime? PublishingDate { get; set; }
        public DateTime? PreBidDate { get; set; }
        public DateTime? OpeningDate { get; set; }
        public string TenderId { get; set; }
        public string StateName { get; set; }
        public string Portal { get; set; }
        public DateTime ?ClosingDateTime { get; set; }

        public int? StatusId_fk { get; set; }
        public string StatusName { get; set; }

        public int? ReviewUserId_fk { get; set; }
        public string ReviewerName { get; set; }
    }
    public class PotentialTenderDocModel
    {
        public int TenderReviewPId_PK { get; set; }
        public string TenderId { get; set; }
        public string Portal { get; set; }
        public string StateName { get; set; }
        public DateTime? PublishingDate { get; set; }
        public DateTime? PreBidDate { get; set; }
        public DateTime? OpeningDate { get; set; }
        public DateTime? ClosingDateTime { get; set; }
        public int DocumentCount { get; set; }
        public string DocStatus { get; set; }
        public int TenderReviewDocId_PK { get; set; }
        public string DocumentName { get; set; }
        public string Status { get; set; }       
        public HttpPostedFileBase DocumentFile { get; set; }
        public string StatusId_fk { get; set; }
    }
}


