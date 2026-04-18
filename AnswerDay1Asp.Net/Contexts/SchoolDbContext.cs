using AnswerDay1Asp.Net.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace AnswerDay1Asp.Net.Contexts
{
    public class SchoolDbContext :DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=School;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchoolDbContext).Assembly);
        }




        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<StuCrsRes> StuCrsRes { get; set; }
        public  DbSet<Student> students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }


    }
}
