using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_PROJECT.Models;

namespace MVC_PROJECT.Controllers
{
    public class JobInsertController : Controller
    {
        MVC_PROJECTEntities dbobj = new MVC_PROJECTEntities();
        public ActionResult JobInsert_Pageload()
        {
            return View();
        }
        public ActionResult JobInsert_Click(InsertJob clsobj)
        {
            if (ModelState.IsValid)
            {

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

                if (string.IsNullOrEmpty(clsobj.Job_EndDate))
                {
                    clsobj.Job_EndDate = "DateTime.Now.ToString()";  
                }

                if (string.IsNullOrEmpty(clsobj.Job_Status))
                {
                    clsobj.Job_Status = "Active";
                }

                dbobj.sp_jobinsert(regid,clsobj.Job_Title,clsobj.Job_Description,clsobj.Job_Salary,clsobj.Job_Skillwanted,clsobj.Job_Experience,clsobj.Job_Location,clsobj.Job_EndDate,clsobj.Job_Status
                );

                clsobj.message = "Job Inserted";
                return View("JobInsert_Pageload", clsobj);

            }
            return View("JobInsert_Pageload", clsobj);



        }
    }
}