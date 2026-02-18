using Microsoft.AspNetCore.Mvc;
using CozyComfortApp.Extensions;
using CozyComfortApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace CozyComfortApp.ViewComponents
{
    public class CartBadgeViewComponent : ViewComponent
    {
        private const string CartSessionKey = "CartItems";

        public IViewComponentResult Invoke()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey);
            int count = cart == null ? 0 : cart.Sum(i => i.Quantity);
            return View(count);
        }
    }
}
