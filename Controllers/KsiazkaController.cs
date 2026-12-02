
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using App.Models;
using App.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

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
        var ksiazki = await _context.Ksiazka
        .Include(k => k.Autor)
        .ToListAsync();
        return View(ksiazki);
    }

    // GET: KSIAZKAS/Details/5
    [Authorize(Roles = "Bibliotekarz,Czytelnik")]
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
        var ksiazki = await _context.Ksiazka
        .Include(k => k.Autor)
        .ToListAsync();
        

        return View(ksiazka);
    }

    // GET: KSIAZKAS/Create
    [Authorize(Roles = "Bibliotekarz")]
    public IActionResult Create()
    {
        ViewData["AutorId"] = new SelectList(_context.Autor, "Id", "Imie");
        return View();
    }

    // POST: KSIAZKAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Create([Bind("Id,Tytul,RokWydania,Gatunek,Jezyk,AutorId,Autor")] Ksiazka ksiazka)
    {
        if (ksiazka.AutorId > 0 && !await _context.Autor.AnyAsync(a => a.Id == ksiazka.AutorId))
        {
            ModelState.AddModelError(nameof(Ksiazka.AutorId), "Wybrany autor nie istnieje.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(ksiazka);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        WyborAutor(ksiazka.AutorId);
        return View(ksiazka);
    }

    // GET: KSIAZKAS/Edit/5
    [Authorize(Roles = "Bibliotekarz")]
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
        var ksiazki = await _context.Ksiazka
        .Include(k => k.Autor)
        .ToListAsync();

        WyborAutor(ksiazka.AutorId);
        

        return View(ksiazka);
    }

    // POST: KSIAZKAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Tytul,RokWydania,Gatunek,Jezyk,AutorId,Autor")] Ksiazka ksiazka)
    {
        if (id != ksiazka.Id)
        {
            return NotFound();
        }
        if (ksiazka.AutorId > 0 && !await _context.Autor.AnyAsync(a => a.Id == ksiazka.AutorId))
        {
            ModelState.AddModelError(nameof(Ksiazka.AutorId), "Wybrany autor nie istnieje.");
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
        WyborAutor(ksiazka.AutorId);
        return View(ksiazka);
    }

    // GET: KSIAZKAS/Delete/5
    [Authorize(Roles = "Bibliotekarz")]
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
    [Authorize(Roles = "Bibliotekarz")]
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

    private void WyborAutor(int? selectedAutorId = null)
    {
        var autorzy = _context.Autor
            .OrderBy(a => a.Nazwisko)
            .ThenBy(a => a.Imie)
            .Select(a => new { a.Id, Nazwa = a.Imie + " " + a.Nazwisko })
            .ToList();

        ViewData["AutorId"] = new SelectList(autorzy, "Id", "Nazwa", selectedAutorId);
    }

    private bool KsiazkaExists(int? id)
    {
        return _context.Ksiazka.Any(e => e.Id == id);
    }
}


