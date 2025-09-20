using System.Collections.Generic;

namespace KitapOzetiOnline.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";
        public string Author { get; set; } = "";

        public string? Category { get; set; }
        public int? PublishedYear { get; set; }

        // Tek özet alanı (kısa özet)
        public string? Summary { get; set; }

        public string? CoverUrl { get; set; }

        // Navigations
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        // Görünümlerde kullandığın kısa özet helper'ı
        public string SummaryShort => Summary ?? "";
    }
}
