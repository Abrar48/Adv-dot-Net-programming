using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    public class BookingsController : Controller
    {
        BookingsService bookingsService;

        public BookingsController(BookingsService bookingsService)
        {
            this.bookingsService = bookingsService;
        }

        public IActionResult Index()
        {
            var data = bookingsService.Get();
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new BookingDTO());
        }

        [HttpPost]
        public IActionResult Create(BookingDTO dto)
        {
            if (ModelState.IsValid)
            {
                var res = bookingsService.Create(dto);
                if (res)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data = bookingsService.Get(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(BookingDTO dto)
        {
            if (ModelState.IsValid)
            {
                var res = bookingsService.Update(dto);
                if (res)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var data = bookingsService.Get(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Delete(int id, string Decision)
        {
            if (Decision.Equals("Yes"))
            {
                bookingsService.Delete(id);
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var data = bookingsService.Get(id);
            if (data == null) return NotFound();
            return View(data);
        }
    }
}