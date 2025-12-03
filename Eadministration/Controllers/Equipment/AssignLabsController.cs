using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Eadministration.Models;
using Eadministration.Areas.Identity.Data;

namespace Eadministration.Controllers
{
    [Authorize(Roles ="Instructor")]
    public class AssignLabsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AssignLabsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult AssignLabs()
        {
            var assignedEquipment = _context.Equipment
                .Include(e => e.Lab)
                .Include(e => e.User)
                .ToList();

            return View(assignedEquipment);
        }
    }
}
