using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace LibraryManagementSystem.Controllers
{
    public class UsersController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        IWebHostEnvironment webHostEnvironment;

        public UsersController(IWebHostEnvironment webHostEnvironment)
        {
            this.webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public IActionResult GetIndexView(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return View("Index", context.Users.ToList());
            }
            else
            {
                List<User> users = context.Users.Where(
                                        u => u.FullName.ToLower().Contains(search.ToLower()) ||
                                             u.Email.ToLower().Contains(search.ToLower()))
                                        .ToList();
                ViewBag.CurrentSearch = search;
                return View("Index", users);
            }
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(context.Users.ToList());
        }

        [HttpGet]
        public IActionResult GetDetailsView(int id)
        {
            User user = context.Users.FirstOrDefault(u => u.Id == id);
            if (user is null)
            {
                return NotFound();
            }
            else
            {
                return View("Details", user);
            }
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            User user = context.Users.FirstOrDefault(u => u.Id == id);
            if (user is null)
            {
                return NotFound();
            }
            else
            {
                return View(user);
            }
        }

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
        public IActionResult AddNew(User user)
        {
            if (ModelState.IsValid)
            {
                if (user.ImageFile != null)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(user.ImageFile.FileName)}";
                    user.ImagePath = $"\\images\\users\\{fileName}";
                    var fullPath = Path.Combine(webHostEnvironment.WebRootPath, user.ImagePath.TrimStart('\\'));
                    using var fs = new FileStream(fullPath, FileMode.Create);
                    user.ImageFile.CopyTo(fs);
                }
                else
                {
                    user.ImagePath = "\\images\\No_Image_Available.png";
                }

                context.Users.Add(user);
                context.SaveChanges();

                return RedirectToAction("GetIndexView");
            }
            else
            {
                return View("Create", user);
            }
        }

        [HttpGet]
        public IActionResult GetEditView(int id)
        {
            User user = context.Users.Find(id);
            if (user is null)
            {
                return NotFound();
            }
            else
            {
                return View("Edit", user);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            User user = context.Users.Find(id);
            if (user is null)
            {
                return NotFound();
            }
            else
            {
                return View(user);
            }
        }

        [HttpPost]
        public IActionResult EditCurrent(User user)
        {
            if (ModelState.IsValid)
            {
                if (user.ImageFile != null)
                {
                    if (user.ImagePath != "\\images\\No_Image_Available.png")
                    {
                        var oldPath = Path.Combine(webHostEnvironment.WebRootPath, user.ImagePath.TrimStart('\\'));
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(user.ImageFile.FileName)}";
                    user.ImagePath = $"\\images\\users\\{fileName}";
                    var fullPath = Path.Combine(webHostEnvironment.WebRootPath, user.ImagePath.TrimStart('\\'));
                    using var fs = new FileStream(fullPath, FileMode.Create);
                    user.ImageFile.CopyTo(fs);
                }

                context.Users.Update(user);
                context.SaveChanges();

                return RedirectToAction("GetIndexView");
            }
            else
            {
                return View("Edit", user);
            }
        }

        [HttpGet]
        public IActionResult GetDeleteView(int id)
        {
            User user = context.Users.FirstOrDefault(u => u.Id == id);
            if (user is null)
            {
                return NotFound();
            }
            else
            {
                return View("Delete", user);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            User user = context.Users.FirstOrDefault(u => u.Id == id);
            if (user is null)
            {
                return NotFound();
            }
            else
            {
                return View(user);
            }
        }

        [HttpPost]
        public IActionResult DeleteCurrent(int id)
        {
            User user = context.Users.Find(id);
            if (user != null)
            {
                if (user.ImagePath != "\\images\\No_Image_Available.png")
                {
                    var fullPath = Path.Combine(webHostEnvironment.WebRootPath, user.ImagePath.TrimStart('\\'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }

                context.Users.Remove(user);
                context.SaveChanges();
            }
            return RedirectToAction("GetIndexView");
        }
    }
}
