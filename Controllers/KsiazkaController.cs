
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using App.Models;
using App.Data;

public class KsiazkaController : Controller
{
    private readonly ApplicationDbContext _context;

    public KsiazkaController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: KSIAZKAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Ksiazka.ToListAsync());
    }

    // GET: KSIAZKAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ksiazka = await _context.Ksiazka
            .FirstOrDefaultAsync(m => m.Id == id);
        if (ksiazka == null)
        {
            return NotFound();
        }

        return View(ksiazka);
    }

    // GET: KSIAZKAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: KSIAZKAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Tytul,RokWydania,Gatunek,Jezyk,AutorId,Autor")] Ksiazka ksiazka)
    {
        if (ModelState.IsValid)
        {
            _context.Add(ksiazka);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(ksiazka);
    }

    // GET: KSIAZKAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ksiazka = await _context.Ksiazka.FindAsync(id);
        if (ksiazka == null)
        {
            return NotFound();
        }
        return View(ksiazka);
    }

    // POST: KSIAZKAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Tytul,RokWydania,Gatunek,Jezyk,AutorId,Autor")] Ksiazka ksiazka)
    {
        if (id != ksiazka.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(ksiazka);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KsiazkaExists(ksiazka.Id))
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
        return View(ksiazka);
    }

    // GET: KSIAZKAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ksiazka = await _context.Ksiazka
            .FirstOrDefaultAsync(m => m.Id == id);
        if (ksiazka == null)
        {
            return NotFound();
        }

        return View(ksiazka);
    }

    // POST: KSIAZKAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var ksiazka = await _context.Ksiazka.FindAsync(id);
        if (ksiazka != null)
        {
            _context.Ksiazka.Remove(ksiazka);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool KsiazkaExists(int? id)
    {
        return _context.Ksiazka.Any(e => e.Id == id);
    }
}
