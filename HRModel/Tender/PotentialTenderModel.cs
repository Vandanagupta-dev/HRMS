using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    //public class Tbl_PotentialTenderReview
    //{
    //    public int PotentailTenderId { get; set; }
    //    public DateTime ReviewDate { get; set; }
    //    public string Name { get; set; }
    //    public string State { get; set; }
    //    public string Portal { get; set; }
    //    public string TenderId { get; set; }
    //    public DateTime? PublishingDate { get; set; }
    //    public DateTime? PrebidDate { get; set; }
    //    public DateTime? OpeningDate { get; set; }
    //    public DateTime? ClosingDate { get; set; }
    //    public List<PotentialTenderListViewModel> PotentialTenderList { get; set; }

    //}
    public class Tbl_PotentialTenderReview
    {
        public int PotentailTenderId { get; set; }

        [Required]
        public DateTime ReviewDate { get; set; }

        public string Name { get; set; }

        [Required]
        public string State { get; set; }

        [Required]
        public string Portal { get; set; }

        [Required]
        public string TenderId { get; set; }

        [Required]
        public DateTime? PublishingDate { get; set; }

        public DateTime? PrebidDate { get; set; }

        [Required]
        public DateTime? OpeningDate { get; set; }

        [Required]
        public DateTime? ClosingDate { get; set; }

        public List<PotentialTenderListViewModel> PotentialTenderList { get; set; }
        public List<PotentialTenderSearchModel> PotentialTenderList1 { get; set; }
    }
    //public class PotentialTenderListViewModel
    //{
    //    public int UserId_fk;

    //    public int TenderReviewPId_PK { get; set; }
    //    public DateTime? ReviewDate { get; set; }
    //    public string Name { get; set; }
    //    public string StateName { get; set; }
    //    public string Portal { get; set; }
    //    public string TenderId { get; set; }
    //    public DateTime? PublishingDate { get; set; }
    //    public DateTime? PreBidDate { get; set; }
    //    public DateTime? ClosingDateTime { get; set; }
    //    public DateTime? OpeningDateTime { get; set; }
    //    public int? TenderReviewStatusId_Pk { get; set; }
    //    public int StateId_fk { get; set; }
    //}

    public class PotentialTenderListViewModel
    {
        public int TenderReviewPId_PK { get; set; }
        public DateTime? ReviewDate { get; set; }
        public string Name { get; set; }
        public string StateName { get; set; }
        public string Portal { get; set; }
        public string TenderId { get; set; }
        public DateTime? PublishingDate { get; set; }
        public DateTime? PreBidDate { get; set; }
        public DateTime? ClosingDateTime { get; set; }
        public DateTime? OpeningDateTime { get; set; }
        public int? StatusId_fk { get; set; }
        public int? UserId { get; set; }

        public int? TenderType { get; set; }   
        public int? StateId { get; set; }

        public List<PotentialTenderListViewModel> ResultList { get; set; }
    }
    public class TenderSearchModel
    {
        public int? UserId { get; set; }
        public string TenderId { get; set; }
        public int? StateId_Pk { get; set; }
        public string Status { get; set; } 
    }

    public class PotentialTenderSearchModel
    {
        public int TenderReviewPId_PK { get; set; }
        public DateTime ReviewDate { get; set; }
        public string EmpName { get; set; }
        public string StateName { get; set; }
        public string Portal { get; set; }

        public string TenderId { get; set; }   

        public DateTime PublishingDate { get; set; }
        public DateTime? PreBidDate { get; set; }   
        public DateTime ClosingDateTime { get; set; }
        public DateTime OpeningDateTime { get; set; }
        public string StatusName { get; set; }
    }

}
