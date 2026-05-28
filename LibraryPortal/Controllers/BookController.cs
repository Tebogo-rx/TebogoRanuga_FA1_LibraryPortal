using LibraryPortal.Models;
using LibraryPortal.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LibraryPortal.Controllers
{
    public class BookController : Controller
    {
        private static List<Book> books = new List<Book>();

        //Index
        public ActionResult Index()
        {
            return View(books);
        }

        //Details
        public ActionResult Details(int id)
        {
            return View();
        }

        //Create
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        //Create(BookViewModel model) POST
        [HttpPost]
        public ActionResult Create(BookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var book = new Book
            {
                Title = model.Title,
                Author = model.Author,
                Genre = model.Genre,
                PublishedYear = model.PublishedYear,
                ISBN = model.ISBN
            };

            books.Add(book);

            return RedirectToAction("Index");
        }
    }
}