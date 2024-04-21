using cafe_Shop_project.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using cafe_Shop_project.Data;

namespace cafe_Shop_project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CafeDBContext _context;

        public HomeController(ILogger<HomeController> logger, CafeDBContext context)
        {
            _logger = logger;
            _context = context;
        }
        
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult>  Drinks()
        {
            var DrinksContext = _context.products.Include(e => e.category).Where(e => e.category.Name =="Drinks");
            return View(await DrinksContext.ToListAsync());
        }

        public IActionResult BestSales()
        {
            return View();
        }

        [Authorize(Roles ="user")]
        public IActionResult MyOrders()
        {
            return View();
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.products == null)
            {
                return NotFound();
            }
            var employee = await _context.products
                .Include(e => e.category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }


        public IActionResult AccountSettings()
        {
            return View();
        }

        public async Task< IActionResult> Pasrty()
        {
            if (_context.products == null)
            {
                return View();
            }
            else
            {
                var PastryContext = _context.products.Include(e => e.category).Where(e => e.category.Name == "Pasrty");
                return View(await PastryContext.ToListAsync());
            }
        }

        public async Task< IActionResult> Sweets()
        {
            var SweetsContext = _context.products.Include(e => e.category).Where(e => e.category.Name == "Sweets");
            return View(await SweetsContext.ToListAsync());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}