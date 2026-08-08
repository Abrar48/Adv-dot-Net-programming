using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    public class UsersController : Controller
    {
        UsersService usersService;

        public UsersController(UsersService usersService)
        {
            this.usersService = usersService;
        }

        public IActionResult Index()
        {
            var data = usersService.Get();
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new UserDTO());
        }

        [HttpPost]
        public IActionResult Create(UserDTO dto)
        {
            if (ModelState.IsValid)
            {
                var res = usersService.Create(dto);
                if (res)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data = usersService.Get(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(UserDTO dto)
        {
            if (ModelState.IsValid)
            {
                var res = usersService.Update(dto);
                if (res)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var data = usersService.Get(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Delete(int id, string Decision)
        {
            if (Decision.Equals("Yes"))
            {
                usersService.Delete(id);
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var data = usersService.Get(id);
            if (data == null) return NotFound();
            return View(data);
        }
    }
}