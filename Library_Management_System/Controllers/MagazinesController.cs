
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Library_Management_System.Models;

public class MagazinesController : Controller
{
    private readonly LibraryContext _context;

    public MagazinesController(LibraryContext context)
    {
        _context = context;
    }

    // GET: MAGAZINES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Magazines.ToListAsync());
    }

    // GET: MAGAZINES/Details/5
    public async Task<IActionResult> Details(int? magazineid)
    {
        if (magazineid == null)
        {
            return NotFound();
        }

        var magazine = await _context.Magazines
            .FirstOrDefaultAsync(m => m.MagazineId == magazineid);
        if (magazine == null)
        {
            return NotFound();
        }

        return View(magazine);
    }

    // GET: MAGAZINES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MAGAZINES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MagazineId,Title,Publisher,IssueNumber,PublishedDate")] Magazine magazine)
    {
        if (ModelState.IsValid)
        {
            _context.Add(magazine);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(magazine);
    }

    // GET: MAGAZINES/Edit/5
    public async Task<IActionResult> Edit(int? magazineid)
    {
        if (magazineid == null)
        {
            return NotFound();
        }

        var magazine = await _context.Magazines.FindAsync(magazineid);
        if (magazine == null)
        {
            return NotFound();
        }
        return View(magazine);
    }

    // POST: MAGAZINES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? magazineid, [Bind("MagazineId,Title,Publisher,IssueNumber,PublishedDate")] Magazine magazine)
    {
        if (magazineid != magazine.MagazineId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(magazine);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MagazineExists(magazine.MagazineId))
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
        return View(magazine);
    }

    // GET: MAGAZINES/Delete/5
    public async Task<IActionResult> Delete(int? magazineid)
    {
        if (magazineid == null)
        {
            return NotFound();
        }

        var magazine = await _context.Magazines
            .FirstOrDefaultAsync(m => m.MagazineId == magazineid);
        if (magazine == null)
        {
            return NotFound();
        }

        return View(magazine);
    }

    // POST: MAGAZINES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? magazineid)
    {
        var magazine = await _context.Magazines.FindAsync(magazineid);
        if (magazine != null)
        {
            _context.Magazines.Remove(magazine);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MagazineExists(int? magazineid)
    {
        return _context.Magazines.Any(e => e.MagazineId == magazineid);
    }
}
