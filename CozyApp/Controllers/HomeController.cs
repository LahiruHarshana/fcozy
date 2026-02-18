using Microsoft.AspNetCore.Mvc;
using CozyComfortApp.Data;
using CozyComfortApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace CozyComfortApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly CozyDbContext _context;

        
        public HomeController(CozyDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        
        public IActionResult Store()
        {
           
            var products = _context.Products.ToList();

            if (products == null)
            {
                products = new List<Product>();
            }

            return View(products);
        }

        public IActionResult MyOrders()
        {
            var orders = _context.Orders.ToList();
            return View(orders);
        }
    }
}