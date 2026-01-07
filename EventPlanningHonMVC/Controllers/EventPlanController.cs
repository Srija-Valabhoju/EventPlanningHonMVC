using DAL.Interfaces;
using DAL.Models;
using EventPlanningHonMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventPlanningHonMVC.Controllers
{
    public class EventPlanController : Controller
    {
        public readonly IRepository _rep;
        public EventPlanController(IRepository rep)
        {
            _rep = rep;
        }
        [HttpGet]
        public IActionResult CreateEvent()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateEvent(EventModel events)
        {

            if (ModelState.IsValid)
            {
                Event e = new Event
                {
                    Name = events.Name,
                    Date = events.Date,
                    Location = events.Location,
                    Type = events.Type,
                    Budget = Convert.ToDecimal(events.Budget)
                };

                _rep.CreateEvent(e);
                return RedirectToAction("GetEventList");
            }
            return View();
        }

        public IActionResult GetEventList()
        {
            return View(_rep.ViewAllEvents());
        }

        [HttpGet]
        public IActionResult EditEvent(int EventId)
        {
            return View(_rep.ViewEventById(EventId));
        }
        [HttpPost]
        public IActionResult EditEvent(EventModel events)
        {
            if (ModelState.IsValid)
            {
                Event e = new Event
                {
                    EventId = events.EventId,
                    Name = events.Name,
                    Date = events.Date,
                    Location = events.Location,
                    Type = events.Type,
                    Budget = Convert.ToDecimal(events.Budget)
                };

                _rep.UpdateEvent(e);
                return RedirectToAction("GetEventList");
            }
            return View();
        }
    }
}
