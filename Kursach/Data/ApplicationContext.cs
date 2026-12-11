using System;
using System.Collections.Generic;
using System.Text;
using Kursach.Models;
using Microsoft.EntityFrameworkCore;

namespace Kursach.Data
{
    public class ApplicationContext : DbContext
    {
        //public DbSet<Person> People { get; set; } = null!;
        public DbSet<Present> Presents { get; set; } = null!;
        public ApplicationContext()
        {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Kursach.db");
        }
    }
}
