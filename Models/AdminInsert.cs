using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_PROJECT.Models
{
    public class AdminInsert
    {
        [Required(ErrorMessage ="Enter Name")]
        public string CompanyName { get; set; }
        [Required(ErrorMessage = "Enter Address")]
        public string Company_Address { get; set; }
        [Required(ErrorMessage = "Enter Website Address")]
        public string WebSiteAddress { get; set; }
        [Required(ErrorMessage = "Enter Email Address")]
        [EmailAddress(ErrorMessage ="Enter valid Address")]
        public string CompanyEmail { get; set; }
        [Required(ErrorMessage = "Enter Phone Number")]
        public string CompanyPhone { get; set; }
        [Required(ErrorMessage = "Enter Username")]
        public string Username { get; set; }
        public string Password { get; set; }
        [Compare("Password", ErrorMessage = "password mitchmatch")]
        public string Cpassword { get; set; }
        public string AdminMessage { get; set; }
    }
}