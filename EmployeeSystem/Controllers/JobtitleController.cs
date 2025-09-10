using EmployeeSystem.Data;
using EmployeeSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeSystem.Controllers
{
    public class JobtitleController : Controller
    {
        /*------------------------------------------------------------------*/
        MyContext db = new MyContext();
        /*------------------------------------------------------------------*/
        // Index => List All Departments
        [HttpGet]
        public IActionResult Index()
        {
            var jt = db.Jobtitles;
            return View(jt);
        }
        /*------------------------------------------------------------------*/
        // View Details => View Details Of a Specific Department
        [HttpGet]
        public IActionResult Details(int id)
        {
            var jt = db.Jobtitles.Find(id);
            if (jt == null)
            {
                return RedirectToAction("Index");
            }
            return View(jt);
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
        public IActionResult Create(Jobtitle jobtitle)
        {
            db.Jobtitles.Add(jobtitle);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        /*------------------------------------------------------------------*/
        // Edit - Get Method To Show The View That Contain Form 
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var dept = db.Jobtitles.Find(id);
            if (dept == null)
            {
                return RedirectToAction("Index");
            }
            return View(dept);
        }
        /*------------------------------------------------------------------*/
        // Edit - Post Method To Send Data To Server
        [HttpPost]
        public IActionResult Edit(Jobtitle jobtitle)
        {
            db.Jobtitles.Update(jobtitle);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        /*------------------------------------------------------------------*/
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var dept = db.Jobtitles.Find(id);
            if (dept == null)
            {
                return RedirectToAction("Index");
            }
            db.Jobtitles.Remove(dept);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
