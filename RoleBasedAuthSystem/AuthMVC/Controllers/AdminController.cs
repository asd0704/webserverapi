using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;

namespace AuthMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // 🔥 ADMIN DASHBOARD
        public async Task<IActionResult> Dashboard()
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            // 🔐 ROLE PROTECTION
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var role = jwt.Claims.FirstOrDefault(c => c.Type.Contains("role"))?.Value;

            if (role != "Admin")
                return RedirectToAction("Dashboard", "Home");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("http://localhost:5054/api/auth/pending");

            if (!response.IsSuccessStatusCode)
                return View(new List<UserVM>());

            var data = await response.Content.ReadAsStringAsync();

            var users = JsonSerializer.Deserialize<List<UserVM>>(data,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(users ?? new List<UserVM>());
        }

        // 🔥 APPROVE USER
        public async Task<IActionResult> Approve(int id)
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await client.PostAsync(
                $"http://localhost:5054/api/auth/approve/{id}", null);

            // Optional: handle failure
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Approval failed";
            }

            return RedirectToAction("Dashboard");
        }

        // 🔥 REJECT USER
        public async Task<IActionResult> Reject(int id)
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await client.PostAsync(
                $"http://localhost:5054/api/auth/reject/{id}", null);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Reject failed";
            }

            return RedirectToAction("Dashboard");
        }
    }

    // 🔥 VIEW MODEL
    public class UserVM
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
    }
}