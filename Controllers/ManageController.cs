using Microsoft.AspNetCore.Mvc;

namespace cafe_Shop_project.Controllers
{
    //for the Admin management 
    public class ManageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
