using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class TeamWorkModel
    {
        public int Admin { get; set; }
        public int TeamWorkId_Pk { get; set; }
        public int ProjectId_fk { get; set; }
        public int AssignUserId_fk { get; set; }
        public int? TaskId { get; set; }
        public string LinkURL { get; set; }
        public string WorkDesc { get; set; }
        public string Document { get; set; }
        public int WorkStatus { get; set; }
        public string Reply { get; set; }
        public int CreateBy_Fk { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateDateEmail { get; set; }
        public int UpdateBy_Fk { get; set; }
        public DateTime UpdateDate { get; set; }
        public string IPAddress { get; set; }
        public string ProjectName { get; set; }
        public List<TeamWorkModelData> TeamWorkList { get; set; }
        public List<TeamWorkModelData> TeamWorkAdminList { get; set; }
        public List<TeamWorkModelDataaa> TeamWorkList2 { get; set; }
        public List<TeamWorkModelDataCount> TeamWorkCountList { get; set; }
        public List<TeamWorkModelDataCount> TeamWorkCountAdminList { get; set; }
    }

    public class TeamWorkModelData
    {
        public int StatusId { get; set; }
        public int TeamWorkId_Pk { get; set; }
        public int? ProjectId_fk { get; set; }
        public int? AssignUserId_fk { get; set; }
        public int? TaskId { get; set; }
        public string LinkURL { get; set; }
        public string WorkDesc { get; set; }
        public string Document { get; set; }
        public int? WorkStatus { get; set; }
        public string WorkStatusss { get; set; }
        public List<SelectWorkListItem> WorkStatusSelectList { get; set; }
        public string Reply { get; set; }
        public int? CreateBy_Fk { get; set; }
        public string CreateDate { get; set; }
        public int? UpdateBy_Fk { get; set; }
        public string UpdateDate { get; set; }
        public string IPAddress { get; set; }
        public int? ProjectId { get; set; } 
        public string ProjectName { get; set; }
        public string AssignName { get; set; }
        public string Submitter { get; set; }
        public string LastUpdate { get; set; }
        

        public int? Id { get; set; } 
        public string CREATEDBY { get; set; }
        public string AssignedUser { get; set; }
        public bool HasDocument => !string.IsNullOrEmpty(Document);
        public bool HasLinkURL => !string.IsNullOrEmpty(LinkURL);
        public int DocumentCount { get; set; }
        public int URLCount { get; set; }
    }

    public class SelectWorkListItem
    {
        public bool Selected { get; set; }

        public string Value { get; set; }
        public string Text { get; set; }
    }
    public class TeamWorkModelDataaa
    {
        public int StatusId { get; set; }
        public int TeamWorkId_Pk { get; set; }
        public int ProjectId_fk { get; set; }
        public string WorkStatusss { get; set; }
        public string ProjectName { get; set; }  // Changed from int to string
        public int ProjectCount { get; set; }
        public int DocumentCount { get; set; }
        public int UrlCount { get; set; }
        public int StatusCount { get; set; }
    }

    public class TeamWorkModelDataCount
    {
    public int UploadCount { get; set; }
        public int NotUploadCount { get; set; }
        public int PendingCount { get; set; }
        public int RejectCount { get; set; }


    }

    }
