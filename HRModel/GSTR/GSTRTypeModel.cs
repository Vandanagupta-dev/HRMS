using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.GSTR
{
    public class GSTRTypeModel
    {
        public int GSTRTypeId { get; set; }
        public string GSTRType { get; set; }
        public string GSTRTypeS { get; set; }
        public List<GSTRTypeDetail> GSTRTypeList { get; set; }
    }
    public class GSTRTypeDetail
    {
        public int GSTRTypeId { get; set; }
        public string GSTRType { get; set; }
        public DateTime CreateOn { get; set; }
        public int CreateBy { get; set; }
        public string CreateByName { get; set; }
    }
}
