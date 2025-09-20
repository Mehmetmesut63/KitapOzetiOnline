using System.Diagnostics;
using System.Net;                 // WebUtility
using System.Text;               // StringBuilder
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KitapOzetiOnline.Data;
using KitapOzetiOnline.Models;
// IEmailSender SmtpEmailSender/EmailOptions'ý kök namespace'te oluþturduysanýz bu using þart:
using KitapOzetiOnline;

namespace KitapOzetiOnline.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IEmailSender _email;

        public HomeController(AppDbContext db, IEmailSender email)
        {
            _db = db;
            _email = email;
        }

        // Ana sayfa: arama + kategori + sayfalama
        public async Task<IActionResult> Index(string? q, string? category, int page = 1)
        {
            const int pageSize = 8;

            var query = _db.Books.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(b =>
                    (b.Title ?? "").Contains(q) ||
                    (b.Author ?? "").Contains(q) ||
                    (b.Summary ?? "").Contains(q));
            }

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(b => b.Category == category);

            var total = await query.CountAsync();
            var items = await query
                .OrderBy(b => b.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ViewBag'ler
            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Query = q;
            ViewBag.Category = category;
            ViewBag.Categories = await _db.Books
                .AsNoTracking()
                .Where(b => b.Category != null && b.Category != "")
                .Select(b => b.Category!)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            return View(items);
        }

        // Hakkýmýzda / Gizlilik
        public IActionResult About() => View();
        public IActionResult Privacy() => View();

        // Ýletiþim (GET)
        [HttpGet]
        public IActionResult Contact() => View(new ContactViewModel());

        // Ýletiþim (POST) — e-posta gönderir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactViewModel m)
        {
            if (!ModelState.IsValid)
                return View(m);

            // Basit HTML gövde
            var sb = new StringBuilder();
            sb.AppendLine($"<b>Ad:</b> {WebUtility.HtmlEncode(m.Name)}<br/>");
            sb.AppendLine($"<b>E-posta:</b> {WebUtility.HtmlEncode(m.Email)}<br/>");
            sb.AppendLine("<hr/>");
            sb.AppendLine($"<pre style='white-space:pre-wrap'>{WebUtility.HtmlEncode(m.Message)}</pre>");

            // to: "" -> appsettings.json:Email:To'ya gider
            await _email.SendAsync(
                to: "",
                subject: $"Ýletiþim: {m.Name}",
                htmlBody: sb.ToString()
            );

            TempData["ok"] = "Mesajýn baþarýyla gönderildi. Teþekkürler!";
            return RedirectToAction(nameof(Contact));
        }

        // Hata sayfasý
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
            => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
