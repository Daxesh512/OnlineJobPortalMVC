using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.Common;
using OnlineJobPortalMVC.Models;

namespace OnlineJobPortalMVC.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult About()
        {
            return View();
        }

        public ActionResult Services()
        {
            return View();
        }

       

        public ActionResult Contact()
        {
            return View();
        }

        public ActionResult Registartion()
        {
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]

        public ActionResult Registartion(TblUser u1)
        {
            using (JobPointEntities db = new JobPointEntities())
            {
                if (ModelState.IsValid)
                {
                    db.TblUsers.Add(u1);
                    db.SaveChanges();
                    ViewBag.message("Registration Sucessfully");
                    ModelState.Clear();
                }
            }
            return View(u1);
        }
        [HttpPost]
        public ActionResult Login(TblUser u1)
        {
            using (JobPointEntities db = new JobPointEntities())
            {
                if (ModelState.IsValid)
                {
                    var log = db.TblUsers.Where(a => a.userName.Equals(u1.userName) && a.password.Equals(u1.password)).FirstOrDefault();
                    if (log != null)
                    {
                        return RedirectToAction("Contact");
                    }
                    ViewBag.message("Login Sucessfully");
                    ModelState.Clear();
                }
            }
            return View(u1);
        }
    }
}