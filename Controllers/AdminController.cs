using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_PROJECT.Models;

namespace MVC_PROJECT.Controllers
{
    public class AdminController : Controller
    {
        MVC_PROJECTEntities dbobj = new MVC_PROJECTEntities();
        // GET: Admin
        public ActionResult Admin_Pageload()
        {
            return View();
        }
        public ActionResult Admin_Click(AdminInsert clsobj)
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
                dbobj.sp_AdminReg(regid, clsobj.CompanyName, clsobj.Company_Address, clsobj.WebSiteAddress, clsobj.CompanyEmail, clsobj.CompanyPhone);
                dbobj.sp_Login(regid, clsobj.Username, clsobj.Password, "Admin");
                clsobj.AdminMessage = "INSERTED";

                return View("Admin_Pageload");
            }
            return View("Admin_Pageload");
        }
    }
}