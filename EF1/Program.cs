using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Emit;

namespace EF1
{

    public class Student
    {
        public int ID { get; set; }
        public string FName { get; set; } = string.Empty;
        public string LName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int Age { get; set; }
        public int Dep_Id { get; set; } 
    }

    public class Instructor
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public decimal Bouns { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Salary { get; set; }

        public string Address { get; set; } = string.Empty;
        public decimal HourRate { get; set; }
        public int Dept_ID { get; set; }
    }

    public class Course
    {
        public int ID { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Top_ID { get; set; }
    }

    public class Department
    {
        public int ID { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public int Ins_ID { get; set; }
        public DateTime HiringDate { get; set; }
    }

    public class Topic
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class Stud_Course
    {
        public int stud_ID { get; set; }
        public int Course_ID { get; set; }
        public int Grade { get; set; }
    }

    public class Course_Inst
    {
        public int inst_ID { get; set; }
        public int Course_ID { get; set; }
        public string? Evaluate { get; set; }
    }


    public class ITIDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Stud_Course> Stud_Courses { get; set; }
        public DbSet<Course_Inst> Course_Insts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.ID);
                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(100);
                entity.Property(c => c.Description)
                      .HasMaxLength(250);
            });
        }
    }



    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new ITIDbContext())
            {
                Console.WriteLine("=== EF Core ITI Project (EF1) ===");


                var student = new Student
                {
                    FName = "Ali",
                    LName = "Hassan",
                    Age = 22,
                    Address = "Cairo",
                    Dep_Id = 1
                };
                db.Students.Add(student);
                db.SaveChanges();
                Console.WriteLine("Student Inserted.");


                var students = db.Students.ToList();
                Console.WriteLine("Students in DB:");
                foreach (var s in students)
                    Console.WriteLine($"{s.ID} - {s.FName} {s.LName}");


                var firstStudent = db.Students.FirstOrDefault();
                if (firstStudent != null)
                {
                    firstStudent.Address = "Alexandria";
                    db.SaveChanges();
                    Console.WriteLine("Student Updated.");
                }


                var delStudent = db.Students.FirstOrDefault();
                if (delStudent != null)
                {
                    db.Students.Remove(delStudent);
                    db.SaveChanges();
                    Console.WriteLine("Student Deleted.");
                }
            }

            Console.WriteLine("=== Done ===");
        }
    }
}