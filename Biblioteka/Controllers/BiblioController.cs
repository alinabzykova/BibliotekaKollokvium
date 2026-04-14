using Microsoft.AspNetCore.Mvc;
using Biblioteka.Models;

namespace Biblioteka.Controllers
{
    public class BiblioController : Controller
    {
        static List<Book> books = new List<Book>()
        {
            new Book { Id = 1, Title = "Война и Мир", Author = "Лев Николаевич Толстой", IsTaken = false },
            new Book { Id = 2, Title = "Преступление и Наказание", Author = "Федор Михайлович Достоевский", IsTaken = true }
        };

        public IActionResult Index()
        {
            return View(books);
        }

        public IActionResult Toggle(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);
            if (book != null)
            {
                book.IsTaken = !book.IsTaken;
            }

            return RedirectToAction("Index");
        }

        public IActionResult Add(int? id)
        {
            if (id == null)
                return View(new Book());

            var book = books.FirstOrDefault(x => x.Id == id);

            if (book == null)
                return RedirectToAction("Index");

            return View(book);
        }

        [HttpPost]
        public IActionResult Add(Book book)
        {
            if (!ModelState.IsValid)
                return View(book);

            if (book.Id == 0)
            {
                book.Id = books.Count + 1;
                books.Add(book);
            }
            else
            {
                var old = books.FirstOrDefault(x => x.Id == book.Id);
                if (old != null)
                {
                    old.Title = book.Title;
                    old.Author = book.Author;
                    old.LastTakeDate = book.LastTakeDate;
                    old.ReaderName = book.ReaderName;
                    old.IsTaken = book.IsTaken;
                }
            }

            return RedirectToAction("Index");
        }
    }
}
