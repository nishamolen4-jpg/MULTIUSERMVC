using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace MULTIUSERMVC.Models
{   
    public class UserReg
    {   public int id { get; set; }
        [Required(ErrorMessage = "enter the name")]
        public string name { set; get; }
        [Required(ErrorMessage = "enter the age")]
        public int age { set; get; }

        [Required(ErrorMessage = "enter the address")]

        public string address { set; get; }
        
        public string photo { set; get; }
        [EmailAddress(ErrorMessage = "enter valid email")]
        public string email { set; get; }
        public string username { set; get; }
        public string password { set; get; }
        [Compare("password", ErrorMessage = "passwordmismatch")]
        public string cpassword { set; get; }
        public string usermsg { set; get; }


    }
}