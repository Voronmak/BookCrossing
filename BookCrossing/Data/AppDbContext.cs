using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookCrossing.Models;
using Microsoft.EntityFrameworkCore;

namespace BookCrossing.Data
{
    /// <summary>
    /// Контекст Entity Framework Core, 
    /// предоставляющий доступ к сущностям базы данных
    /// </summary>
    internal class AppDbContext : DbContext
    {
        private static AppDbContext _instance;
        public static AppDbContext Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new AppDbContext();
                return _instance;
            }
        }
        public DbSet<Book> Books { get; set; }

        public DbSet<Exchange_Request> Exchange_Requests { get; set; }

        public DbSet<HistoryRecord> HistoryRecords { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<Review> Reviews { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<User> Users { get; set; }

        ///<summary>
        /// Выполняет операцию AppDbContext в рамках соответствующего компонента приложения
        ///</summary>
        private AppDbContext() { }

        ///<summary>
        /// Настраивает подключение Entity Framework Core к базе данных
        ///</summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-5OBV7BT\SQLEXPRESS;Database=V17;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        ///<summary>
        /// Настраивает связи и ограничения сущностей модели данных
        ///</summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var foreignKeys = modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys())
                .ToList();

            foreach (var fk in foreignKeys)
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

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

            modelBuilder.Entity<Review>()
                .HasOne(r => r.HistoryRecord)
                .WithMany()
                .HasForeignKey(r => r.IdHistoryRecord)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasIndex(r => new { r.IdHistoryRecord, r.IdAuthor })
                .IsUnique()
                .HasFilter("[IdHistoryRecord] IS NOT NULL");


            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.IdUser)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Request)
                .WithMany(e => e.Notifications)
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
                .HasOne(e => e.Book)
                .WithMany()
                .HasForeignKey(e => e.IdBook)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Exchange_Request>()
                .HasOne(e => e.Exchange_History)
                .WithMany()
                .HasForeignKey(e => e.IdExchangeHistory)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.IdUser)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
