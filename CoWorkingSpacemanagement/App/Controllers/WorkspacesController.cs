using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    public class WorkspacesController : Controller
    {
        WorkspacesService workspacesService;

        public WorkspacesController(WorkspacesService workspacesService)
        {
            this.workspacesService = workspacesService;
        }

        public IActionResult Index()
        {
            var data = workspacesService.Get();
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new WorkspaceDTO());
        }

        [HttpPost]
        public IActionResult Create(WorkspaceDTO dto)
        {
            if (ModelState.IsValid)
            {
                var res = workspacesService.Create(dto);
                if (res)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data = workspacesService.Get(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(WorkspaceDTO dto)
        {
            if (ModelState.IsValid)
            {
                var res = workspacesService.Update(dto);
                if (res)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var data = workspacesService.Get(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Delete(int id, string Decision)
        {
            if (Decision.Equals("Yes"))
            {
                workspacesService.Delete(id);
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var data = workspacesService.Get(id);
            if (data == null) return NotFound();
            return View(data);
        }
    }
}