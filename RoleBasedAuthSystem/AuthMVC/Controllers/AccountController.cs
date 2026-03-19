using Microsoft.AspNetCore.Mvc;
using AuthMVC.Models;
using System.Text;
using System.Text.Json;

namespace AuthMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        // 🔥 LOGIN
       
        [HttpPost]
public async Task<IActionResult> Login(LoginViewModel model)
{
    var client = _httpClientFactory.CreateClient();

    var json = JsonSerializer.Serialize(model);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    var response = await client.PostAsync("http://localhost:5054/api/auth/login", content);

    if (!response.IsSuccessStatusCode)
    {
        var error = await response.Content.ReadAsStringAsync();
        ViewBag.Error = error; // 🔥 SHOW REAL ERROR
        return View();
    }

    var result = await response.Content.ReadAsStringAsync();
    var tokenObj = JsonSerializer.Deserialize<JsonElement>(result);
    var token = tokenObj.GetProperty("token").GetString();

    HttpContext.Session.SetString("JWToken", token);

    return RedirectToAction("Dashboard", "Home");
}
        // 🔥 REGISTER (WITH ROLE)
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            var client = _httpClientFactory.CreateClient();

            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PostAsync("http://localhost:5054/api/auth/register", content);

            ViewBag.Message = "Registered! Wait for admin approval.";

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}