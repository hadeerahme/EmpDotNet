using EmployeeSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeSystem.Data
{
    public class MyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=localhost;Database=DbEmployeeSystem;Trusted_Connection=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Departments
            var departments = new List<Department>()
            {
                new Department { DeptId = 1, DeptName = "SD" },
                new Department { DeptId = 2, DeptName = "UI" },
                new Department { DeptId = 3, DeptName = "Mob" },
                new Department { DeptId = 4, DeptName = "Network" },
            };

            // Seed Jobtitles
            var jobTitles = new List<Jobtitle>()
            {
                new Jobtitle { Id = 1, Title = "Software Developer" },
                new Jobtitle { Id = 2, Title = "UI Designer" },
                new Jobtitle { Id = 3, Title = "Mobile Developer" },
                new Jobtitle { Id = 4, Title = "Network Engineer" }
            };

            // Seed Employees (linked with Department + Jobtitle)
            var employees = new List<Employee>()
            {
                new Employee {
                    Id = 1, FullName= "Mohamed Mkram", Email = "M7mdmkrm.0@gmail.com",
                    Phone = "01158906986", HireDate = new DateTime(2004, 12, 3),
                    Salary = 5000.00m, ProfileImagePath="c/Src/img",
                    DepartmentId = 1, JobTitleId = 1
                },
                new Employee {
                    Id = 2, FullName= "Monzer Ali", Email = "MonzerAli@gmail.com",
                    Phone = "01158906986", HireDate = new DateTime(2004, 7, 3),
                    Salary = 7000.00m, ProfileImagePath="c/Src/img",
                    DepartmentId = 2, JobTitleId = 2
                },
                new Employee {
                    Id = 3, FullName= "Youssef Gamal", Email = "YoussefGamal@gmail.com",
                    Phone = "01158906986", HireDate = new DateTime(2004, 8, 3),
                    Salary = 6200.00m, ProfileImagePath="c/Src/img",
                    DepartmentId = 3, JobTitleId = 3
                },
                new Employee {
                    Id = 4, FullName= "Mariam Ahmed", Email = "MariamAhmed@gmail.com",
                    Phone = "01158906986", HireDate = new DateTime(2004, 9, 3),
                    Salary = 4500.00m, ProfileImagePath="c/Src/img",
                    DepartmentId = 1, JobTitleId = 4
                },
                new Employee {
                    Id = 5, FullName= "Khaled Nour", Email = "KhaledNour@gmail.com",
                    Phone = "01158906986", HireDate = new DateTime(2004, 5, 3),
                    Salary = 9500.00m, ProfileImagePath="c/Src/img",
                    DepartmentId = 2, JobTitleId = 1
                }
            };

            
            modelBuilder.Entity<Department>().HasData(departments);
            modelBuilder.Entity<Jobtitle>().HasData(jobTitles);
            modelBuilder.Entity<Employee>().HasData(employees);

            base.OnModelCreating(modelBuilder);
        }

        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Jobtitle> Jobtitles { get; set; }
    }


}
