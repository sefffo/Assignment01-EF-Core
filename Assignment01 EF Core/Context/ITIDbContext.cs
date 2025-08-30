using Assignment01_EF_Core.Classes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01_EF_Core.Context
{
    public class ITIDbContext:DbContext
    {
       
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=ITI;Trusted_Connection=True;TrustServerCertificate=True;");
        }


        //3hsan y7dd lw 3ndk gadwal fe composite key
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Course_Inst>()
        //        .HasKey(ci => new { ci.CourseId, ci.InstructorId });

        //    modelBuilder.Entity<Stud_Course>()
        //        .HasKey(sc => new { sc.Course_ID, sc.Stud_ID });
        //}

        //DbSet for each class
        public DbSet<Classes.Student> Students { get; set; } //convert to table in data base 
        public DbSet<Classes.Instructor> Instructors { get; set; }
        public DbSet<Classes.Course> Courses { get; set; }
        public DbSet<Classes.Department> Departments { get; set; }
        public DbSet<Classes.Stud_Course> Stud_Courses { get; set; }
        public DbSet<Classes.Course_Inst> Course_Insts { get; set; }
        public DbSet<Classes.Topic> Topics { get; set; }




    }
}
