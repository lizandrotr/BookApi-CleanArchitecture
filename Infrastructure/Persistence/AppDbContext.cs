using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(new User
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Username = "admin",
                PasswordHash = "$2a$11$TVpMkvlPuAk2lsP4y8xrk.BfnpFgXYWwA0xZNZLM/16X6S7W4wd7." // 123456
            });

            // Relationship: Author 1 - N Books (Cascade delete)
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            // ISBN index
            modelBuilder.Entity<Book>()
                .HasIndex(b => b.Isbn)
                .IsUnique(false);

            modelBuilder.Entity<Author>()
            .Property(a => a.Id)
            .ValueGeneratedNever();

            modelBuilder.Entity<Book>()
                .Property(b => b.Id)
                .ValueGeneratedNever();

            modelBuilder.Entity<User>()
                .Property(u => u.Id)
                .ValueGeneratedNever();
        }
    }
}
