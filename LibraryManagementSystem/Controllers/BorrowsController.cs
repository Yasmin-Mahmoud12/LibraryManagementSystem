using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class BorrowsController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        // ================== Index ==================
        [HttpGet]
        public IActionResult GetIndexView(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                var borrows = context.Borrows
                    .Include(b => b.Book)
                    .Include(b => b.User)
                    .ToList();

                return View("Index", borrows);
            }
            else
            {
                var borrows = context.Borrows
                    .Include(b => b.Book)
                    .Include(b => b.User)
                    .Where(b => b.User.FullName.Contains(search) ||
                                b.Book.Title.Contains(search))
                    .ToList();

                ViewBag.CurrentSearch = search;
                return View("Index", borrows);
            }
        }

        [HttpGet]
        public IActionResult Index()
        {
            var borrows = context.Borrows
                .Include(b => b.Book)
                .Include(b => b.User)
                .ToList();

            return View(borrows);
        }

        // ================== Details ==================
        [HttpGet]
        public IActionResult GetDetailsView(int id)
        {
            var borrow = context.Borrows
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefault(b => b.Id == id);

            if (borrow is null)
            {
                return NotFound();
            }
            return View("Details", borrow);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var borrow = context.Borrows
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefault(b => b.Id == id);

            if (borrow is null)
            {
                return NotFound();
            }
            return View(borrow);
        }

        // ================== Create ==================
        [HttpGet]
        public IActionResult GetCreateView()
        {
            LoadDropdowns();
            return View("Create");
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Borrow borrow)
        {
            if (ModelState.IsValid)
            {
                context.Borrows.Add(borrow);
                context.SaveChanges();
                return RedirectToAction("GetIndexView");
            }
            LoadDropdowns();
            return View(borrow);
        }

        // ================== Edit ==================
        [HttpGet]
        public IActionResult GetEditView(int id)
        {
            var borrow = context.Borrows.Find(id);
            if (borrow is null)
            {
                return NotFound();
            }
            LoadDropdowns();
            return View("Edit", borrow);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var borrow = context.Borrows.Find(id);
            if (borrow is null)
            {
                return NotFound();
            }
            LoadDropdowns();
            return View(borrow);
        }

        [HttpPost]
        public IActionResult Edit(Borrow borrow)
        {
            if (ModelState.IsValid)
            {
                context.Borrows.Update(borrow);
                context.SaveChanges();
                return RedirectToAction("GetIndexView");
            }
            LoadDropdowns();
            return View(borrow);
        }

        // ================== Delete ==================
        [HttpGet]
        public IActionResult GetDeleteView(int id)
        {
            var borrow = context.Borrows
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefault(b => b.Id == id);

            if (borrow is null)
            {
                return NotFound();
            }
            return View("Delete", borrow);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var borrow = context.Borrows
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefault(b => b.Id == id);

            if (borrow is null)
            {
                return NotFound();
            }
            return View(borrow);
        }

        [HttpPost]
        public IActionResult DeleteCurrent(int id)
        {
            var borrow = context.Borrows.Find(id);
            if (borrow is null)
            {
                return NotFound();
            }

            context.Borrows.Remove(borrow);
            context.SaveChanges();

            return RedirectToAction("GetIndexView");
        }

        // ================== Helper ==================
        private void LoadDropdowns()
        {
            ViewBag.UsersSelectList = new SelectList(context.Users, "Id", "FullName");
            ViewBag.BooksSelectList = new SelectList(context.Books, "Id", "Title");
        }
    }
}
