using System.Diagnostics;
using EmployeeSystem.Data;
using EmployeeSystem.Models;
using EmployeeSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyContext db = new MyContext();

        public IActionResult Index()
        {
            // أول 4 عناصر للعرض في الجداول
            var employees = db.Employees
                .Include(e => e.Department)
                .Include(e => e.Title)
                .Take(4)
                .ToList();

            var departments = db.Departments.Take(4).ToList();
            var jobTitles = db.Jobtitles.Take(4).ToList();

            // نجمع البيانات والـ count الكلي في ViewModel
            var viewModel = new DashboardViewModel
            {
                Employees = employees,
                Departments = departments,
                JobTitles = jobTitles,

                EmployeesCount = db.Employees.Count(),
                DepartmentsCount = db.Departments.Count(),
                JobTitlesCount = db.Jobtitles.Count()
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
