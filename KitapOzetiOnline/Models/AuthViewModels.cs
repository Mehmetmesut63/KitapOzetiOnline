using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KitapOzetiOnline.Models
{
    // Profilde küçük kapak kartları için
    public class BookMiniVm
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Category { get; set; } = "";
        public string? CoverUrl { get; set; }
    }

    // Profil sayfası
    public class ProfileVm
    {
        public string DisplayName { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime Joined { get; set; }

        public int FavoriteCount { get; set; }
        public int ReviewCount { get; set; }

        public List<BookMiniVm> RecentFavorites { get; set; } = new();
    }

    // Profil formu
    public class ProfileUpdateVm
    {
        public string DisplayName { get; set; } = "";
    }

    // *** Görünümlerin beklediği isimlerle ***
    public class RegisterVM
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [DataType(DataType.Password), Compare(nameof(Password))]
        public string? ConfirmPassword { get; set; }
    }

    public class LoginVM
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = "";

        public bool RememberMe { get; set; }
        public string? ReturnUrl { get; set; }
    }
}
