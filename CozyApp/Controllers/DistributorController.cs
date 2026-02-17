using Microsoft.AspNetCore.Mvc;
using CozyComfortApp.Data;
using CozyComfortApp.Models;
using System.Linq;
using System;
using System.Collections.Generic;

namespace CozyComfortApp.Controllers
{
    public class DistributorController : Controller
    {
        private readonly CozyDbContext _context;

        public DistributorController(CozyDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            string userEmail = User.Identity?.Name ?? "";

            if (userEmail.Equals("auralogistichub@cozy.com", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("AuraLogisticHubDashboard");
            else if (userEmail.Equals("nexussupplychain@cozy.com", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("NexusSupplychainDashboard");
            else if (userEmail.Equals("velocitydistribution@cozy.com", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("VeloCityDistributionDashboard");
            else
                return RedirectToAction("Index", "Home");
        }

        public IActionResult DirectDashboard()
        {
            string userEmail = "auralogistichub@cozy.com";
            var orders = _context.Orders.Where(o => o.DistributorEmail == userEmail && o.Status != "Cancelled").ToList();
            PrepareViewBagData("Aura Logistics Hub", "bg-dark");
            return View(orders);
        }

        public IActionResult AuraLogisticHubDashboard()
        {
            string userEmail = "auralogistichub@cozy.com";
            var orders = _context.Orders.Where(o => o.DistributorEmail == userEmail && o.Status != "Cancelled").ToList();
            PrepareViewBagData("Aura Logistics Hub", "bg-dark");
            return View("AuraLogisticsHub", orders);
        }

        public IActionResult PartnersDashboard()
        {
            string userEmail = "nexussupplychain@cozy.com";
            PrepareViewBagData("Nexus Supply Chain", "bg-primary");
            var orders = _context.Orders.Where(o => o.DistributorEmail == userEmail && o.Status != "Cancelled").ToList();
            return View(orders);
        }

        public IActionResult NexusSupplychainDashboard()
        {
            string userEmail = "nexussupplychain@cozy.com";
            PrepareViewBagData("Nexus Supply Chain", "bg-primary");
            var orders = _context.Orders.Where(o => o.DistributorEmail == userEmail && o.Status != "Cancelled").ToList();
            return View("NexusSupplyChain", orders);
        }

        public IActionResult ExpressDashboard()
        {
            string userEmail = "velocitydistribution@cozy.com";
            PrepareViewBagData("Velocity Distribution", "bg-info");
            var orders = _context.Orders.Where(o => o.DistributorEmail == userEmail && o.Status != "Cancelled").ToList();
            return View(orders);
        }

        public IActionResult VeloCityDistributionDashboard()
        {
            string userEmail = "velocitydistribution@cozy.com";
            PrepareViewBagData("Velocity Distribution", "bg-info");
            var orders = _context.Orders.Where(o => o.DistributorEmail == userEmail && o.Status != "Cancelled").ToList();
            return View("Velocity Distribution", orders);
        }

        private void PrepareViewBagData(string name, string color)
        {
            ViewBag.DistributorName = name;
            ViewBag.ThemeColor = color;
            ViewBag.Inventory = _context.Products.ToList();
            ViewBag.PendingRequests = _context.FactoryRequests.Count(r => r.Status == "Pending");
            ViewBag.LowStockCount = _context.Products.Count(p => p.StockQuantity < 5);
        }

        [HttpPost]
        public IActionResult SendFactoryRequest(int productId, string productName, int qty)
        {
            if (qty <= 0)
            {
                TempData["Error"] = "Requested quantity must be greater than zero.";
                return RedirectToAction("Index");
            }

            var request = new FactoryRequest
            {
                ProductId = productId,
                ProductName = productName,
                RequestedQuantity = qty,
                Status = "Pending"
            };

            _context.FactoryRequests.Add(request);
            _context.SaveChanges();

            TempData["Success"] = "Stock request sent to manufacturer!";
            return RedirectToAction("Index");
        }
    }
}