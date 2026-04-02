using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_PROJECT.Models;

namespace MVC_PROJECT.Controllers
{
    public class LoginController : Controller
    {
        MVC_PROJECTEntities dbobj = new MVC_PROJECTEntities();
        // GET: Login
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult Login_Click(Login clsobj)
        {
            if (ModelState.IsValid)
            {
                var val=dbobj.sp_LoginCountId(clsobj.Username, clsobj.Password).First();
                if (val == 1)
                {
                    var uid = dbobj.sp_loginId(clsobj.Username, clsobj.Password).FirstOrDefault();
                    Session["uid"] = uid;
                }
                var logtype = dbobj.sp_logtype(clsobj.Username, clsobj.Password).FirstOrDefault();
                if (logtype == "User")
                {
                    return RedirectToAction("Index","ViewJob");

                }
                else if (logtype == "Admin")
                {
                    return RedirectToAction("JobInsert_Pageload", "JobInsert");
                }
                else
                {
                    ModelState.Clear();
                    clsobj.Message = "invald login";
                    return View("Login_Pageload", clsobj);
                }
            }
            else
            {
                ModelState.Clear();
                clsobj.Message = "invald login";
                return View("Login_Pageload", clsobj);
            }
            return View("Login_Pageload", clsobj);
        }
        
        

    }

}
