using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_PROJECT.Models
{
    public class UserInsert
    {
        [Required(ErrorMessage ="Enter The Name")]
        public string Name { get; set; }
        [Required(ErrorMessage ="Enter The Age")]
        [Range(18,60,ErrorMessage ="NotElegbele")]
        public int Age { get; set; }
        [EmailAddress(ErrorMessage ="Enter Valid Email Address")]
        [Required(ErrorMessage ="Enter Email Address")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Enter The Address")]
        public string Address { get; set; }
        [Required(ErrorMessage = "Enter The PhoneNumber")]
        public string Phone { get; set; }
        [Required(ErrorMessage ="Enter The Skills")]
        public string Skill { get; set; }
        [Required(ErrorMessage = "Enter The Experience")]
        public int Experience { get; set; }
        [Required(ErrorMessage = "Enter The Education")]
        public string Education { get; set; }
        public string Photo { get; set; }
        public string Gender { get; set; }
        [Required(ErrorMessage = "Enter The UserName")]
        public string Username { get; set; }
        public string Password { get; set; }
        [Compare("Password",ErrorMessage ="Password mismatch")]
        public string Cpassword { get; set; }
        public string Message { get; set; }

        public int StateId { get; set; }
        public string StateName { get; set; }

        

    }
    public class StateClass
    {
        public int StateId { get; set; }
        public string StateName { get; set; }
    }
    
}