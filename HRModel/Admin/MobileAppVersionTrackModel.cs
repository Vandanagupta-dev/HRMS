using System;
using System.Collections.Generic;
using System.Web.Mvc;   // ✅ CORRECT (IMPORTANT)

namespace HRModel.Admin
{
    public class MobileAppVersionTrackModel
    {
        public string Message { get; set; }
        public bool Result { get; set; }
        public int MA_VersionTrackId_Pk { get; set; }

        public string PlayStore { get; set; }
        public decimal? VersionNo { get; set; }

        public string UpdateBy { get; set; }
        public DateTime? UpdateOn { get; set; }

        public int? UpdateOfficeId { get; set; }
        public bool IsActive { get; set; }

        public string IpAddress { get; set; }
        public string Remarks { get; set; }

        public List<MobileAppVersionTrackModel> VersionList { get; set; }
        public List<System.Web.WebPages.Html.SelectListItem> StatusList { get; set; }

        // ✅ Constructor (VERY IMPORTANT)
        public MobileAppVersionTrackModel()
        {
            VersionList = new List<MobileAppVersionTrackModel>();

            StatusList = new List<System.Web.WebPages.Html.SelectListItem>
            {
                new System.Web.WebPages.Html.SelectListItem { Text = "Active", Value = "true" },
                new System.Web.WebPages.Html.SelectListItem { Text = "Inactive", Value = "false" }
            };
        }
    }
}