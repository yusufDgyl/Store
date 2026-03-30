using Entities.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using System.Threading.Tasks;

namespace Store.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class UserController : Controller
    {
        private readonly IServiceManager manager;

        public UserController(IServiceManager manager)
        {
            this.manager = manager;
        }

        public IActionResult Index()
        {
            var users = manager.AuthService.GetAllUsers();
            return View(users);
        }

        public IActionResult Create()
        {
            return View(new UserDtoForCreation()
            {
                Roles = new HashSet<string>(manager.AuthService.Roles.Select(r => r.Name).ToList())
            });
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] UserDtoForCreation userDto)
        {
            var result = await manager.AuthService.CreateUser(userDto);
            return result.Succeeded ? RedirectToAction("Index") : View();
        }
        public async Task<IActionResult> Update([FromRoute(Name = "id")] string id)
        {
            var user = await manager.AuthService.GetOneUserForUpdate(id);
            return View(user);
        }
        [HttpPost]
        public async Task<IActionResult> Update([FromForm] UserDtoForUpdate userDto)
        {
            if (ModelState.IsValid)
            {
                await manager.AuthService.Update(userDto);
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> ResetPassword([FromRoute(Name = "id")] string id)
        {
            return View(new ResetPasswordDto()
            {
                UserName = id
            });
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword([FromForm] ResetPasswordDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await manager.AuthService.ResetPassword(model);
            return result.Succeeded
                ? RedirectToAction("Index") : View();

        }
        [HttpPost]
        public async Task<IActionResult> Delete([FromForm] UserDto userDto)
        {
            var result =await manager.AuthService.DeleteOneUser(userDto.UserName);

            return result.Succeeded
                ? RedirectToAction("Index")
                : View();   
        }
    }
}
