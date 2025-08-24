using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        // ================== Index ==================
        [HttpGet]
        public IActionResult Index(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return View(context.Books.ToList());
            }
            else
            {
                var books = context.Books
                                   .Where(b => b.Title.Contains(search) ||
                                              (b.Author != null && b.Author.Contains(search)))
                                   .ToList();
                ViewBag.CurrentSearch = search;
                return View(books);
            }
        }

        // ================== Details ==================
        [HttpGet]
        public IActionResult GetDetailsView(int id)
        {
            Book book = context.Books.FirstOrDefault(b => b.Id == id);
            if (book is null)
            {
                return NotFound();
            }
            return View("Details", book);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            Book book = context.Books.FirstOrDefault(b => b.Id == id);
            if (book is null)
            {
                return NotFound();
            }
            return View(book);
        }

        // ================== Create ==================
        [HttpGet]
        public IActionResult GetCreateView()
        {
            return View("Create");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddNew(Book book)
        {
            if (ModelState.IsValid)
            {
                context.Books.Add(book);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Create", book);
        }

        // ================== Edit ==================
        [HttpGet]
        public IActionResult GetEditView(int id)
        {
            Book book = context.Books.Find(id);
            if (book is null)
            {
                return NotFound();
            }
            return View("Edit", book);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Book book = context.Books.Find(id);
            if (book is null)
            {
                return NotFound();
            }
            return View(book);
        }

        [HttpPost]
        public IActionResult EditCurrent(Book book)
        {
            if (ModelState.IsValid)
            {
                context.Books.Update(book);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Edit", book);
        }

        // ================== Delete ==================
        [HttpGet]
        public IActionResult GetDeleteView(int id)
        {
            Book book = context.Books.FirstOrDefault(b => b.Id == id);
            if (book is null)
            {
                return NotFound();
            }
            return View("Delete", book);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            Book book = context.Books.FirstOrDefault(b => b.Id == id);
            if (book is null)
            {
                return NotFound();
            }
            return View(book);
        }

        [HttpPost]
        public IActionResult DeleteCurrent(int id)
        {
            Book book = context.Books.Find(id);
            if (book is not null)
            {
                context.Books.Remove(book);
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
