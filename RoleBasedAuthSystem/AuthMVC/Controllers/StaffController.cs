using Microsoft.AspNetCore.Mvc;

namespace AuthMVC.Controllers
{
    public class StaffController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}