using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MULTIUSERMVC.Models;
namespace MULTIUSERMVC.Controllers
{
    public class LOGINDBController : Controller
    {
        MVCMULTIEntities OJB = new  MVCMULTIEntities();
        // GET: LOGINDB
        public ActionResult login_pageload()
        {
            return View();
        }
        public ActionResult UserHome()
        {
            return View();
        }
        public ActionResult AdminHome()
        {
            return View();
        }
        public ActionResult Login_click(LOGINCLS objcls)
        {
           if(ModelState.IsValid)
            {
                var val = OJB.count_id(objcls.UNAME, objcls.PASSWORD).First();
                if(val==1)
                {
                    var UID=OJB.login_id(objcls.UNAME, objcls.PASSWORD).FirstOrDefault();
                    Session["uid"] = UID;
                    var lt=OJB.USER_TYPE(objcls.UNAME, objcls.PASSWORD).FirstOrDefault();
                    if(lt == "USER")
                    {
                        return RedirectToAction("UserHome");
                    }
                    else if(lt=="ADMIN")
                    {
                        return RedirectToAction("AdminHome");
                    }

                }

            }
            return RedirectToAction("Login_pageload");

        }

    }
}