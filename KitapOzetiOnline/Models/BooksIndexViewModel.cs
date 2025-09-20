using System.Collections.Generic;

namespace KitapOzetiOnline.Models
{
    public class BooksIndexViewModel
    {
        // Liste ve kategori sayımları
        public List<Book> Books { get; set; } = new();
        public List<CategoryCount> Categories { get; set; } = new();

        // Filtreler
        public string? SelectedCategory { get; set; }
        public string? Query { get; set; }

        // Sayfalama
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int Total { get; set; }
    }
}
