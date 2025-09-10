using EmployeeSystem.Data;
using EmployeeSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeSystem.Controllers
{
    public class EmployeeController : Controller
    {
        MyContext db = new MyContext();

        [HttpGet]
        public IActionResult Index(string searchString, int? departmentId, int? jobTitleId, int? pageNumber)
        {
            int pageSize = 10;
            var employees = db.Employees
                .Include(e => e.Department)
                .Include(e => e.Title)
                .OrderBy(e => e.Id)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                employees = employees.Where(e => e.FullName.Contains(searchString) || e.Email.Contains(searchString));
            }

            if (departmentId.HasValue)
            {
                employees = employees.Where(e => e.DepartmentId == departmentId.Value);
            }

            if (jobTitleId.HasValue)
            {
                employees = employees.Where(e => e.JobTitleId == jobTitleId.Value);
            }

            ViewBag.Departments = db.Departments.ToList();
            ViewBag.JobTitles = db.Jobtitles.ToList();

            var totalEmployees = employees.Count();
            var employeesList = employees
                .Skip(((pageNumber ?? 1) - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.PageNumber = pageNumber ?? 1;
            ViewBag.TotalPages = (int)Math.Ceiling(totalEmployees / (double)pageSize);

            return View(employeesList);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var employee = db.Employees.Include(e => e.Department).Include(j => j.Title).FirstOrDefault(e => e.Id == id);
            if (employee == null) return RedirectToAction("Index");
            return View(employee);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag._Departments = new SelectList(db.Departments, "DeptId", "DeptName");
            ViewBag._JobTitles = new SelectList(db.Jobtitles, "Id", "Title");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            var existEmail = db.Employees.FirstOrDefault(e => e.Email == employee.Email);
            if (existEmail != null)
            {
                ModelState.AddModelError("", "Email Already Exist");
                ViewBag._Departments = new SelectList(db.Departments, "DeptId", "DeptName");
                ViewBag._JobTitles = new SelectList(db.Jobtitles, "Id", "Title");
                return View(employee);
            }

            ModelState.Remove("Department");
            ModelState.Remove("Title");

            if (employee != null)
            {
                // ✅ رفع الصورة وتخزين المسار
                if (employee.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(employee.ImageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        employee.ImageFile.CopyTo(stream);
                    }

                    employee.ProfileImagePath = "/images/" + uniqueFileName;
                }

                db.Employees.Add(employee);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag._Departments = new SelectList(db.Departments, "DeptId", "DeptName");
            ViewBag._JobTitles = new SelectList(db.Jobtitles, "Id", "Title");
            return View(employee);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = db.Employees.Include(e => e.Department).Include(j => j.Title).FirstOrDefault(e => e.Id == id);
            if (employee == null) return RedirectToAction("Index");

            ViewBag._Departments = new SelectList(db.Departments, "DeptId", "DeptName");
            ViewBag._JobTitles = new SelectList(db.Jobtitles, "Id", "Title");

            return View(employee);
        }

        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            ModelState.Remove("Department");
            ModelState.Remove("Title");

            if (employee != null)
            {
                // ✅ تعديل الصورة لو المستخدم رفع واحدة جديدة
                if (employee.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(employee.ImageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        employee.ImageFile.CopyTo(stream);
                    }

                    employee.ProfileImagePath = "/images/" + uniqueFileName;
                }

                db.Employees.Update(employee);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag._Departments = new SelectList(db.Departments, "DeptId", "DeptName");
            ViewBag._JobTitles = new SelectList(db.Jobtitles, "Id", "Title");

            return View(employee);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var employee = db.Employees.Find(id);
            if (employee != null)
            {
                db.Employees.Remove(employee);
                db.SaveChanges();
                var lastId = db.Employees.Any() ? db.Employees.Max(e => e.Id) : 0;
                db.Database.ExecuteSqlRaw($"DBCC CHECKIDENT ('Employees', RESEED, {lastId})");

            }
            return RedirectToAction("Index");
        }
    }
}
