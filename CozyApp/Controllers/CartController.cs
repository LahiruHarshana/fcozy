using Microsoft.AspNetCore.Mvc;
using CozyComfortApp.Models;
using CozyComfortApp.Data;
using System.Collections.Generic;
using System.Linq;
using System;
using CozyComfortApp.Extensions; // Import extensions
using Microsoft.AspNetCore.Http; // Import Http

namespace CozyComfortApp.Controllers
{
    public class CartController : Controller
    {
        private readonly CozyDbContext _context;
        private const string CartSessionKey = "CartItems";

        public CartController(CozyDbContext context)
        {
            _context = context;
        }

        // Helper property to get/set cart from Session
        private List<CartItem> Cart
        {
            get
            {
                var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey);
                return cart ?? new List<CartItem>();
            }
            set
            {
                HttpContext.Session.SetObjectAsJson(CartSessionKey, value);
            }
        }

        public IActionResult Index()
        {
            var cart = Cart;
            ViewBag.GrandTotal = cart.Sum(i => i.UnitPrice * i.Quantity);
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity)
        {
            var product = _context.Products.Find(productId);
            if (product == null)
            {
                return NotFound();
            }

            var cart = Cart;
            var existingItem = cart.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null) existingItem.Quantity += quantity;
            else
            {
                cart.Add(new CartItem { ProductId = productId, ProductName = product.Name, ImageName = product.ImageName, UnitPrice = product.Price, Quantity = quantity });
            }
            Cart = cart; // Save back to session
            return RedirectToAction("Index");
        }

        public IActionResult GetQuotations()
        {
            var cart = Cart;
            if (cart.Count == 0) return RedirectToAction("Index");
            decimal cartSubtotal = cart.Sum(i => i.UnitPrice * i.Quantity);

            var quotes = new List<QuotationViewModel>
            {
                new QuotationViewModel { DistributorName = "Aura Logistics Hub", Price = cartSubtotal - 150.00m },
                new QuotationViewModel { DistributorName = "Nexus Supply Chain", Price = cartSubtotal },
                new QuotationViewModel { DistributorName = "Velocity Distribution", Price = cartSubtotal + 100.00m }
            };

            decimal minPrice = quotes.Min(q => q.Price);
            foreach (var q in quotes) { if (q.Price == minPrice) q.IsBestPrice = true; }

            var model = new QuotationSummaryViewModel { Quotations = quotes, Subtotal = cartSubtotal, TotalItems = cart.Sum(i => i.Quantity) };
            return View(model);
        }

        [HttpGet]
        public IActionResult Checkout(string distributor, decimal total)
        {
            var cart = Cart;
            if (cart.Count == 0) return RedirectToAction("Index");
            var model = new CheckoutViewModel
            {
                DistributorName = distributor ?? "Aura Logistics Hub",
                Quantity = cart.Sum(i => i.Quantity),
                UnitPrice = cart.Count > 0 ? cart[0].UnitPrice : 0
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult PlaceOrder(CheckoutViewModel model)
        {
            var cart = Cart;
            if (cart.Count == 0) return RedirectToAction("Index");

            string distributorEmail = "";
            string selectedDist = (model.DistributorName ?? "").ToLower().Trim();

            if (selectedDist.Contains("aura")) distributorEmail = "auralogistichub@cozy.com";
            else if (selectedDist.Contains("nexus")) distributorEmail = "nexussupplychain@cozy.com";
            else if (selectedDist.Contains("velocity")) distributorEmail = "velocitydistribution@cozy.com";

            foreach (var item in cart)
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
            
            // Clear the cart in session
            Cart = new List<CartItem>(); 
            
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