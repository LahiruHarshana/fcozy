using Microsoft.AspNetCore.Mvc;
using CozyComfortApp.Models;
using CozyComfortApp.Data;
using System.Collections.Generic;
using System.Linq;
using System;

namespace CozyComfortApp.Controllers
{
    public class CartController : Controller
    {
        private readonly CozyDbContext _context;
        private static List<CartItem> _cartItems = new List<CartItem>();

        public CartController(CozyDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.GrandTotal = _cartItems.Sum(i => i.UnitPrice * i.Quantity);
            return View(_cartItems);
        }

        [HttpPost]
        public IActionResult AddToCart(int productId, string productName, decimal price, int quantity)
        {
            var existingItem = _cartItems.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null) existingItem.Quantity += quantity;
            else
            {
                _cartItems.Add(new CartItem { ProductId = productId, ProductName = productName, UnitPrice = price, Quantity = quantity });
            }
            return RedirectToAction("Index");
        }

        public IActionResult GetQuotations()
        {
            if (_cartItems.Count == 0) return RedirectToAction("Index");
            decimal cartSubtotal = _cartItems.Sum(i => i.UnitPrice * i.Quantity);

            var quotes = new List<QuotationViewModel>
            {
                new QuotationViewModel { DistributorName = "Aura Logistics Hub", Price = cartSubtotal - 150.00m },
                new QuotationViewModel { DistributorName = "Nexus Supply Chain", Price = cartSubtotal },
                new QuotationViewModel { DistributorName = "Velocity Distribution", Price = cartSubtotal + 100.00m }
            };

            decimal minPrice = quotes.Min(q => q.Price);
            foreach (var q in quotes) { if (q.Price == minPrice) q.IsBestPrice = true; }

            var model = new QuotationSummaryViewModel { Quotations = quotes, Subtotal = cartSubtotal, TotalItems = _cartItems.Sum(i => i.Quantity) };
            return View(model);
        }

        [HttpGet]
        public IActionResult Checkout(string distributor, decimal total)
        {
            if (_cartItems.Count == 0) return RedirectToAction("Index");
            var model = new CheckoutViewModel
            {
                DistributorName = distributor ?? "Aura Logistics Hub",
                Quantity = _cartItems.Sum(i => i.Quantity),
                UnitPrice = _cartItems.Count > 0 ? _cartItems[0].UnitPrice : 0
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult PlaceOrder(CheckoutViewModel model)
        {
            if (_cartItems.Count == 0) return RedirectToAction("Index");

            string distributorEmail = "";
            string selectedDist = (model.DistributorName ?? "").ToLower().Trim();

            if (selectedDist.Contains("aura")) distributorEmail = "auralogistichub@cozy.com";
            else if (selectedDist.Contains("nexus")) distributorEmail = "nexussupplychain@cozy.com";
            else if (selectedDist.Contains("velocity")) distributorEmail = "velocitydistribution@cozy.com";

            foreach (var item in _cartItems)
            {
                var newOrder = new Order
                {
                    SellerEmail = model.Email ?? "Customer@gmail.com",
                    CustomerName = model.CustomerName,
                    DistributorEmail = distributorEmail,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    TotalAmount = item.Quantity * item.UnitPrice,
                    Status = "Pending"
                };
                _context.Orders.Add(newOrder);
            }
            _context.SaveChanges();
            _cartItems.Clear();
            return RedirectToAction("OrderSuccess", new { orderId = "ORD" + DateTime.Now.Ticks, distributor = model.DistributorName });
        }

        public IActionResult OrderSuccess(string orderId, string distributor)
        {
            var model = new OrderSuccessViewModel
            {
                OrderId = orderId ?? "ORD-UNKNOWN",
                DistributorName = distributor ?? "Aura Logistics Hub",
                EstimatedDelivery = DateTime.Now.AddDays(5).ToString("MMM dd, yyyy")
            };
            return View(model);
        }
    }
}