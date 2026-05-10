using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class TicketModel
    {
        public int TicketId { get; set; }
        public string Status { get; set; }
        public int AssignId { get; set; }
        public int CommunicationModeId { get; set; }
        public int ProjectId { get; set; }
        public int RequestFromId { get; set; }
        public string SearchStatus { get; set; }
        public int AllPendency { get; set; }
        public int SearchAssignId { get; set; }
        public string UserName { get; set; }
        public string EmailID { get; set; }
        public string MobileNo { get; set; }
        public int OfficeId { get; set; }
        public string OfficeName { get; set; }
        public string Subject { get; set; }
        public string CommunicationTime { get; set; }
        public string Description { get; set; }
        public string Attachment { get; set; }
        public string SendEmail { get; set; }
        public string BtnSearch { get; set; }
        public List<TicketData> TicketDataList { get; set; }
        public List<TicketReplyE> TicketReplyEList { get; set; }
    }
    public class TicketData
    {
        public int? TicketId { get; set; }
        public string TicketNumber { get; set; }
        public int? CommunicationModeId { get; set; }
        public string CommunicationMode { get; set; }
        public int? ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string UserName { get; set; }
        public string EmailID { get; set; }
        public string MobileNo { get; set; }
        public int? OfficeId { get; set; }
        public string OfficeName { get; set; }
        public string Subject { get; set; }
        public string CommunicationTime { get; set; }
        public string Description { get; set; }
        public string Attachment { get; set; }
        public int? AssignId { get; set; }
        public string AssignEmployee { get; set; }
        public string Status { get; set; }
        public string LastReply { get; set; }
        public string CreateBy { get; set; }
        public string RequestFrom { get; set; }
    }
    public class TicketReplyE
    {
        public int TrackId { get; set; }
        public string ReplyBy { get; set; }
        public string ReplyOn { get; set; }
        public string Description { get; set; }
        public string Attachment { get; set; }
        public string SendEmail { get; set; }
    }
    public class UpdateStatusE
    {
        public bool Result { get; set; }
        public string MsgType { get; set; }
        public string Message { get; set; }

    }
    public partial class TicketDetailList
    {
        public string UserName { get; set; }
        public Nullable<System.DateTime> CommunicationTime { get; set; }
        public string Description { get; set; }
        public string Attachment { get; set; }
    }
}
