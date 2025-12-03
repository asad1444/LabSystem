using Eadministration.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eadministration.Controllers.Equipment
{
    [Authorize(Roles ="User")]  
    public class UserLabAssignmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        public UserLabAssignmentController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var userlabassignment = _context.LabAssignments.Include(l => l.Lab).ToList();
            return View(userlabassignment);
        }
    }
}
