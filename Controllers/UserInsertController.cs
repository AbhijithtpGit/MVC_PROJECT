using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_PROJECT.Models;

namespace MVC_PROJECT.Controllers
{
    public class UserInsertController : Controller
    {
        MVC_PROJECTEntities dbobj = new MVC_PROJECTEntities();
        // GET: UserInsert
        public ActionResult UserInsert_Pageload()
        {
            List<StateClass> Stlist = new List<StateClass>
            {
                new StateClass{StateId=1,StateName="kerala"},
                new StateClass{StateId=2,StateName="Tamilnadu"},
                new StateClass{StateId=3,StateName="Goa"},
                new StateClass{StateId=4,StateName="Karnadaka"}
            };
            ViewBag.Selstate = new SelectList(Stlist, "StateId", "StateName");
           
            return View();
        }
        
        public ActionResult UserInsert_Click(UserInsert clsobj, HttpPostedFileBase file, FormCollection form)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~\\PHS", fname);
                    clsobj.Photo = fullpath;

                }
                List<StateClass> Stlist = new List<StateClass>
            {
                new StateClass{StateId=1,StateName="kerala"},
                new StateClass{StateId=2,StateName="Tamilnadu"},
                new StateClass{StateId=3,StateName="Goa"},
                new StateClass{StateId=4,StateName="Karnadaka"}
            };
                ViewBag.Selstate = new SelectList(Stlist, "StateId", "StateName");
              

                int selectedid = Convert.ToInt32(form["ddlstate"]);
                StateClass selectitem = Stlist.FirstOrDefault(e => e.StateId == selectedid);
                clsobj.StateId = selectitem.StateId;
                clsobj.StateName = selectitem.StateName;

               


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
                dbobj.sp_Insert(regid, clsobj.Name, clsobj.Age, clsobj.Email, clsobj.Address, clsobj.StateName, clsobj.Phone, clsobj.Skill, clsobj.Experience, clsobj.Education, clsobj.Photo, clsobj.Gender);
                dbobj.sp_Login(regid, clsobj.Username, clsobj.Password, "User");
                clsobj.Message = "USER REGISTED";
                return View("UserInsert_Pageload",clsobj);
            }
            else
            {
                List<StateClass> Stlist = new List<StateClass>
            {
                new StateClass{StateId=1,StateName="kerala"},
                new StateClass{StateId=2,StateName="Tamilnadu"},
                new StateClass{StateId=3,StateName="Goa"},
                new StateClass{StateId=4,StateName="Karnadaka"}
            };
                ViewBag.Selstate = new SelectList(Stlist, "StateId", "StateName");
               
                return View("UserInsert_Pageload",clsobj);
            }
            return View("UserInsert_Pageload",clsobj);
        }
    }
}