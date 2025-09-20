using KitapOzetiOnline.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KitapOzetiOnline.Data
{
    // Projende farklı bir Identity kalıbı kullanıyorsan (ör. TKey string), onu koruyabilirsin.
    // Aşağıdaki varsayılan çoğu kurulumda çalışır.
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<Favorite> Favorites => Set<Favorite>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // Book
            b.Entity<Book>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Title).IsRequired().HasMaxLength(200);
                e.Property(x => x.Author).IsRequired().HasMaxLength(150);
                e.Property(x => x.Summary).HasColumnType("TEXT"); // SQLite için uzun metin
            });

            // Favorite
            b.Entity<Favorite>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.UserId).IsRequired();

                e.HasOne(x => x.Book)
                 .WithMany(bk => bk.Favorites)
                 .HasForeignKey(x => x.BookId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // Review
            b.Entity<Review>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.AuthorName).HasMaxLength(120);
                e.Property(x => x.Text).HasColumnType("TEXT");

                e.HasOne(x => x.Book)
                 .WithMany(bk => bk.Reviews)
                 .HasForeignKey(x => x.BookId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
