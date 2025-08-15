using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Emit;

namespace EFcore01
{

    public class ITIDbContext : DbContext
    {
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Topic> Topics { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Instructor> Instructors { get; set; } = null!;
        public DbSet<StudCourse> StudCourses { get; set; } = null!;
        public DbSet<CourseInst> CourseInsts { get; set; } = null!;
    }

    public class Program
    {
        public static void Main()
        {
            using var db = new ITIDbContext();
            db.Database.EnsureCreated();

            // ---------- 1) Department (Fluent) ----------
            var dep = new Department { Name = "SD", Ins_ID = 1, HiringDate = DateTime.Today };
            db.Departments.Add(dep);
            db.SaveChanges();

            foreach (var d in db.Departments) Console.WriteLine($"Dept: {d.ID} - {d.Name}");
            dep.Name = "Software Dev";
            db.SaveChanges();
            db.Departments.Remove(dep);
            db.SaveChanges();

            // ---------- 2) Course (Fluent) ----------
            var c = new Course { Name = "C# EF Core", Duration = 30, Description = "Intro to EF", Top_ID = 1 };
            db.Courses.Add(c);
            db.SaveChanges();

            foreach (var x in db.Courses) Console.WriteLine($"Course: {x.ID} - {x.Name}");
            c.Description = "EF Core Basics";
            db.SaveChanges();
            db.Courses.Remove(c);
            db.SaveChanges();

            // ---------- 3) Topic (Convention) ----------
            var t = new Topic { Name = "OOP" };
            db.Topics.Add(t);
            db.SaveChanges();

            foreach (var x in db.Topics) Console.WriteLine($"Topic: {x.ID} - {x.Name}");
            t.Name = "SOLID";
            db.SaveChanges();
            db.Topics.Remove(t);
            db.SaveChanges();

            // ---------- 4) Student (Data Annotations) ----------
            var st = new Student { FName = "Ali", LName = "Hassan", Address = "Cairo", Age = 22, Dep_Id = 1 };
            db.Students.Add(st);
            db.SaveChanges();

            foreach (var s in db.Students) Console.WriteLine($"Student: {s.ID} - {s.FName} {s.LName}");
            st.Address = "Alex";
            db.SaveChanges();
            db.Students.Remove(st);
            db.SaveChanges();

            // ---------- 5) Instructor (Data Annotations) ----------
            var ins = new Instructor { Name = "Mona Adel", Salary = 15000, Adress = "Nasr City", HourRateBouns = 120, Dept_ID = 1 };
            db.Instructors.Add(ins);
            db.SaveChanges();

            foreach (var i in db.Instructors) Console.WriteLine($"Instructor: {i.ID} - {i.Name}");
            ins.HourRateBouns = 150;
            db.SaveChanges();
            db.Instructors.Remove(ins);
            db.SaveChanges();

            // ---------- 6) Stud_Course (Fluent + Composite Key) ----------
            var sc = new StudCourse { Stud_ID = 10, Course_ID = 20, Grade = 95 };
            db.StudCourses.Add(sc);
            db.SaveChanges();

            foreach (var x in db.StudCourses) Console.WriteLine($"StudCourse: (Stud:{x.Stud_ID}, Course:{x.Course_ID}) -> {x.Grade}");
            sc.Grade = 97;
            db.SaveChanges();
            db.StudCourses.Remove(sc);
            db.SaveChanges();

            // ---------- 7) Course_Inst (Fluent + Composite Key) ----------
            var ci = new CourseInst { Inst_ID = 5, Course_ID = 20, Evaluate = 4 };
            db.CourseInsts.Add(ci);
            db.SaveChanges();

            foreach (var x in db.CourseInsts) Console.WriteLine($"CourseInst: (Inst:{x.Inst_ID}, Course:{x.Course_ID}) -> Eval:{x.Evaluate}");
            ci.Evaluate = 5;
            db.SaveChanges();
            db.CourseInsts.Remove(ci);
            db.SaveChanges();

            Console.WriteLine("\nDone.");
        }
    }

}
