using Microsoft.AspNetCore.Mvc;
using UgrataraConstruction.Models;

namespace UgrataraConstruction.Controllers
{
    public class HomeController : Controller
    {
       private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult About()
        {
            return View();
        }
        [HttpPost]
        public IActionResult About(QuoteRequest quote)
        {
            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key} : {error.ErrorMessage}");
                    }
                }

                return View(quote);
            }

            _context.QuoteRequests.Add(quote);
            _context.SaveChanges();

            TempData["Success"] = "Saved Successfully";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Blog()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Blog(QuoteRequest quote)
        {
            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key} : {error.ErrorMessage}");
                    }
                }

                return View(quote);
            }

            _context.QuoteRequests.Add(quote);
            _context.SaveChanges();

            TempData["Success"] = "Saved Successfully";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Projects()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Projects(QuoteRequest quote)
        {
            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key} : {error.ErrorMessage}");
                    }
                }

                return View(quote);
            }

            _context.QuoteRequests.Add(quote);
            _context.SaveChanges();

            TempData["Success"] = "Saved Successfully";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Services()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Services(QuoteRequest quote)
        {
            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key} : {error.ErrorMessage}");
                    }
                }

                return View(quote);
            }

            _context.QuoteRequests.Add(quote);
            _context.SaveChanges();

            TempData["Success"] = "Saved Successfully";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Contact()
        {
             
            ContactPageViewModel model = new ContactPageViewModel
            {
                Contact = new Contact(),
                QuoteRequest = new QuoteRequest()
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult Contact(ContactPageViewModel model)
        {
            
             ModelState.Remove("QuoteRequest");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Contacts.Add(model.Contact);
            _context.SaveChanges();

            TempData["Success"] = "Saved Successfully";

            return RedirectToAction(nameof(Contact));
        }
        [HttpPost]
        public IActionResult QuoteRequest(ContactPageViewModel model)
        {
                ModelState.Remove("Contact");

                if (!ModelState.IsValid)
                {
                    return View("Contact", model);
                }

                _context.QuoteRequests.Add(model.QuoteRequest);
                _context.SaveChanges();

               TempData["Success"] = "Saved Successfully";

            return RedirectToAction("Contact");
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(QuoteRequest quote)
        {
            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key} : {error.ErrorMessage}");
                    }
                }

                return View(quote);
            }

            _context.QuoteRequests.Add(quote);
            _context.SaveChanges();

            TempData["Success"] = "Saved Successfully";
            return RedirectToAction("Index");
        }
    }
}
