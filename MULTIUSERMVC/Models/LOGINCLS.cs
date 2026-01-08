using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MULTIUSERMVC.Models
{
    public class LOGINCLS
    {[Required(ErrorMessage ="enter valid username")]
        public string UNAME { get; set; }
        [Required(ErrorMessage = "enter valid username")]
        public string PASSWORD{ get; set; }
        public string MSG{ get; set; }
        public string LTYPE { get; set; }
    }
}