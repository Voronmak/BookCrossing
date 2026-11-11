using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookCrossing.Models;
using Microsoft.EntityFrameworkCore;

namespace BookCrossing.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }

        public DbSet<Exchange_Request> Exchange_Requests { get; set; }

        public DbSet<HistoryRecord> HistoryRecords { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<Review> Reviews { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-5OBV7BT\SQLEXPRESS;Database=V2;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var foreignKeys = modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys())
                .ToList();

            foreach (var fk in foreignKeys)
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Entity<User>() 
                .HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.IdRole)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Book)
                .WithMany()
                .HasForeignKey(u => u.IdBook)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Receiver)
                .WithMany()
                .HasForeignKey(u => u.IdReceiver)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Sender)
                .WithMany()
                .HasForeignKey(u => u.IdSender)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.ExchangeHistory)
                .WithMany()
                .HasForeignKey(u => u.IdExchangeHistory)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Role>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.IdUser)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Author)
                .WithMany()
                .HasForeignKey(r => r.IdAuthor)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Recepient)
                .WithMany()
                .HasForeignKey(r => r.IdRecipient)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.IdUser)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Request)
                .WithMany()
                .HasForeignKey(n => n.IdRequest)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HistoryRecord>()
                .HasOne(h => h.Request)
                .WithMany()
                .HasForeignKey(h => h.IdRequest)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HistoryRecord>()
                .HasOne(h => h.Book)
                .WithMany()
                .HasForeignKey(h => h.IdBook)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HistoryRecord>()
                .HasOne(h => h.Sender)
                .WithMany()
                .HasForeignKey(h => h.IdSender)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HistoryRecord>()
                .HasOne(h => h.Receiver)
                .WithMany()
                .HasForeignKey(h => h.IdReceiver)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Exchange_Request>()
                .HasOne(e => e.Book)
                .WithMany()
                .HasForeignKey(e => e.IdBook)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Exchange_Request>()
                .HasOne(e => e.Initiator)
                .WithMany()
                .HasForeignKey(e => e.IdInitiator)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Exchange_Request>()
                .HasOne(e => e.Recipient)
                .WithMany()
                .HasForeignKey(e => e.IdRecipient)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Exchange_Request>()
                .HasOne(e => e.Notification)
                .WithMany()
                .HasForeignKey(e => e.IdNotification)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Exchange_Request>()
                .HasOne(e => e.Exchange_History)
                .WithMany()
                .HasForeignKey(e => e.IdExchangeHistory)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.IdUser)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
