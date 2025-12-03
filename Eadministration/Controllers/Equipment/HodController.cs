using Eadministration.Areas.Identity.Data;
using Eadministration.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Eadministration.Controllers.Equipment
{
    [Authorize]
    public class HodController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager; // ✅ Inject UserManager

        public HodController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public IActionResult ShowComplaint()
        {
            var complaints = _context.Compleens
                .Include(c => c.Equipment)
                .OrderByDescending(c => c.ComplaintId) // Latest entries first
                .ToList();

            return View(complaints);
        }


        [HttpGet]
        public IActionResult Create()
        {
            var departments = _context.Departments.ToList(); 

            ViewBag.Departments = new SelectList(departments, "Id", "Name"); 

            var model = new LabRequest
            {
                RequestedDateTime = DateTime.Now // ✅ Default current time
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(LabRequest labRequest)
        {
            var user = await _userManager.GetUserAsync(User); // ✅ Get logged-in user
            if (user == null)
            {
                return Unauthorized(); 
            }

           
            labRequest.UserId = user.Id;
            labRequest.Status = LabRequestStatus.Pending.ToString(); 
            labRequest.RequestedDateTime = DateTime.Now;

            _context.LabRequests.Add(labRequest);
            TempData["addrequest"] = "Add Labrequest Successfully";
            await _context.SaveChangesAsync(); 

            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            var showrequest = _context.LabRequests.Include(l=> l.Department).ToList();
            return View(showrequest);
        }

    }
}
