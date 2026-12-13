using Microsoft.EntityFrameworkCore;
using yala.core.Models;

namespace yala.core.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Genre> Genres => Set<Genre>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasMany(a => a.Books)
                      .WithOne(b => b.Author)
                      .HasForeignKey(b => b.AuthorId);
            });

            modelBuilder.Entity<Book>(entity =>
            {
                entity.Property(b => b.Title).IsRequired().HasMaxLength(500);
                entity.Property(b => b.Isbn).HasMaxLength(13);
                entity.Property(b => b.CoverUrl).HasMaxLength(2000);
                entity.Property(b => b.Price).HasPrecision(18, 2);
                entity.HasOne(b => b.Genre);
            });

            modelBuilder.Entity<Genre>(entity =>
            {
                entity.Property(g => g.Name).IsRequired().HasMaxLength(100);
            });
        }
    }
}
