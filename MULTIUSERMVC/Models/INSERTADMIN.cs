using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MULTIUSERMVC.Models
{
    public class INSERTADMIN
    {[Required(ErrorMessage ="enter the name")]
    public string name { set; get; }
        [Required(ErrorMessage = "enter the name")]
        public string address { set; get; }
        [Required(ErrorMessage = "enter the phone")]
        [RegularExpression(@"^(\d{10})$",ErrorMessage ="enter valid phone")]
        public string phone { set; get; }
        [EmailAddress(ErrorMessage ="enter valid email")]
        public string email { set; get; }
        public string username { set; get; }
        public string password{ set; get; }
        [Compare("password",ErrorMessage ="passwordmismatch")]
        public string cpassword { set; get; }
        public string adminmsg { set; get; }



    }
}