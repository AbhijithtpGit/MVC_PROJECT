using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MVC_PROJECT.Models;

namespace MVC_PROJECT.Controllers
{
    public class ViewJobController : Controller
    {
        private MVC_PROJECTEntities db = new MVC_PROJECTEntities();

        // GET: JobInsert_Tab
        public ActionResult Index()
        {
            return View(db.JobInsert_Tab.ToList());
        }

        public ActionResult searchjob_click(InsertJob clsobj)
        {
            var jobs = db.JobInsert_Tab.AsQueryable();

            if (!string.IsNullOrWhiteSpace(clsobj.Job_Experience))
            {
                jobs = jobs.Where(j => j.Job_Experience.Contains(clsobj.Job_Experience));
            }

            if (!string.IsNullOrWhiteSpace(clsobj.Job_Skillwanted))
            {
                jobs = jobs.Where(j => j.Job_Skillwanted.Contains(clsobj.Job_Skillwanted));
            }

            if (!string.IsNullOrWhiteSpace(clsobj.Job_Location))
            {
                jobs = jobs.Where(j => j.Job_Location.Contains(clsobj.Job_Location));
            }
            if (!string.IsNullOrWhiteSpace(clsobj.Job_Salary))
            {
                jobs = jobs.Where(j => j.Job_Salary.Contains(clsobj.Job_Salary));
            }

            return View("Index", jobs.ToList()); 
        }
    }
}
