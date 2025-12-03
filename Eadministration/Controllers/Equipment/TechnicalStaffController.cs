using Eadministration.Areas.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eadministration.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;


namespace Eadministration.Controllers
{
    [Authorize]
    public class TechnicalStaffController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TechnicalStaffController(ApplicationDbContext Context)
        {
            _context = Context;
        }

        public IActionResult ShowComplaint()
        { 
      var complaints = _context.Compleens
          .Include(c => c.Equipment)
          .OrderByDescending(c => c.ComplaintId)
          .ToList();

            return View(complaints);
    }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var edit = _context.Compleens
                        .Include(c => c.Equipment)
                        .FirstOrDefault(c => c.ComplaintId == id);

            if (edit == null)
            {
                return NotFound();
            }

            ViewBag.StatusList = new SelectList(new List<string> { "Pending", "In Progress", "Resolved", "Closed" });

            ViewBag.Users = new SelectList(_context.Users, "UserName", "UserName", edit.AssignedTo);

            return View(edit);
        }

        [HttpPost]
        public IActionResult Edit(Compleen comp)
        {
            var existingComplaint = _context.Compleens.FirstOrDefault(c => c.ComplaintId == comp.ComplaintId);

            if (existingComplaint == null)
            {
                return NotFound();
            }
            if (comp.Status != "Resolved" || comp.AssignedTo != "admin@admin.com")
            {
                TempData["techmessage"] = "Your status or username is incorrect!";
                return RedirectToAction("Edit", new { id = comp.ComplaintId });

            }
            else
            {
                existingComplaint.Status = comp.Status;
                existingComplaint.Description = comp.Description;

                if (!string.IsNullOrEmpty(comp.AssignedTo))
                {
                    existingComplaint.AssignedTo = comp.AssignedTo;
                    existingComplaint.AssignedAt = DateTime.Now;
                }

                _context.Compleens.Update(existingComplaint);
                _context.SaveChanges();

                return RedirectToAction("ShowComplaint");
            }
        }




    }
}
