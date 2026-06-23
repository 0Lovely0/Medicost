using Microsoft.AspNetCore.Mvc;

namespace MedicostReact.Server.Controllers
{
    public class PublicController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
