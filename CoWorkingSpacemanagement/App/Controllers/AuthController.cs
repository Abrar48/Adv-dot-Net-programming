using BLL.DTOs;
using DAL.EF;
using DAL.EF.Tables;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace App.Controllers
{
    public class AuthController : Controller
    {
        CoWorkingDbContext db;

        public AuthController(CoWorkingDbContext db)
        {
            this.db = db; 
        }

        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("UserName") != null)
            {
                ViewBag.UserName = HttpContext.Session.GetString("UserName");
                ViewBag.Role = HttpContext.Session.GetString("UserRole");
                return View();
            }
            return Unauthorized();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string Email, string Password)
        {
            var hashed = GetMd5(Password);

            var user = (from u in db.Users
                        where u.Email == Email && u.Password == hashed
                        select u).SingleOrDefault();

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Name);
                HttpContext.Session.SetString("UserRole", user.Role);

                return RedirectToAction("Dashboard");
            }

            TempData["Msg"] = "Email or Password invalid";
            return View();
        }

        [HttpGet]
        public IActionResult Registration()
        {
            return View(new UserDTO());
        }

        [HttpPost]
        public IActionResult Registration(UserDTO model)
        {
            if (model == null)
                return View(new UserDTO());

            if (ModelState.IsValid)
            {
                var user = new User()
                {
                    Name = model.Name,
                    Email = model.Email,
                    Password = GetMd5(model.Password),
                    Role = "User",
                    CreatedAt = DateTime.Now
                };

                db.Users.Add(user);
                db.SaveChanges();

                TempData["Msg"] = "Registration successful! You can now login.";
                return RedirectToAction("Login");
            }

            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        string GetMd5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                    sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }
    }
}