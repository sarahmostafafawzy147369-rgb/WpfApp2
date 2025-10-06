using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WpfApp2.Models;

namespace WpfApp2.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=StudentDB;User Id=sa;Password=1234;TrustServerCertificate=True;");

        }
    }
}
