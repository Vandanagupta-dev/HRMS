using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class QuantityTypeModel
    {
        public int QuantityTypeId { get; set; }
        public string QuantityType { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string IPAddress { get; set; }
        public string BtnSearch { get; set; }
        public List<QuantityTypeModel> QuantityTypelist { get; set; }
    }   
}
