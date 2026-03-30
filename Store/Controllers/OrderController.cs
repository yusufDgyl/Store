using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace Store.Controllers
{
    public class OrderController : Controller
    {
        private readonly IServiceManager manager;
        private readonly Cart cart;

        public OrderController(Cart cart, IServiceManager manager)
        {
            this.cart = cart;
            this.manager = manager;
        }

        [Authorize]
        public ViewResult Checkout()
        {
            return View(new Order());
        }
        [HttpPost]
        public IActionResult Checkout([FromForm] Order order)
        {
            if(cart.Lines.Count()  == 0)
            {
                ModelState.AddModelError("", "Sorry, your cart is empty.");
            }

            if(ModelState.IsValid)
            {
                order.Lines = cart.Lines.ToArray();
                manager.OrderService.SaveOrder(order);
                cart.Clear();
                return RedirectToPage("/complete", new { orderId = order.OrderId });
            }
            else
            {
                return View();
            }
        }
    }
}
