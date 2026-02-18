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

        // ──────────────────────────────────────────────────────────────
        //  HELPERS  – identify the logged-in distributor
        // ──────────────────────────────────────────────────────────────
        private string GetCurrentEmail() => HttpContext.Session.GetString("DistributorEmail") ?? "";

        /// Returns (dashboardActionName, viewName, displayName, themeColor)
        private (string Action, string View, string Name, string Color) GetDistributorProfile(string email)
        {
            return email.ToLower() switch
            {
                "auralogistichub@cozy.com"       => ("AuraLogisticHubDashboard",    "AuraLogisticsHub",       "Aura Logistics Hub",    "bg-dark"),
                "nexussupplychain@cozy.com"      => ("NexusSupplychainDashboard",   "NexusSupplyChain",       "Nexus Supply Chain",    "bg-primary"),
                "velocitydistribution@cozy.com"  => ("VeloCityDistributionDashboard","Velocity Distribution", "Velocity Distribution", "bg-info"),
                _ => ("", "", "", "")
            };
        }

        private string GetMyDashboardAction()
        {
            var profile = GetDistributorProfile(GetCurrentEmail());
            return string.IsNullOrEmpty(profile.Action) ? "" : profile.Action;
        }

        private IActionResult RedirectToMyDashboard()
        {
            string action = GetMyDashboardAction();
            if (string.IsNullOrEmpty(action))
                return RedirectToAction("DistributorLogin", "Account"); // Not logged in
            return RedirectToAction(action);
        }

        private void PrepareViewBagData(string name, string color, string distributorEmail)
        {
            ViewBag.DistributorName = name;
            ViewBag.ThemeColor = color;
            // Only show products assigned to THIS distributor
            ViewBag.Inventory = _context.Products
                .Where(p => p.DistributorEmail == distributorEmail)
                .ToList();
            // Only count THIS distributor's pending requests
            ViewBag.PendingRequests = _context.FactoryRequests
                .Count(r => r.Status == "Pending" && r.DistributorEmail == distributorEmail);
            ViewBag.LowStockCount = _context.Products
                .Count(p => p.StockQuantity < 5 && p.DistributorEmail == distributorEmail);
        }

        // ──────────────────────────────────────────────────────────────
        //  INDEX – auto-redirect to the logged-in user's dashboard
        // ──────────────────────────────────────────────────────────────
        public IActionResult Index()
        {
            return RedirectToMyDashboard();
        }

        // Sidebar shortcuts — all redirect to the user's own dashboard
        public IActionResult AuraLogisticsHub()    => RedirectToMyDashboard();
        public IActionResult VelocityDistribution() => RedirectToMyDashboard();
        public IActionResult NexusSupplyChain()     => RedirectToMyDashboard();

        // ──────────────────────────────────────────────────────────────
        //  DASHBOARD ACTIONS  (each one is guarded to its own user)
        // ──────────────────────────────────────────────────────────────
        public IActionResult AuraLogisticHubDashboard()
        {
            string email = GetCurrentEmail();
            if (!email.Equals("auralogistichub@cozy.com", StringComparison.OrdinalIgnoreCase))
                return RedirectToMyDashboard();

            var orders = _context.Orders
                .Where(o => o.DistributorEmail == email && o.Status != "Cancelled")
                .ToList();
            PrepareViewBagData("Aura Logistics Hub", "bg-dark", email);
            return View("AuraLogisticsHub", orders);
        }

        public IActionResult NexusSupplychainDashboard()
        {
            string email = GetCurrentEmail();
            if (!email.Equals("nexussupplychain@cozy.com", StringComparison.OrdinalIgnoreCase))
                return RedirectToMyDashboard();

            var orders = _context.Orders
                .Where(o => o.DistributorEmail == email && o.Status != "Cancelled")
                .ToList();
            PrepareViewBagData("Nexus Supply Chain", "bg-primary", email);
            return View("NexusSupplyChain", orders);
        }

        public IActionResult VeloCityDistributionDashboard()
        {
            string email = GetCurrentEmail();
            if (!email.Equals("velocitydistribution@cozy.com", StringComparison.OrdinalIgnoreCase))
                return RedirectToMyDashboard();

            var orders = _context.Orders
                .Where(o => o.DistributorEmail == email && o.Status != "Cancelled")
                .ToList();
            PrepareViewBagData("Velocity Distribution", "bg-info", email);
            return View("Velocity Distribution", orders);
        }

        // Legacy aliases — guard and redirect
        public IActionResult DirectDashboard()   => RedirectToMyDashboard();
        public IActionResult PartnersDashboard() => RedirectToMyDashboard();
        public IActionResult ExpressDashboard()  => RedirectToMyDashboard();

        // ──────────────────────────────────────────────────────────────
        //  REQUEST STOCK PAGE  (GET = show, POST = submit)
        //  Only shows THIS distributor's products
        // ──────────────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult RequestStock()
        {
            string email = GetCurrentEmail();
            var products = _context.Products
                .Where(p => p.DistributorEmail == email)
                .ToList();
            return View("RequestStock", products);
        }

        [HttpPost]
        public IActionResult RequestStock(int productId, int quantity)
        {
            string email = GetCurrentEmail();

            if (quantity <= 0)
            {
                TempData["Error"] = "Requested quantity must be greater than zero.";
                return RedirectToAction("RequestStock");
            }

            // Verify product belongs to this distributor
            var product = _context.Products.Find(productId);
            if (product == null || !product.DistributorEmail.Equals(email, StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Product not found or does not belong to your account.";
                return RedirectToAction("RequestStock");
            }

            var request = new FactoryRequest
            {
                ProductId = productId,
                ProductName = product.Name,
                RequestedQuantity = quantity,
                DistributorEmail = email,
                Status = "Pending"
            };

            _context.FactoryRequests.Add(request);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Stock request for {product.Name} (x{quantity}) sent to manufacturer!";
            return RedirectToAction("RequestStock");
        }

        // ──────────────────────────────────────────────────────────────
        //  SEND FACTORY REQUEST  (inline forms on Nexus & Velocity)
        // ──────────────────────────────────────────────────────────────
        [HttpPost]
        public IActionResult SendFactoryRequest(int productId, int qty, string? returnTo)
        {
            string email = GetCurrentEmail();

            if (qty <= 0)
            {
                TempData["Error"] = "Requested quantity must be greater than zero.";
                return RedirectToMyDashboard();
            }

            var product = _context.Products.Find(productId);
            if (product == null || !product.DistributorEmail.Equals(email, StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Product not found or does not belong to your account.";
                return RedirectToMyDashboard();
            }

            var request = new FactoryRequest
            {
                ProductId = productId,
                ProductName = product.Name,
                RequestedQuantity = qty,
                DistributorEmail = email,
                Status = "Pending"
            };

            _context.FactoryRequests.Add(request);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Stock request for {product.Name} (x{qty}) sent to manufacturer!";
            return RedirectToMyDashboard();
        }

        // ──────────────────────────────────────────────────────────────
        //  REFILL STOCK  (inline forms on the Index/main dashboard)
        // ──────────────────────────────────────────────────────────────
        [HttpPost]
        public IActionResult RefillStock(int productId, int quantity)
        {
            string email = GetCurrentEmail();

            if (quantity <= 0)
            {
                TempData["Error"] = "Requested quantity must be greater than zero.";
                return RedirectToMyDashboard();
            }

            var product = _context.Products.Find(productId);
            if (product == null || !product.DistributorEmail.Equals(email, StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Product not found or does not belong to your account.";
                return RedirectToMyDashboard();
            }

            var request = new FactoryRequest
            {
                ProductId = productId,
                ProductName = product.Name,
                RequestedQuantity = quantity,
                DistributorEmail = email,
                Status = "Pending"
            };

            _context.FactoryRequests.Add(request);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Refill request for {product.Name} (x{quantity}) sent to manufacturer!";
            return RedirectToMyDashboard();
        }

        // ──────────────────────────────────────────────────────────────
        //  DISPATCH ORDER  (Aura's button label)
        // ──────────────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult DispatchOrder()
        {
            return RedirectToMyDashboard();
        }

        [HttpPost]
        public IActionResult DispatchOrder(int orderId)
        {
            string email = GetCurrentEmail();
            var order = _context.Orders.Find(orderId);

            // Verify order belongs to this distributor
            if (order == null || !order.DistributorEmail!.Equals(email, StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Order not found or does not belong to your account.";
                return RedirectToMyDashboard();
            }

            order.Status = "Dispatched";
            _context.SaveChanges();
            TempData["SuccessMessage"] = $"Order #{orderId} has been dispatched successfully!";
            return RedirectToMyDashboard();
        }

        // ──────────────────────────────────────────────────────────────
        //  PROCESS ORDER  (Nexus "Ship" / Velocity "Manage Shipment")
        // ──────────────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult ProcessOrder(int id)
        {
            string email = GetCurrentEmail();
            var order = _context.Orders.Find(id);

            // Verify order belongs to this distributor
            if (order == null || !order.DistributorEmail!.Equals(email, StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Order not found or does not belong to your account.";
                return RedirectToMyDashboard();
            }

            order.Status = "Dispatched";
            _context.SaveChanges();
            TempData["SuccessMessage"] = $"Order #{id} has been processed and dispatched!";
            return RedirectToMyDashboard();
        }
    }
}
