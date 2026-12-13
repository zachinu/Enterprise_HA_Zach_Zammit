using Common.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Mvc;
using EventFlow.Services.DocumentGeneration;

namespace EventFlow.Controllers
{
    public class EventsController : Controller
    {
        private IEventRepository _eventRepository;

        public EventsController(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public IActionResult Index()
        {
            var events = _eventRepository.GetEvents().OrderBy(e => e.Date);
            return View(events);
        }

        public IActionResult Details(int id)
        {
            var eventItem = _eventRepository.GetEvent(id);
            if (eventItem == null)
            {
                TempData["error"] = "Event doesn't exist";
                return RedirectToAction("Index");
            }

            ViewBag.Sessions = _eventRepository.GetSessions(id).ToList();
            return View(eventItem);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Event eventItem)
        {
            if (!ModelState.IsValid)
            {
                return View(eventItem);
            }

            _eventRepository.AddEvent(eventItem);
            TempData["message"] = "Event created successfully";
            return RedirectToAction("Details", new { id = eventItem.Id });
        }

        [HttpGet]
        public IActionResult AddSession(int eventId)
        {
            var eventItem = _eventRepository.GetEvent(eventId);
            if (eventItem == null)
            {
                TempData["error"] = "Event doesn't exist";
                return RedirectToAction("Index");
            }

            ViewBag.EventTitle = eventItem.Title;
            return View(new Session
            {
                EventId = eventId,
                StartTime = eventItem.Date,
                EndTime = eventItem.Date.AddHours(1)
            });
        }

        [HttpPost]
        public IActionResult AddSession(Session session)
        {
            var eventItem = _eventRepository.GetEvent(session.EventId);
            if (eventItem == null)
            {
                TempData["error"] = "Event doesn't exist";
                return RedirectToAction("Index");
            }

            if (session.EndTime <= session.StartTime)
            {
                ModelState.AddModelError("EndTime", "End time must be after the start time");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.EventTitle = eventItem.Title;
                return View(session);
            }

            _eventRepository.AddSession(session.EventId, session);
            TempData["message"] = "Session added successfully";
            return RedirectToAction("Details", new { id = session.EventId });
        }
        [HttpPost]
        public IActionResult Generate(int eventId, string documentType, string? layout,
    [FromServices] DocumentGenerationService documentService)
        {
            var eventItem = _eventRepository.GetEvent(eventId);
            if (eventItem == null)
            {
                TempData["error"] = "Event doesn't exist";
                return RedirectToAction("Index");
            }

            try
            {
                byte[] pdfBytes = documentService.GenerateDocument(eventItem, documentType, layout);
                string fileName = documentType.ToLower() + "-event" + eventItem.Id + "-" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";
                string result = documentService.SaveDocument(pdfBytes, fileName);

                if (result.StartsWith("/documents/"))
                {
                    TempData["message"] = "Document published";
                    TempData["documentUrl"] = result;
                    return RedirectToAction("Details", new { id = eventId });
                }

                return File(Convert.FromBase64String(result), "application/pdf", fileName);
            }
            catch (Exception)
            {
                TempData["error"] = "The document could not be generated";
                return RedirectToAction("Details", new { id = eventId });
            }
        }
    }
}