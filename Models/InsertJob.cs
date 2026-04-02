using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_PROJECT.Models
{
    public class InsertJob
    {
        [Required(ErrorMessage ="Enter Job Name")]
        public string Job_Title { get; set; }
        [Required(ErrorMessage = "Enter Description")]
        public string Job_Description { get; set; }
        [Required(ErrorMessage = "Enter salary")]
        public string Job_Salary { get; set; }
        [Required(ErrorMessage = "Enter The Skill")]
        public string Job_Skillwanted { get; set; }
        [Required(ErrorMessage = "Enter Experience")]
        public string Job_Experience { get; set; }
        [Required(ErrorMessage = "Enter Location")]
        public string Job_Location { get; set; }
        public String Job_EndDate { get; set; }
        public string Job_Status { get; set; }
        public string message { get; set; }

    }
}