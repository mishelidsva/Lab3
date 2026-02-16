using System.Collections.Generic;
using System.Web.Mvc;
using Lab3.Models;

namespace Lab3.Controllers
{
    public class WorkshopsController : Controller
    {
        private static readonly List<Rsvp> _registrations = new List<Rsvp>
        {
            new Rsvp { FullName = "Alex Johnson", NeedsAccommodation = false, WorkshopTitle = "Routing Basics" },
            new Rsvp { FullName = "Priya Nair", NeedsAccommodation = true, WorkshopTitle = "EF Core Intro" }
        };

        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult RsvpForm()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Confirm(Rsvp model)
        {
            _registrations.Add(model);
            ViewBag.Message = "Thanks for registering, " + model.FullName + "!";
            return View(model);
        }

        public ActionResult Registrations()
        {
            return View(_registrations);
        }
    }
}
