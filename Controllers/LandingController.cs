using Microsoft.AspNetCore.Mvc;

namespace LMS.Controllers
{
    public class LandingController : Controller
    {
        public IActionResult Index() => View();
    }
}
