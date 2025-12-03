using Eadministration.Areas.Identity.Data;
using Eadministration.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eadministration.Controllers.Equipment
{
    [Authorize(Roles ="Admin")]
    public class DepartmentController : Controller
    {
      private readonly ApplicationDbContext _context;
        public DepartmentController(ApplicationDbContext context)
        {
            _context = context; 
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Department depart)
        {
            var dep = _context.Departments.Add(depart);
            TempData["adddepartment"] = "Department Added Successfully";
            _context.SaveChanges();
            return RedirectToAction("Index");   
        }

        public IActionResult Index()
        {
            var showdep = _context.Departments.ToList();
            return View(showdep);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var find = _context.Departments.Find(id);
            if(find == null)
            {
                return NotFound();
            }
            return View(find);
        }
        [HttpPost]
        public IActionResult Edit(Department dep) 
        
        {
            _context.Departments.Update(dep);
                TempData["departmentupdate"] = "Department Update Successfully";
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
