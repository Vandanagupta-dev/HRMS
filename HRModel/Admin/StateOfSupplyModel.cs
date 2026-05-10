using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class StateOfSupplyModel
    {
        public int SateOfSupplyId { get; set; }
        public string SateOfSupply { get; set; }
        public string BtnSearch { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string IPAddress { get; set; }
        public string StateNo { get; set; }
        public string StateName { get; set; }
        public string StateNameSearch { get; set; }
        public List<StateOfSupplyModel> StateOfSupplylist { get; set; }
    }   
}
