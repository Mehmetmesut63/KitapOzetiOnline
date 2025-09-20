using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KitapOzetiOnline.Data;
using KitapOzetiOnline.Models;

namespace KitapOzetiOnline.Controllers
{
    public class BooksController : Controller
    {
        private readonly AppDbContext _db;

        public BooksController(AppDbContext db)
        {
            _db = db;
        }

        // LISTE (arama + kategori + sayfalama)
        // /Books?cat=Klasik&q=tolstoy&page=1
        public async Task<IActionResult> Index(string? cat = null, string? q = null, int page = 1, int pageSize = 12)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 12;

            var query = _db.Books.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(cat))
                query = query.Where(b => b.Category == cat);

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(b =>
                    b.Title.Contains(q) ||
                    b.Author.Contains(q) ||
                    (b.Summary ?? "").Contains(q));
            }

            var total = await query.CountAsync();

            var books = await query
                .OrderBy(b => b.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Kategori sayıları (chip'ler için)
            var cats = await _db.Books.AsNoTracking()
                .GroupBy(b => b.Category)
                .Select(g => new CategoryCount { Category = g.Key ?? "", Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToListAsync();

            var vm = new BooksIndexViewModel
            {
                Books = books,
                Categories = cats,
                SelectedCategory = cat,
                Query = q,
                Page = page,
                PageSize = pageSize,
                Total = total
            };

            return View(vm);
        }

        // DETAY
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var book = await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id.Value);
            if (book == null) return NotFound();

            return View(book); // Views/Books/Details.cshtml => @model Book
        }

        // CREATE (GET)
        public IActionResult Create() => View();

        // CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Author,Category,PublishedYear,Summary,CoverUrl")] Book book)
        {
            if (!ModelState.IsValid)
                return View(book);

            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // EDIT (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = await _db.Books.FindAsync(id.Value);
            if (book == null) return NotFound();

            return View(book);
        }

        // EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,Category,PublishedYear,Summary,CoverUrl")] Book book)
        {
            if (id != book.Id) return NotFound();
            if (!ModelState.IsValid) return View(book);

            _db.Update(book);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DELETE (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var book = await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id.Value);
            if (book == null) return NotFound();

            return View(book);
        }

        // DELETE (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book != null)
            {
                _db.Books.Remove(book);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
