using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class ChangePassword
    {
        [Required(ErrorMessage = "Please Enter Current Password")]
        public string OldPassword { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password should be Minimum 8 Characters, 1 Uppercase Alphabet, 1 Numerical & 1 Special Character.")]
        [Display(Name = "New Password")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d)(?=.*[$!@#$%^&*()_+=-])[A-Za-z\d$!@#$%^&*()_+=-]{8,14}", ErrorMessage = "Password should be Minimum 8 Characters, 1 Uppercase Alphabet, 1 Numerical & 1 Special Character.")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "Confirm Password should be Minimum 8 Characters, 1 Uppercase Alphabet, 1 Numerical & 1 Special Character.")]
        [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d)(?=.*[$!@#$%^&*()_+=-])[A-Za-z\d$!@#$%^&*()_+=-]{8,14}", ErrorMessage = "Password should be Minimum 8 Characters, 1 Uppercase Alphabet, 1 Numerical & 1 Special Character.")]
        public string ConfirmPassword { get; set; }
        public int OldPassVerified { get; set; }
        public string OldPin { get; set; }
        public string NewPin { get; set; }
        public string CPin { get; set; }
        public string PassType { get; set; }
        public int IsPinChanged { get; set; }
    }
}
