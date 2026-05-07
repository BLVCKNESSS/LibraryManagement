using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var books = await _context.Books
                    .Include(b => b.BorrowRecords)
                    .AsNoTracking()
                    .ToListAsync();

                return View(books);
            }
            catch
            {
                TempData["ErrorMessage"] = "An error occurred while loading the books.";
                return View("~/Views/Shared/Error.cshtml");
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || id == 0)
            {
                TempData["ErrorMessage"] = "Book ID was not provided.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            try
            {
                var book = await _context.Books.FirstOrDefaultAsync(m => m.BookId == id);

                if (book == null)
                {
                    TempData["ErrorMessage"] = $"No book found with ID {id}.";
                    return View("~/Views/Shared/NotFound.cshtml");
                }

                return View(book);
            }
            catch
            {
                TempData["ErrorMessage"] = "An error occurred.";
                return View("~/Views/Shared/Error.cshtml");
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (!ModelState.IsValid)
            {
                return View(book);
            }

            try
            {
                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Successfully added: {book.Title}.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["ErrorMessage"] = "Error adding book.";
                return View(book);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || id == 0)
            {
                TempData["ErrorMessage"] = "Book ID was not provided.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            var book = await _context.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.BookId == id);

            if (book == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {id}.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, Book book)
        {
            if (id == null || id != book.BookId)
            {
                TempData["ErrorMessage"] = "Invalid book ID.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            if (!ModelState.IsValid)
            {
                return View(book);
            }

            var existingBook = await _context.Books.FindAsync(id);
            if (existingBook == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {id}.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            try
            {
                existingBook.Title = book.Title;
                existingBook.Author = book.Author;
                existingBook.ISBN = book.ISBN;
                existingBook.PublishedDate = book.PublishedDate;

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Successfully updated: {book.Title}.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["ErrorMessage"] = "Error updating book.";
                return View(book);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id == 0)
            {
                TempData["ErrorMessage"] = "Book ID was not provided.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            var book = await _context.Books.FirstOrDefaultAsync(m => m.BookId == id);

            if (book == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {id}.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {id}.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            try
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Successfully deleted: {book.Title}.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["ErrorMessage"] = "Error deleting book.";
                return View("~/Views/Shared/Error.cshtml");
            }
        }
    }
}