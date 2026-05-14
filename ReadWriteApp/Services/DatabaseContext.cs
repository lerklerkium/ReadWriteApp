using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Models;
using ReadWriteApp.DTOs;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Services
{
    public class ReadWriteDbContext : DbContext
    {
        public ReadWriteDbContext()
        {
        }

        public ReadWriteDbContext(DbContextOptions<ReadWriteDbContext> options) : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<BookGenre> BookGenres { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ReadingListStatus> ReadingListStatuses { get; set; }
        public DbSet<ReadingList> ReadingLists { get; set; }
        public DbSet<ComplaintType> ComplaintTypes { get; set; }
        public DbSet<BookComplaint> BookComplaints { get; set; }
        public DbSet<ReviewComplaint> ReviewComplaints { get; set; }
        public DbSet<AuthorRoleRequest> AuthorRoleRequests { get; set; }
        public DbSet<UnfreezeRequest> UnfreezeRequests { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=localhost\\MSSQLSERVER02;Database=ReadWriteApp;Integrated Security=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany()
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany()
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BookGenre>()
            .HasOne(bg => bg.Book)
            .WithMany()
            .HasForeignKey(bg => bg.BookId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookGenre>()
            .HasOne(bg => bg.Genre)
            .WithMany()
            .HasForeignKey(bg => bg.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
            .HasOne(r => r.Book)
            .WithMany()
            .HasForeignKey(r => r.BookId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReadingList>()
            .HasOne(rl => rl.User)
            .WithMany()
            .HasForeignKey(rl => rl.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReadingList>()
            .HasOne(rl => rl.Book)
            .WithMany()
            .HasForeignKey(rl => rl.BookId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
            .HasIndex(u => u.Login)
            .IsUnique();

            modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

            modelBuilder.Entity<ReadingList>()
            .HasIndex(rl => new { rl.UserId, rl.BookId })
            .IsUnique();

            modelBuilder.Entity<BookGenre>()
            .HasIndex(bg => new { bg.BookId, bg.GenreId })
            .IsUnique();
        }
    }
}
