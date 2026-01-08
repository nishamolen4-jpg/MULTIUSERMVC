using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MULTIUSERMVC.Models;

namespace MULTIUSERMVC.Controllers
{
    public class adminregdbController : Controller
    {
        MVCMULTIEntities dbobj = new MVCMULTIEntities();
        // GET: adminregdb
        public ActionResult Insertadmin_pageload()
        {
            return View();
        }
        public ActionResult Insertadmin_click(INSERTADMIN clobj)
        {
            if(ModelState.IsValid)
            {
                var getmaxid = dbobj.maxidlogin().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if(mid==0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                dbobj.sp_adminreg(regid, clobj.name, clobj.address, clobj.phone, clobj.email);
                dbobj.loginsp(regid, clobj.username, clobj.password,"ADMIN");
                clobj.adminmsg = "success";
                return View("Insertadmin_pageload", clobj);

            }
            return View("Insertadmin_pageload", clobj);
        }
    }
}