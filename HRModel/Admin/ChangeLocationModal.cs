using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel.Admin
{
    public class ChangeLocationModal
    {
        public string SearchDate { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public string JoiningDate { get; set; }
        public string Date { get; set; }
    }
}
