using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tuan5.Data;
using Tuan5.Models;

namespace Tuan5.Controllers
{
    public class BooksController : Controller
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var books = _context.Books.Include(b => b.Category);
            return View(await books.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var book = _context.Books.Include(b => b.Category)
                        .FirstOrDefault(b => b.BookId == id);
            return View(book);
        }

        public IActionResult Delete(int id)
        {
            var book = _context.Books.Find(id);

            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult CategoryStats()
        {
            var data = _context.Categories
                .Select(c => new
                {
                    Name = c.Name,
                    Count = c.Books.Count()
                }).ToList();

            return View(data);
        }

        public IActionResult CategoryMenu()
        {
            var categories = _context.Categories
                .Select(c => new
                {
                    c.CategoryId,
                    c.Name,
                    BookCount = c.Books.Count()
                }).ToList();

            return PartialView("_CategoryMenu", categories);
        }
        public IActionResult Category(int id)
        {
            var books = _context.Books
                .Include(b => b.Category)
                .Where(b => b.CategoryId == id)
                .ToList();

            return View("Index", books);
        }
    }
}