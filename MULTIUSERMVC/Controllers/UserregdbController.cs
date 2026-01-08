using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MULTIUSERMVC.Models;
namespace MULTIUSERMVC.Controllers
{
    public class UserregdbController : Controller
    {
        MVCMULTIEntities dbobj = new MVCMULTIEntities();
        // GET: Userregdb
        public ActionResult Userinsert_pageload()
        {
            return View();
        }
        public ActionResult Userinsert_click(UserReg clsobj, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~/PHS", fname);
                    clsobj.photo = fullpath;
                }
                var getmaxid = dbobj.maxidlogin().FirstOrDefault();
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
                dbobj.userreg(regid, clsobj.name, clsobj.age, clsobj.address, clsobj.email, clsobj.photo);
                dbobj.loginsp(regid, clsobj.username, clsobj.password, "USER");
                clsobj.usermsg = "success";
                return View("Userinsert_pageload", clsobj);

            }
            return View("Userinsert_pageload", clsobj);
        }
    }
}