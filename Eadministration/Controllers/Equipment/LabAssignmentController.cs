using Eadministration.Areas.Identity.Data;
using Eadministration.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Eadministration.Controllers.Equipment
{
    [Authorize]
    public class LabAssignmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        public LabAssignmentController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Lab = new SelectList(_context.Labs, "LabId", "LabName"); 
            return View();
        }
        [HttpPost]
        public IActionResult Create(LabAssignment lab)
        {
            _context.LabAssignments.Add(lab);
            TempData["addlabassignment"] = "LabAssignment Added Successfully";
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Index()
        {
            var labassign = _context.LabAssignments
                .Include(l => l.Lab) 
                .ToList();

            return View(labassign);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var editlabass = _context.LabAssignments.Include(l => l.Lab).FirstOrDefault(l=> l.Id == id);
            if (editlabass == null)
            {
                return NotFound();
            }
            return View(editlabass);

        }
        [HttpPost]
        public IActionResult Edit(int id, LabAssignment lab)
        {
            var existinglab = _context.LabAssignments.Include(l=> l.Lab).FirstOrDefault(l => l.Id == id);
            if(existinglab == null)
            {
                return NotFound();
            }

            existinglab.AssignedDate = lab.AssignedDate;
            existinglab.DayOfWeek = lab.DayOfWeek;
            existinglab.StartTime = lab.StartTime;
            existinglab.EndTime = lab.EndTime;

            _context.SaveChanges();
            return RedirectToAction("Index");

        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var delete = _context.LabAssignments.Include(l => l.Lab).FirstOrDefault(l => l.Id == id);
            if(delete == null)
            {
                return NotFound();
            }
            return View(delete);
        }
        [HttpPost,ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var find = _context.LabAssignments.Find(id);
            if(find == null)
            {
                return NotFound();
            }
            _context.LabAssignments.Remove(find);
            TempData["labassignmentdelete"] = "LabAssignment Deleted Successfully";
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
