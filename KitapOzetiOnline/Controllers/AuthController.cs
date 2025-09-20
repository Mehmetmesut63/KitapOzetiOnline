using System;
using System.Linq;
using System.Threading.Tasks;
using KitapOzetiOnline.Data;
using KitapOzetiOnline.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KitapOzetiOnline.Controllers
{
    public class AuthController : Controller
    {
        private readonly SignInManager<IdentityUser> _signIn;
        private readonly UserManager<IdentityUser> _users;
        private readonly AppDbContext _db;

        public AuthController(SignInManager<IdentityUser> signIn,
                              UserManager<IdentityUser> users,
                              AppDbContext db)
        {
            _signIn = signIn;
            _users = users;
            _db = db;
        }

        // ---------- REGISTER ----------
        [HttpGet, AllowAnonymous]
        public IActionResult Register() => View();

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = new IdentityUser { UserName = vm.Email, Email = vm.Email, EmailConfirmed = true };
            var res = await _users.CreateAsync(user, vm.Password);
            if (res.Succeeded)
            {
                await _signIn.SignInAsync(user, isPersistent: true);
                return RedirectToAction("Index", "Books");
            }
            foreach (var e in res.Errors) ModelState.AddModelError(string.Empty, e.Description);
            return View(vm);
        }

        // ---------- LOGIN ----------
        [HttpGet, AllowAnonymous]
        public IActionResult Login(string? returnUrl = null) =>
            View(new LoginVM { ReturnUrl = returnUrl });

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var res = await _signIn.PasswordSignInAsync(vm.Email, vm.Password, vm.RememberMe, lockoutOnFailure: false);
            if (res.Succeeded)
            {
                if (!string.IsNullOrWhiteSpace(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                    return LocalRedirect(vm.ReturnUrl);
                return RedirectToAction("Index", "Books");
            }

            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(vm);
        }

        // ---------- LOGOUT ----------
        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signIn.SignOutAsync();
            return RedirectToAction("Index", "Books");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied() => View();

        // ---------- PROFILE ----------
        [Authorize, HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _users.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            var favs = await _db.Favorites
                .AsNoTracking()
                .Include(f => f.Book)
                .Where(f => f.UserId == user.Id)
                .OrderByDescending(f => f.BookId)
                .ToListAsync();

            var favoriteBookIds = favs.Select(f => f.BookId).Distinct().ToList();
            var reviewsCount = favoriteBookIds.Count == 0
                ? 0
                : await _db.Reviews.AsNoTracking().CountAsync(r => favoriteBookIds.Contains(r.BookId));

            var vm = new ProfileVm
            {
                DisplayName = user.UserName ?? "Kullanıcı",
                Email = user.Email ?? "",
                Joined = DateTime.UtcNow,
                FavoriteCount = favs.Count,
                ReviewCount = reviewsCount,
                RecentFavorites = favs.Take(8).Select(f => new BookMiniVm
                {
                    Id = f.BookId,
                    Title = f.Book?.Title ?? "",
                    Author = f.Book?.Author ?? "",
                    Category = f.Book?.Category ?? "",
                    CoverUrl = string.IsNullOrWhiteSpace(f.Book?.CoverUrl)
                                ? "/covers/placeholder.png"
                                : f.Book!.CoverUrl
                }).ToList()
            };

            ViewBag.Update = new ProfileUpdateVm { DisplayName = vm.DisplayName };
            return View(vm);
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileUpdateVm update)
        {
            var user = await _users.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            if (!string.IsNullOrWhiteSpace(update.DisplayName))
            {
                var newName = update.DisplayName.Trim();
                if (!string.Equals(newName, user.UserName, StringComparison.Ordinal))
                {
                    user.UserName = newName;
                    var res = await _users.UpdateAsync(user);
                    if (!res.Succeeded)
                        foreach (var e in res.Errors) ModelState.AddModelError(string.Empty, e.Description);
                    else
                        TempData["Ok"] = "Profil güncellendi.";
                }
            }
            return RedirectToAction(nameof(Profile));
        }
    }
}
