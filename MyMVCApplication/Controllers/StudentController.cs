using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace MyMVCApplication.Controllers
{
    public class StudentController : Controller
    {

        public string EmailId { get; set; }
        public string PassWordString { get; set; }
        public int Age { get; set; }


        // GET: Student
        public ActionResult Index()
        {
            //ViewData["LogStatus"] = "LoggedIn";
            return View();
            
        }

        // This particular method pushes logged in details to other controllers. Will be called when a successful login occurs.

        public ActionResult OnSuccessfulLogin()
        {
            var isLoggedIn = true; //
            TempData["PassMeToOtherControllers"] = isLoggedIn;
            return RedirectToAction("OnSucessfulLogin", "HomeController");
        }

        public void Create()
        {
            if (PassWordString != null)
            {
                if (PassWordString.Equals("ilovemylittlepony"))
                {
                    ViewData["LogStatus"] = "LoggedIn";
                    View();
                    
                }
            }
            Index();
            return;
        }
    }
}