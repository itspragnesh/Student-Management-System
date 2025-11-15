using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;  // For DbContext
using Microsoft.Data.Sqlite;  // SQLite driver

// Student model
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string RollNumber { get; set; } = "";
    public string Course { get; set; } = "";
    public decimal Attendance { get; set; } = 0;
    public List<Marks> MarksList { get; set; } = new();  // For teacher marks
}

// Marks model (for teacher)
public class Marks
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string Subject { get; set; } = "";
    public decimal Value { get; set; } = 0;
    public DateTime ExamDate { get; set; } = DateTime.Now;
}

// DbContext for SQLite
public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Marks> Marks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=StudentDB.db");
}

namespace StudentManagement
{
    class Program
    {
        static AppDbContext db = new();  // DB connection

        static void Main(string[] args)
        {
            db.Database.EnsureCreated();  // Auto-create tables

            Console.WriteLine("=== Student Management System ===");
            Console.WriteLine("1=Add Student | 2=View Students | 3=Update Student | 4=Delete Student");
            Console.WriteLine("5=Add Marks (Teacher) | 6=Generate Report | 7=Exit\n");

            while (true)
            {
                Console.Write("Choose (1-7): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddStudent(); break;
                    case "2": ViewStudents(); break;
                    case "3": UpdateStudent(); break;
                    case "4": DeleteStudent(); break;
                    case "5": AddMarks(); break;
                    case "6": GenerateReport(); break;
                    case "7": return;
                    default: Console.WriteLine("Invalid!"); break;
                }
                Console.WriteLine();
            }
        }

        static void AddStudent()
        {
            Console.Write("Name: "); string name = Console.ReadLine();
            Console.Write("Roll Number: "); string roll = Console.ReadLine();
            if (db.Students.Any(s => s.RollNumber == roll)) { Console.WriteLine("Roll exists!"); return; }
            Console.Write("Course: "); string course = Console.ReadLine();
            Console.Write("Attendance (%): "); decimal att = decimal.Parse(Console.ReadLine() ?? "0");

            db.Students.Add(new Student { Name = name, RollNumber = roll, Course = course, Attendance = att });
            db.SaveChanges();
            Console.WriteLine("Added!");
        }

        static void ViewStudents()
        {
            if (!db.Students.Any()) { Console.WriteLine("No students."); return; }
            foreach (var s in db.Students)
            {
                Console.WriteLine($"{s.Id}. {s.Name} (Roll: {s.RollNumber}, Course: {s.Course}, Att: {s.Attendance}%)");
            }
        }

        static void UpdateStudent()
        {
            Console.Write("Roll Number: "); string roll = Console.ReadLine();
            var student = db.Students.FirstOrDefault(s => s.RollNumber == roll);
            if (student == null) { Console.WriteLine("Not found!"); return; }

            Console.Write("New Name (Enter to skip): "); string? newName = Console.ReadLine(); if (!string.IsNullOrEmpty(newName)) student.Name = newName;
            Console.Write("New Course (Enter to skip): "); string? newCourse = Console.ReadLine(); if (!string.IsNullOrEmpty(newCourse)) student.Course = newCourse;
            Console.Write("New Attendance (Enter to skip): "); string? newAtt = Console.ReadLine(); if (!string.IsNullOrEmpty(newAtt)) student.Attendance = decimal.Parse(newAtt);

            db.SaveChanges();
            Console.WriteLine("Updated!");
        }

        static void DeleteStudent()
        {
            Console.Write("Roll Number: "); string roll = Console.ReadLine();
            var student = db.Students.FirstOrDefault(s => s.RollNumber == roll);
            if (student == null) { Console.WriteLine("Not found!"); return; }

            db.Students.Remove(student);
            db.Marks.RemoveRange(db.Marks.Where(m => m.StudentId == student.Id));  // Delete marks too
            db.SaveChanges();
            Console.WriteLine("Deleted!");
        }

        static void AddMarks()  // Teacher module
        {
            Console.Write("Student Roll Number: "); string roll = Console.ReadLine();
            var student = db.Students.FirstOrDefault(s => s.RollNumber == roll);
            if (student == null) { Console.WriteLine("Student not found!"); return; }

            Console.Write("Subject: "); string subject = Console.ReadLine();
            Console.Write("Marks (0-100): "); decimal marks = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("Exam Date (YYYY-MM-DD): "); DateTime date = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString("yyyy-MM-dd"));

            db.Marks.Add(new Marks { StudentId = student.Id, Subject = subject, Value = marks, ExamDate = date });
            db.SaveChanges();
            Console.WriteLine("Marks added!");
        }

        static void GenerateReport()  // Simple text report
        {
            if (!db.Students.Any()) { Console.WriteLine("No data."); return; }

            Console.WriteLine("=== Report ===");
            foreach (var s in db.Students.Include(st => st.MarksList))
            {
                Console.WriteLine($"\n{s.Name} (Roll: {s.RollNumber})");
                Console.WriteLine($"Course: {s.Course} | Attendance: {s.Attendance}%");
                if (s.MarksList.Any())
                {
                    Console.WriteLine("Marks:");
                    foreach (var m in s.MarksList)
                        Console.WriteLine($"  {m.Subject}: {m.Value} on {m.ExamDate:yyyy-MM-dd}");
                }
                else
                {
                    Console.WriteLine("No marks yet.");
                }
            }
        }
    }
}