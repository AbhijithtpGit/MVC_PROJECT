using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_PROJECT.Models
{
    public class jobApplication
    {
        [Required(ErrorMessage = "file")]
        public string Resume { get; set; }
        public int UserId { get; set; }
        public string Status { get; set; }
        public string Date { get; set; }
        public string Message { get; set; }
    }
}