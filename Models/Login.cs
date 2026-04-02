using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_PROJECT.Models
{
    public class Login
    {
        [Required(ErrorMessage = "enter the username")]
        public string Username { get; set; }
        [Required(ErrorMessage = "enter the password")]
        public string Password { get; set; }
        public string Message { get; set; }
        public string Logtype { get; set; }
    }
}