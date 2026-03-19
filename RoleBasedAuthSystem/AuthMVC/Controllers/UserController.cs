using Microsoft.AspNetCore.Mvc;

namespace AuthMVC.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}