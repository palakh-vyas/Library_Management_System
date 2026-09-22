
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Library_Management_System.Models;

public class LibrariansController : Controller
{
    private readonly LibraryContext _context;

    public LibrariansController(LibraryContext context)
    {
        _context = context;
    }

    // GET: LIBRARIANS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Librarians.ToListAsync());
    }

    // GET: LIBRARIANS/Details/5
    public async Task<IActionResult> Details(int? librarianid)
    {
        if (librarianid == null)
        {
            return NotFound();
        }

        var librarian = await _context.Librarians
            .FirstOrDefaultAsync(m => m.LibrarianId == librarianid);
        if (librarian == null)
        {
            return NotFound();
        }

        return View(librarian);
    }

    // GET: LIBRARIANS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: LIBRARIANS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("LibrarianId,LibrarianName,Email,Phone,Qualification,JoiningDate")] Librarian librarian)
    {
        if (ModelState.IsValid)
        {
            _context.Add(librarian);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(librarian);
    }

    // GET: LIBRARIANS/Edit/5
    public async Task<IActionResult> Edit(int? librarianid)
    {
        if (librarianid == null)
        {
            return NotFound();
        }

        var librarian = await _context.Librarians.FindAsync(librarianid);
        if (librarian == null)
        {
            return NotFound();
        }
        return View(librarian);
    }

    // POST: LIBRARIANS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? librarianid, [Bind("LibrarianId,LibrarianName,Email,Phone,Qualification,JoiningDate")] Librarian librarian)
    {
        if (librarianid != librarian.LibrarianId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(librarian);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LibrarianExists(librarian.LibrarianId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(librarian);
    }

    // GET: LIBRARIANS/Delete/5
    public async Task<IActionResult> Delete(int? librarianid)
    {
        if (librarianid == null)
        {
            return NotFound();
        }

        var librarian = await _context.Librarians
            .FirstOrDefaultAsync(m => m.LibrarianId == librarianid);
        if (librarian == null)
        {
            return NotFound();
        }

        return View(librarian);
    }

    // POST: LIBRARIANS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? librarianid)
    {
        var librarian = await _context.Librarians.FindAsync(librarianid);
        if (librarian != null)
        {
            _context.Librarians.Remove(librarian);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool LibrarianExists(int? librarianid)
    {
        return _context.Librarians.Any(e => e.LibrarianId == librarianid);
    }
}
