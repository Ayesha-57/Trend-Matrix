using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using MyfirstWebApp.Models;
using System.Linq;

namespace MyfirstWebApp.Controllers
{
    public class AccountController : Controller
    {
        // 🌟 In-Memory Simulation for 2-Day Sprint Speed (Can link to DbContext later tonight!)
        private static List<User> _users = new List<User>();

        [HttpGet("Register")]
        public IActionResult Register() => View();

        [HttpPost("Register")]
        [ValidateAntiForgeryToken]
        public IActionResult Register(string fullName, string email, string password)
        {
            if (_users.Any(u => u.Email == email))
            {
                TempData["Notification"] = "This email address is already registered! 🛑";
                TempData["NotificationType"] = "danger";
                return View("~/Views/Account/Register.cshtml");
            }

            var newUser = new User
            {
                Id = _users.Count + 1,
                FullName = fullName,
                Email = email,
                PasswordHash = password // Mocking hashing for rapid velocity
            };
            _users.Add(newUser);

            TempData["Notification"] = "Account registered successfully! Please log in. 🎉";
            TempData["NotificationType"] = "success";
            return RedirectToAction("Login");
        }

        [HttpGet("Login")]
        public IActionResult Login() => View();

        [HttpPost("Login")]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            var user = _users.FirstOrDefault(u => u.Email == email && u.PasswordHash == password);
            if (user == null)
            {
                TempData["Notification"] = "Invalid email or matching security password credentials. ❌";
                TempData["NotificationType"] = "danger";
                return View("~/Views/Account/Login.cshtml");
            }

            // 🍪 Store User Identity cleanly inside Session State
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.FullName);

            TempData["Notification"] = $"Welcome back, {user.FullName}! ✨ Let's shop!";
            TempData["NotificationType"] = "success";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet("Logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Notification"] = "Logged out successfully. See you soon! 👋";
            TempData["NotificationType"] = "info";
            return RedirectToAction("Index", "Home");
        }
    }
}