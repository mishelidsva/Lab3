using Microsoft.AspNetCore.Mvc;
using Lab4.Models;
using Lab4.Data;
using System.Linq;

namespace Lab4.Controllers
{
    public class WorkshopsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkshopsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult RsvpForm()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Confirm(Rsvp model)
        {
            _context.Rsvps.Add(model);
            _context.SaveChanges();

            ViewBag.Message = "Thanks for registering, " + model.FullName + "!";
            return View(model);
        }

        public IActionResult Registrations()
        {
            var registrations = _context.Rsvps.ToList();
            return View(registrations);
        }
    }
}