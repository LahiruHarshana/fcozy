using Microsoft.AspNetCore.Mvc;
using CozyComfortApp.Models;
using System.Linq;

namespace CozyComfortApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly CozyComfortApp.Data.CozyDbContext _context;

        public AccountController(CozyComfortApp.Data.CozyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult DistributorLogin() => View();

        [HttpPost]
        public IActionResult DistributorLogin(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password && u.Role == "Distributor");

            if (user != null)
            {
                // Store email in session so DistributorController can identify the user
                HttpContext.Session.SetString("DistributorEmail", user.Email);

                if (user.Email.Equals("auralogistichub@cozy.com", System.StringComparison.OrdinalIgnoreCase))
                    return RedirectToAction("AuraLogisticHubDashboard", "Distributor");

                if (user.Email.Equals("nexussupplychain@cozy.com", System.StringComparison.OrdinalIgnoreCase))
                    return RedirectToAction("NexusSupplychainDashboard", "Distributor");

                if (user.Email.Equals("velocitydistribution@cozy.com", System.StringComparison.OrdinalIgnoreCase))
                    return RedirectToAction("VeloCityDistributionDashboard", "Distributor");

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid email or password. Please try again.";
            return View();
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Users.FirstOrDefault(u => u.Email == model.Email && u.Password == model.Password);

                if (user != null)
                {
                    if (user.Role == "Distributor")
                    {
                        string email = user.Email.ToLower().Trim();
                        // Store email in session so DistributorController can identify the user
                        HttpContext.Session.SetString("DistributorEmail", user.Email);

                        if (email == "auralogistichub@cozy.com")
                            return RedirectToAction("AuraLogisticHubDashboard", "Distributor");

                        if (email == "nexussupplychain@cozy.com")
                            return RedirectToAction("NexusSupplychainDashboard", "Distributor");

                        if (email == "velocitydistribution@cozy.com")
                            return RedirectToAction("VeloCityDistributionDashboard", "Distributor");

                        return RedirectToAction("Index", "Distributor");
                    }

                    if (user.Role == "Seller") return RedirectToAction("Store", "Home");
                }

                ModelState.AddModelError("LoginError", "Invalid email or password.");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Register(string role)
        {
            var model = new RegisterViewModel { Role = role ?? "Seller" };
            return View(model);
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = _context.Users.FirstOrDefault(u => u.Email == model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "This email address is already registered.");
                    return View(model);
                }

                var newUser = new User
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    Password = model.Password,
                    Role = model.Role
                };

                _context.Users.Add(newUser);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(model);
        }
    }
}