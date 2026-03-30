using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace Store.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly IServiceManager manager;

        public RoleController(IServiceManager manager)
        {
            this.manager = manager;
        }

        public IActionResult Index()
        {
            return View(manager.AuthService.Roles);
        }
    }
}
