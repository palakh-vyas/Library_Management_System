
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Library_Management_System.Models;

public class NewspapersController : Controller
{
    private readonly LibraryContext _context;

    public NewspapersController(LibraryContext context)
    {
        _context = context;
    }

    // GET: NEWSPAPERS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Newspapers.ToListAsync());
    }

    // GET: NEWSPAPERS/Details/5
    public async Task<IActionResult> Details(int? newspaperid)
    {
        if (newspaperid == null)
        {
            return NotFound();
        }

        var newspaper = await _context.Newspapers
            .FirstOrDefaultAsync(m => m.NewspaperId == newspaperid);
        if (newspaper == null)
        {
            return NotFound();
        }

        return View(newspaper);
    }

    // GET: NEWSPAPERS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: NEWSPAPERS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("NewspaperId,NewspaperName,Publisher,PublishDate,Price")] Newspaper newspaper)
    {
        if (ModelState.IsValid)
        {
            _context.Add(newspaper);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(newspaper);
    }

    // GET: NEWSPAPERS/Edit/5
    public async Task<IActionResult> Edit(int? newspaperid)
    {
        if (newspaperid == null)
        {
            return NotFound();
        }

        var newspaper = await _context.Newspapers.FindAsync(newspaperid);
        if (newspaper == null)
        {
            return NotFound();
        }
        return View(newspaper);
    }

    // POST: NEWSPAPERS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? newspaperid, [Bind("NewspaperId,NewspaperName,Publisher,PublishDate,Price")] Newspaper newspaper)
    {
        if (newspaperid != newspaper.NewspaperId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(newspaper);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NewspaperExists(newspaper.NewspaperId))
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
        return View(newspaper);
    }

    // GET: NEWSPAPERS/Delete/5
    public async Task<IActionResult> Delete(int? newspaperid)
    {
        if (newspaperid == null)
        {
            return NotFound();
        }

        var newspaper = await _context.Newspapers
            .FirstOrDefaultAsync(m => m.NewspaperId == newspaperid);
        if (newspaper == null)
        {
            return NotFound();
        }

        return View(newspaper);
    }

    // POST: NEWSPAPERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? newspaperid)
    {
        var newspaper = await _context.Newspapers.FindAsync(newspaperid);
        if (newspaper != null)
        {
            _context.Newspapers.Remove(newspaper);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool NewspaperExists(int? newspaperid)
    {
        return _context.Newspapers.Any(e => e.NewspaperId == newspaperid);
    }
}
