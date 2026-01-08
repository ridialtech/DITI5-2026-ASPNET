using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mvc.App_Start;
using Mvc.Models.App_LocalResources;

namespace Mvc.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            this.Flash(RessourceFr.MessageBienvenu, FlashLevel.Info);
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = RessourceFr.MessageApplication;

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}