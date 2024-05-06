using cafe_Shop_project.Models;
using cafe_Shop_project.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using cafe_Shop_project.Data;

namespace cafe_Shop_project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CafeDBContext _context;
        private readonly UserManager<User> _userManager;

        public HomeController(ILogger<HomeController> logger, CafeDBContext context, UserManager<User> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Drinks()
        {
            var DrinksContext = _context.products.Include(e => e.category).Where(e => e.category.Name == "Drinks");
            return View(await DrinksContext.ToListAsync());
        }

        public IActionResult BestSales()
        {
            var orders = _context.orders.Include(o => o.BasketItems).ToList();

            var allBasketItems = orders.SelectMany(o => o.BasketItems).ToList();

            var productCounts = allBasketItems
                .GroupBy(item => item.ProductId)
                .Select(group => new
                {
                    ProductId = group.Key,
                    Count = group.Count()
                })
                .ToList();

            var sortedProductCounts = productCounts.OrderByDescending(pc => pc.Count).ToList();

            var bestSellingProduct = sortedProductCounts.FirstOrDefault();

            var bestSellingProductIds = sortedProductCounts.Select(pc => pc.ProductId).Take(5);

            var bestSellingProductDetails = _context.products.Where(p => bestSellingProductIds.Contains(p.Id)).ToList();

            return View(bestSellingProductDetails);
        }

        [HttpGet]
        [Authorize(Roles = "deleviry")]
        public async Task <IActionResult> Orders()
        {
            var orders = _context.orders.Join(
            _context.deliveries,
            order => order.Id,
            delivery => delivery.OrderId,
            (order, delivery) => new { Order = order, Delivery = delivery })
                .Where(c => c.Order.PaymentDate.Day == DateTime.Today.Day && !c.Delivery.IsDelivered)
                .Select(c => c.Order).Include(c => c.User);

            return View(await orders.ToListAsync());
        }

        [HttpPost]
        [Authorize(Roles = "deleviry")]
        public async Task<IActionResult> Orders(int id, [Bind("Id")] Orders ord)
        {
            if (id != ord.Id)
            {
                return NotFound();
            }
            else
            {
                var delivery = await _context.deliveries.FirstOrDefaultAsync(c => c.OrderId == id);
                if (delivery == null)
                {
                    return NotFound();
                }

                delivery.IsDelivered = true;
                _context.deliveries.Update(delivery);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
       

        private readonly List<Product> _products = new List<Product>
        {
        new Product { Id = 1, product_Name = "Big Siz" },
        new Product { Id = 2, product_Name = "Medium Siz" },
        new Product { Id = 3, product_Name = "Small Siz" }
        };

        public async Task< IActionResult> MyOrders()
        {
            //var viewModel = new ProductViewModel
            //{
            //    Products = _products,
            //    Quantities = new Dictionary<int, int>()
            //};
            var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
            if (user == null)
            {
                //If User does not exists, redirect to the Login Page
                return RedirectToAction("Login", "Account");
            }
            string userId = user.Id;
            var ord = _context.orders.Include(s => s.User).Where(s => s.UserId == userId);
            return View(await ord.ToListAsync());
        }

        [HttpPost]
        public IActionResult AddToBasket(int productId, string productName, int quantity, decimal price, string description, string imgPath)
        {
            var basketItem = new BasketItem
            {
                ProductId = productId,
                Product_Name = productName,
                Quantity = quantity,
                Price = price,
                Description = description,
                ImgPath = imgPath
            };

            // Retrieve or initialize the basket from the session
            var basket = HttpContext.Session.GetObject<List<BasketItem>>("Basket") ?? new List<BasketItem>();

            // Check if the item already exists in the basket
            var existingItem = basket.FirstOrDefault(item => item.ProductId == productId);
            if (existingItem != null)
            {
                // Update the quantity of the existing item
                existingItem.Quantity += quantity;
            }
            else
            {
                // Add the new item to the basket
                basket.Add(basketItem);
            }

            // Store the updated basket in the session
            HttpContext.Session.SetObject("Basket", basket);

            return RedirectToAction("Basket");
        }

        [HttpGet]
        public IActionResult Basket()
        {
            var basketItems = HttpContext.Session.GetObject<List<BasketItem>>("Basket") ?? new List<BasketItem>();

            return View(basketItems);
        }


        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            var basket = HttpContext.Session.GetObject<List<BasketItem>>("Basket");

            var itemToUpdate = basket.FirstOrDefault(item => item.ProductId == productId);
            if (itemToUpdate != null)
            {
                itemToUpdate.Quantity = quantity;
            }

            HttpContext.Session.SetObject("Basket", basket);

            return RedirectToAction("Basket");
        }

        [HttpPost]
        public IActionResult RemoveFromBasket(int productId)
        {
            var basket = HttpContext.Session.GetObject<List<BasketItem>>("Basket");

            var itemToRemove = basket.FirstOrDefault(item => item.ProductId == productId);
            if (itemToRemove != null)
            {
                basket.Remove(itemToRemove);
            }

            HttpContext.Session.SetObject("Basket", basket);

            return RedirectToAction("Basket");
        }
        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            var basketItems = HttpContext.Session.GetObject<List<BasketItem>>("Basket");
            if (basketItems == null || basketItems.Count == 0)
            {
                // Handle empty basket case
                return RedirectToAction("Basket");
            }
            var Orders = new Orders
            {
                BasketItems = basketItems,
                Total = basketItems.Sum(item => item.Price * item.Quantity)
            };
            return View(Orders);
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ProcessOrder(Orders order)
        {
            var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
            if (user == null)
            {
                //If User does not exists, redirect to the Login Page
                return RedirectToAction("Login", "Account");
            }
            string userId = user.Id;

            var basketItems = HttpContext.Session.GetObject<List<BasketItem>>("Basket");
            if (basketItems == null || basketItems.Count == 0)
            {
                // Handle empty basket case
                return RedirectToAction("Basket");
            }
            var ord = new Orders
            {
                Checknum = "",
                UserId = userId,
                PaymentDate = DateTime.Now,
                PaymentType = order.PaymentType,
                Total = basketItems.Sum(item => item.Price * item.Quantity),

            };
            await _context.orders.AddAsync(ord);
            await _context.SaveChangesAsync(); // Save changes to the database

            // Save the basket items and link them to the order
            foreach (var basketItem in basketItems)
            {
                // Link the basket item to the order

                basketItem.OrdersId = ord.Id;

                // Add the basket item to the DbSet
                await _context.baskets.AddAsync(basketItem);
            }

            await _context.SaveChangesAsync();
            var deliver = new Delivery
            {
                OrderId = ord.Id,
                IsDelivered = false,
            };
            await _context.deliveries.AddAsync(deliver);
            await _context.SaveChangesAsync();

            if (ord.PaymentType == "Card")
            {
                return RedirectToAction(nameof(CardInfo));
            }
            // Clear the basket
            HttpContext.Session.Remove("Basket");

            // Redirect to a thank you page or order confirmation page
            return RedirectToAction(nameof(OrderConfirmation));


        }

        [HttpGet]
        public IActionResult OrderConfirmation()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> OrderConfirmation(ConfomOrderViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // Model validation failed, return the view with validation errors
                    return View(model);
                }
                else
                {
                    var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
                    if (user == null)
                    {
                        //If User does not exists, redirect to the Login Page
                        return RedirectToAction("Login", "Account");
                    }
                    string userId = user.Id;
                    //var existingUser = _context.Users.FirstOrDefault(u => u.Id == userId);
                    var users = await _userManager.FindByIdAsync(userId);
                    //users.PhoneNumber = model.PhoneNumber;
                    await _userManager.SetPhoneNumberAsync(user, model.PhoneNumber);
                    users.Location = model.Location;
                    users.Name = model.Name;
                    var result = await _userManager.UpdateAsync(users); ;

                    if (result.Succeeded)
                    {
                        // Redirect to a success page or perform any further actions
                        _context.SaveChanges();

                        // Redirect to a success page or perform any further actions
                        return RedirectToAction(nameof(MyOrders));
                    }
                    return RedirectToAction(nameof(Index));
                }
                // Save the cart to the database

            }
            catch (Exception ex)
            {
                // Handle any exceptions that occur during the process
                // Log the exception or perform any other necessary actions

                ModelState.AddModelError("", "An error occurred while processing the cart. Please try again later.");
                return View(model);
            }
        }
        [HttpGet]
        public IActionResult CardInfo()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CardInfo(Cart cart)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // Model validation failed, return the view with validation errors
                    return View(cart);
                }
                var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
                if (user == null)
                {
                    //If User does not exists, redirect to the Login Page
                    return RedirectToAction("Login", "Account");
                }
                string userId = user.Id;


                var cartinfo = new Cart
                {

                    CVV = cart.CVV,
                    ExpDate = cart.ExpDate,
                    cardnum = cart.cardnum,
                    UserId = userId,
                };
                // Save the cart to the database
                _context.carts.Add(cartinfo);
                _context.SaveChanges();

                // Redirect to a success page or perform any further actions
                return RedirectToAction(nameof(OrderConfirmation));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while processing the cart. Please try again later.");
                ViewBag.mes = ex;
                return View(cart);
            }
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.products == null)
            {
                return NotFound();
            }
            var product = await _context.products
                .Include(e => e.category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [Authorize]
        public IActionResult AccountSettings()
        {
            var users = _userManager.GetUserAsync(User).Result;
            return View(users);

        }

        public async Task<IActionResult> Pasrty()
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

        public async Task<IActionResult> Sweets()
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
    public static class SessionExtensions
    {
        public static T GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }

        public static void SetObject<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }
    }
}