using Eadministration.Areas.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eadministration.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.AspNetCore.Authorization;

namespace Eadministration.Controllers
{
    [Authorize]
    public class ShowAdminComplainController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ShowAdminComplainController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult ShowAdmins()
        {
            var show = _context.Compleens
                .Include(c => c.User)
                .Include(c => c.Equipment)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
            return View(show);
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

            if (string.IsNullOrEmpty(comp.Status) && comp.Status != "In Progress" || comp.AssignedTo != "huzaifa@gmail.com")
            {
                TempData["errormessage"] = "Your status and username is incorrect!";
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
                if (comp.ResolvedAt.HasValue)
                {
                    existingComplaint.ResolvedAt = comp.ResolvedAt;
                }

                _context.Compleens.Update(existingComplaint);
                _context.SaveChanges();

                return RedirectToAction("ShowAdmins");
            }
        }

        public IActionResult ShowRequest()
        {
            var showrequest = _context.LabRequests.Include(l => l.Department).ToList();
            return View(showrequest);
        }
        [HttpGet]
        public IActionResult Editrequest(int id)
        {
            var reque = _context.LabRequests.FirstOrDefault(x => x.RequestId == id);
            if (reque == null)
            {
                return NotFound();
            }

            return View(reque);
        }
        [HttpPost]
        public IActionResult Editrequest(LabRequest request, int id)
        {
            var existingRequest = _context.LabRequests.FirstOrDefault(x => x.RequestId == id);
            if (existingRequest == null)
            {
                return NotFound();
            }
            if (request.Status == "1")
            {
                existingRequest.Status = LabRequestStatus.Approved.ToString();
            }
            else if(request.Status == "2")
            {
                existingRequest.Status = LabRequestStatus.Rejected.ToString();
            }
            else
            {
                existingRequest.Status = LabRequestStatus.Pending.ToString();
            }
            existingRequest.Reason = request.Reason;
            existingRequest.RequestedDateTime = request.RequestedDateTime;
            TempData["requestapprovedmessage"] = "Request Approved Successfully";
            _context.SaveChanges();

            return RedirectToAction("ShowRequest");
        }

    }
}
