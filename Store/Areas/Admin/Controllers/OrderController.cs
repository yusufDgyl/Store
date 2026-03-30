using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repositories.Contracts;
using Services.Contracts;

namespace Store.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly IServiceManager manager;

        public OrderController(IServiceManager manager)
        {
            this.manager = manager;
        }

        public IActionResult Index()
        {
            var orders = manager.OrderService.Orders;
            return View(orders);
        }
        [HttpPost]
        public IActionResult Complete([FromForm] int id)
        {
            manager.OrderService.Complete(id);
            return RedirectToAction("Index");
        }
    }
}
