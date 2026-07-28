using Microsoft.AspNetCore.Mvc;
using UgrataraConstruction.Models;
using UgrataraConstruction.Models.ViewModel;

namespace UgrataraConstruction.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(Admin admin)
        {
            var user = _context.Admin.FirstOrDefault(x =>
                x.Username == admin.Username &&
                x.Password == admin.Password);

            if (user != null)
            {
                HttpContext.Session.SetString("Admin", user.Username);
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Invalid Username or Password";
            return View();
        }

        public IActionResult Dashboard()
        {
             if (HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("Login");
            }
             DashboardViewModel model = new DashboardViewModel
             {
                TotalContacts = _context.Contacts.Count(),
                TotalQuotes = _context.QuoteRequests.Count(),
                //TotalServices = _context.Services.Count(),
                //TotalProjects = _context.Projects.Count()
             };

              return View(model);
        }
        public IActionResult Contacts(string search)
        {
             // Check if admin is logged in
            if (HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("Login");
            }

            var contacts = _context.Contacts.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                contacts = contacts.Where(c =>
                    c.YourName.Contains(search) ||
                    c.YourEmail.Contains(search));
            }

            return View(contacts.ToList());
        }
        public IActionResult ContactDetails(int id)
        {
            var contact = _context.Contacts.FirstOrDefault(c => c.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }
        [HttpPost]
        public IActionResult DeleteContact(int id)
        {
            var contact = _context.Contacts.Find(id);

            if (contact == null)
            {
                return NotFound();
            }

            _context.Contacts.Remove(contact);
            _context.SaveChanges();

            TempData["Success"] = "Contact deleted successfully.";

            return RedirectToAction(nameof(Contacts));
        }
        public IActionResult QuoteDetails(int id)
        {
            var quote = _context.QuoteRequests.FirstOrDefault(q => q.Id == id);

            if (quote == null)
            {
                return NotFound();
            }

            return View(quote);
        }
        [HttpGet]
        public IActionResult UpdateStatus(int id)
        {
            var quote = _context.QuoteRequests.Find(id);

            if (quote == null)
            {
                return NotFound();
            }

            return View(quote);
        }
        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            var quote = _context.QuoteRequests.Find(id);

            if (quote == null)
            {
                return NotFound();
            }

            quote.Status = status;

            _context.SaveChanges();

            TempData["Success"] = "Quote status updated successfully.";

            return RedirectToAction("Quotes");
        }
       public IActionResult Quotes(string search)
       {
             if (HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("Login");
            }
            var quotes = _context.QuoteRequests.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                quotes = quotes.Where(q =>
                    q.FirstName.Contains(search) ||
                    q.LastName.Contains(search) ||
                    q.Phone.Contains(search) ||
                    q.Service.Contains(search));
            }

            return View(quotes.ToList());
       }

        public IActionResult Services()
        {
            return View();
        }

        public IActionResult Projects()
        {
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index","Home");
        }
    }
}
