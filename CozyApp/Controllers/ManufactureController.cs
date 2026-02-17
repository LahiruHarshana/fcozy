using Microsoft.AspNetCore.Mvc;
using CozyComfortApp.Data;
using CozyComfortApp.Models;
using System.Linq;

namespace CozyComfortApp.Controllers
{
    public class ManufacturerController : Controller
    {
        private readonly CozyDbContext _context;

        public ManufacturerController(CozyDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Index()
        {
            var factoryRequests = _context.FactoryRequests.ToList();
            return View(factoryRequests);
        }

        
        [HttpPost]
        public IActionResult ShipRequest(int requestId)
        {
            var request = _context.FactoryRequests.Find(requestId);
            if (request != null)
            {
                request.Status = "Shipped"; 
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}