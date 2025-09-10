using EmployeeSystem.Data;
using EmployeeSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeSystem.Controllers
{
    public class DepartmentController : Controller
    {
        /*------------------------------------------------------------------*/
        MyContext db = new MyContext();
        /*------------------------------------------------------------------*/
        // Index => List All Departments
        [HttpGet]
        public IActionResult Index()
        {
            var departments = db.Departments;
            return View(departments);
        }
        /*------------------------------------------------------------------*/
        // View Details => View Details Of a Specific Department
        [HttpGet]
        public IActionResult Details(int id)
        {
            var department = db.Departments.Find(id);
            if (department == null)
            {
                return RedirectToAction("Index");
            }
            return View(department);
        }
        /*------------------------------------------------------------------*/
        // Create - Get Method To Show The View That Contain Form 
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        /*------------------------------------------------------------------*/
        // Create - Post Method To Send Data To Server
        [HttpPost]
        public IActionResult Create(Department department)
        {
            db.Departments.Add(department);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        /*------------------------------------------------------------------*/
        // Edit - Get Method To Show The View That Contain Form 
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var dept = db.Departments.Find(id);
            if (dept == null)
            {
                return RedirectToAction("Index");
            }
            return View(dept);
        }
        /*------------------------------------------------------------------*/
        // Edit - Post Method To Send Data To Server
        [HttpPost]
        public IActionResult Edit(Department department)
        {
            db.Departments.Update(department);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        /*------------------------------------------------------------------*/
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var dept = db.Departments.Find(id);
            if (dept == null)
            {
                return RedirectToAction("Index");
            }
            db.Departments.Remove(dept);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
