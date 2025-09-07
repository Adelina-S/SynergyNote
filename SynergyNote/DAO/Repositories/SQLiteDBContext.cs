using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SynergyNote.Models;

namespace SynergyNote.DAO.Repositories
{
    public class SQLiteDBContext : DbContext
    {
        public DbSet<Note> Notes { get; set; }
        public SQLiteDBContext(DbContextOptions<SQLiteDBContext> options) : base(options)
        {
            //Database.EnsureDeleted();
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конфигурация Note
            modelBuilder.Entity<Note>(entity =>
            {
                entity.HasKey(n => n.Id);
                entity.Property(n => n.Title).IsRequired();
                entity.Property(n=>n.EventType).IsRequired();
                entity.Property(n => n.Content);
                entity.Property(n => n.EventTime).IsRequired();
                entity.Property(n => n.CreatedAt).IsRequired();
                entity.Property(n => n.UpdatedAt).IsRequired();

            });
        }
    }
}
