using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AuthMVC.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;

namespace AuthMVC.Controllers
{
    public class HomeController : Controller
    {
        // 🔥 AUTO REDIRECT
        public IActionResult Index()
        {
            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            var role = jwtToken.Claims.FirstOrDefault(c => c.Type.Contains("role"))?.Value;

            if (role == "Admin")
                return RedirectToAction("Dashboard", "Admin");

            else if (role == "Staff")
                return RedirectToAction("Dashboard", "Staff");

            else
                return RedirectToAction("Dashboard", "User");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}