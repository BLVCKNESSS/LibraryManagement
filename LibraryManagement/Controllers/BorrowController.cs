using LibraryManagement.Models;
using LibraryManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class BorrowController : Controller
    {
        private readonly LibraryContext _context;

        public BorrowController(LibraryContext context)
        {
            _context = context;
        }

        // GET: /Borrow/Create?bookId=1
        public async Task<IActionResult> Create(int? bookId)
        {
            if (bookId == null || bookId == 0)
            {
                TempData["ErrorMessage"] = "Book ID was not provided.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {bookId}.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            if (!book.IsAvailable)
            {
                TempData["ErrorMessage"] = $"Book '{book.Title}' is currently not available.";
                return View("~/Views/Shared/NotAvailable.cshtml");
            }

            var model = new BorrowViewModel
            {
                BookId = book.BookId,
                BookTitle = book.Title
            };

            return View(model);
        }

        // POST: /Borrow/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BorrowViewModel model)
        {
            var book = await _context.Books.FindAsync(model.BookId);

            if (book == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {model.BookId}.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            if (!book.IsAvailable)
            {
                TempData["ErrorMessage"] = $"Book '{book.Title}' is currently not available.";
                return View("~/Views/Shared/NotAvailable.cshtml");
            }

            if (!ModelState.IsValid)
            {
                model.BookTitle = book.Title;
                return View(model);
            }

            try
            {
                var borrowRecord = new BorrowRecord
                {
                    BookId = book.BookId,
                    BorrowerName = model.BorrowerName,
                    BorrowerEmail = model.BorrowerEmail,
                    Phone = model.Phone,
                    BorrowDate = DateTime.UtcNow,
                    ReturnDate = null
                };

                _context.BorrowRecords.Add(borrowRecord);
                book.IsAvailable = false;

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Successfully borrowed: {book.Title}.";
                return RedirectToAction("Index", "Books");
            }
            catch
            {
                TempData["ErrorMessage"] = "Error while borrowing the book.";
                model.BookTitle = book.Title;
                return View(model);
            }
        }

        // GET: /Borrow/Return?borrowRecordId=1
        public async Task<IActionResult> Return(int? borrowRecordId)
        {
            if (borrowRecordId == null || borrowRecordId == 0)
            {
                TempData["ErrorMessage"] = "Borrow record ID was not provided.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            var borrowRecord = await _context.BorrowRecords
                .Include(br => br.Book)
                .FirstOrDefaultAsync(br => br.BorrowRecordId == borrowRecordId);

            if (borrowRecord == null)
            {
                TempData["ErrorMessage"] = $"No borrow record found with ID {borrowRecordId}.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            if (borrowRecord.ReturnDate != null)
            {
                TempData["ErrorMessage"] = $"Already returned: {borrowRecord.Book?.Title}.";
                return View("~/Views/Shared/AlreadyReturned.cshtml");
            }

            var returnViewModel = new ReturnViewModel
            {
                BorrowRecordId = borrowRecord.BorrowRecordId,
                BookTitle = borrowRecord.Book?.Title ?? "",
                BorrowerName = borrowRecord.BorrowerName,
                BorrowDate = borrowRecord.BorrowDate
            };

            return View(returnViewModel);
        }

        // POST: /Borrow/Return
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(ReturnViewModel model)
        {
            var borrowRecord = await _context.BorrowRecords
                .Include(br => br.Book)
                .FirstOrDefaultAsync(br => br.BorrowRecordId == model.BorrowRecordId);

            if (borrowRecord == null)
            {
                TempData["ErrorMessage"] = $"No borrow record found with ID {model.BorrowRecordId}.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            if (borrowRecord.ReturnDate != null)
            {
                TempData["ErrorMessage"] = $"Already returned: {borrowRecord.Book?.Title}.";
                return View("~/Views/Shared/AlreadyReturned.cshtml");
            }

            borrowRecord.ReturnDate = DateTime.UtcNow;

            if (borrowRecord.Book != null)
            {
                borrowRecord.Book.IsAvailable = true;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Successfully returned: {borrowRecord.Book?.Title}.";
            return RedirectToAction("Index", "Books");
        }
    }
}