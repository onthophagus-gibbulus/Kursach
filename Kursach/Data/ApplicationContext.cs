using System;
using System.Collections.Generic;
using System.Text;
using Kursach.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursach.Data
{
    public class ApplicationContext : DbContext
    {
        public static ApplicationContext db { get; } = new ApplicationContext();
        public DbSet<Person> People { get; set; } = null!;
        public DbSet<Present> Presents { get; set; } = null!;
        public DbSet<HolidayCategory> Categories { get; set; } = null!;
        public DbSet<Holiday> Holidays { get; set; } = null!;
        public DbSet<HolidayPresent> HolidayPresents { get; set; } = null!;
        public ApplicationContext()
        {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Kursach.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<HolidayPresent>().HasOne(hp => hp.Present).WithMany(p => p.HolidayPresents).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
