using KitapOzetiOnline.Models;
using Microsoft.EntityFrameworkCore;

namespace KitapOzetiOnline.Data.Seed
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext db, IWebHostEnvironment env)
        {
            await db.Database.MigrateAsync();

            if (await db.Books.AnyAsync()) return; // zaten var

            // Burada örnek birkaç kayıt ekliyorum. İstersen kendi json'ından da besleyebilirsin.
            var demo = new[]
            {
                new Book
                {
                    Title = "1984",
                    Author = "George Orwell",
                    Category = "Distopya",
                    PublishedYear = 1949,
                    Summary = MakeShortSummary("1984","George Orwell"),
                    CoverUrl = "/covers/placeholder.png"
                },
                new Book
                {
                    Title = "Anna Karenina",
                    Author = "Lev Tolstoy",
                    Category = "Klasik",
                    PublishedYear = 1877,
                    Summary = MakeShortSummary("Anna Karenina","Lev Tolstoy"),
                    CoverUrl = "/covers/placeholder.png"
                }
            };

            db.Books.AddRange(demo);
            await db.SaveChangesAsync();
        }

        private static string MakeShortSummary(string title, string author)
        {
            return $"{author}’ın “{title}” eseri; temalarını yalın bir dille işler. " +
                   "Karakterlerin iç dünyası ve toplumsal arka plan dengeli ilerler; " +
                   "metin okurda kalıcı bir iz bırakır.";
        }
    }
}
