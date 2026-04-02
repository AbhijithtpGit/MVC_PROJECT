using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_PROJECT.Models;

namespace MVC_PROJECT.Controllers
{
    public class JobApplicationController : Controller
    {
        MVC_PROJECTEntities dbobj = new MVC_PROJECTEntities();
        // GET: JobApplication
        public ActionResult Application_pageload()
        {
            return View();
        }
        public ActionResult Application_Click(jobApplication clsobj,HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file != null &&  file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Resume");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~\\Resume", fname);
                    clsobj.Resume = fullpath;

                }
                var getmaxid = dbobj.sp_MaxIdLogin().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }

                if (string.IsNullOrEmpty(clsobj.Date))
                {
                    clsobj.Date = "DateTime.Now.ToString()";
                }

                if (string.IsNullOrEmpty(clsobj.Status))
                {
                    clsobj.Status = "Pending";
                }
                dbobj.sp_JobApplication(regid,regid,clsobj.Resume, clsobj.Status, clsobj.Date);
                clsobj.Message = "Application submited";
                return View("Application_pageload", clsobj);
            }
            
            return View("Application_pageload",clsobj);
        }
       
    }
}