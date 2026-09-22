using Microsoft.AspNetCore.Mvc;
using Library_Management_System.Models;
using Library_Management_System.ViewModels;

namespace Library_Management_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly LibraryContext _context;

        public HomeController(LibraryContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            DashboardViewModel dashboard = new DashboardViewModel
            {
                TotalBooks = _context.Books.Count(),

                AvailableBooks = _context.Books.Count(b => b.IsAvailable),

                BorrowedBooks = _context.Books.Count(b => !b.IsAvailable),

                TotalBorrowRecords = _context.BorrowRecords.Count(),
                TotalNewspapers = _context.Newspapers.Count(),
                TotalMagazines = _context.Magazines.Count()
            };

            return View(dashboard);
        }
        public IActionResult Landing()
        {
            var books = _context.Books
                                .Take(3)
                                .ToList();

            return View(books);
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }

    }
}
