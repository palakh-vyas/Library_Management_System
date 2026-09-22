using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Library_Management_System.Models;

namespace Library_Management_System.Controllers
{
    public class BorrowRecordsController : Controller
    {
        private readonly LibraryContext _context;

        public BorrowRecordsController(LibraryContext context)
        {
            _context = context;
        }

        // GET: BorrowRecords
        public async Task<IActionResult> Index()
        {
            var borrowRecords = await _context.BorrowRecords
                .Include(b => b.Book)
                .ToListAsync();

            return View(borrowRecords);
        }

        // GET: BorrowRecords/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var borrowRecord = await _context.BorrowRecords
                .Include(b => b.Book)
                .FirstOrDefaultAsync(m => m.BorrowRecordId == id);

            if (borrowRecord == null)
                return NotFound();

            return View(borrowRecord);
        }

        // GET: BorrowRecords/Create
        public IActionResult Create()
        {
            var availableBooks = _context.Books
                .Where(b => b.IsAvailable)
                .ToList();

            ViewData["BookId"] = new SelectList(
                availableBooks,
                "BookId",
                "Title");

            return View();
        }

        // POST: BorrowRecords/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("BorrowRecordId,BookId,BorrowerName,BorrowerEmail,Phone,BorrowDate,ReturnDate")]
            BorrowRecord borrowRecord)
        {
            if (ModelState.IsValid)
            {
                var book = await _context.Books.FindAsync(borrowRecord.BookId);

                if (book == null)
                    return NotFound();

                if (!book.IsAvailable)
                {
                    ModelState.AddModelError("", "This book is currently unavailable.");

                    ViewData["BookId"] = new SelectList(
                        _context.Books.Where(b => b.IsAvailable),
                        "BookId",
                        "Title");

                    return View(borrowRecord);
                }

                book.IsAvailable = false;

                _context.BorrowRecords.Add(borrowRecord);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["BookId"] = new SelectList(
                _context.Books.Where(b => b.IsAvailable),
                "BookId",
                "Title");

            return View(borrowRecord);
        }

        // GET: BorrowRecords/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var borrowRecord = await _context.BorrowRecords.FindAsync(id);

            if (borrowRecord == null)
                return NotFound();

            ViewData["BookId"] = new SelectList(
                _context.Books,
                "BookId",
                "Title",
                borrowRecord.BookId);

            return View(borrowRecord);
        }

        // POST: BorrowRecords/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("BorrowRecordId,BookId,BorrowerName,BorrowerEmail,Phone,BorrowDate,ReturnDate")]
            BorrowRecord borrowRecord)
        {
            if (id != borrowRecord.BorrowRecordId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingRecord = await _context.BorrowRecords
                        .FirstOrDefaultAsync(b => b.BorrowRecordId == borrowRecord.BorrowRecordId);

                    if (existingRecord == null)
                        return NotFound();

                    existingRecord.BorrowerName = borrowRecord.BorrowerName;
                    existingRecord.BorrowerEmail = borrowRecord.BorrowerEmail;
                    existingRecord.Phone = borrowRecord.Phone;
                    existingRecord.BorrowDate = borrowRecord.BorrowDate;
                    existingRecord.ReturnDate = borrowRecord.ReturnDate;

                    if (borrowRecord.ReturnDate != null)
                    {
                        var book = await _context.Books.FindAsync(existingRecord.BookId);

                        if (book != null)
                        {
                            book.IsAvailable = true;
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BorrowRecordExists(borrowRecord.BorrowRecordId))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["BookId"] = new SelectList(
                _context.Books,
                "BookId",
                "Title",
                borrowRecord.BookId);

            return View(borrowRecord);
        }

        // GET: BorrowRecords/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var borrowRecord = await _context.BorrowRecords
                .Include(b => b.Book)
                .FirstOrDefaultAsync(m => m.BorrowRecordId == id);

            if (borrowRecord == null)
                return NotFound();

            return View(borrowRecord);
        }

        // POST: BorrowRecords/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var borrowRecord = await _context.BorrowRecords.FindAsync(id);

            if (borrowRecord != null)
            {
                _context.BorrowRecords.Remove(borrowRecord);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool BorrowRecordExists(int id)
        {
            return _context.BorrowRecords.Any(e => e.BorrowRecordId == id);
        }
    }
}
