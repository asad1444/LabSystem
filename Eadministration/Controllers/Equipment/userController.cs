using Eadministration.Areas.Identity.Data;
using Eadministration.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Eadministration.Controllers.Equipment
{
    
    public class userController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _usermanager;
        public userController(ApplicationDbContext context,UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _usermanager = userManager;
        }


        public IActionResult Index()
        {
            var complaints = _context.Compleens.Include(c => c.Equipment).ToList();
            return View(complaints);
          
        }


        public void GetEquipment()
        {
            var equip = _context.Equipment.ToList();
            ViewBag.Equipment = new SelectList(equip, "EquipmentId", "EquipmentName"); 
        }

        [HttpGet]
        public IActionResult Create()
        {
            GetEquipment(); 
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Compleen compleen)
        {
            var user = await _usermanager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

       
            var existingcomplain = _context.Compleens.FirstOrDefault(c => c.EquipmentId == compleen.EquipmentId);

            if (existingcomplain != null)
            {
                TempData["ErrorMessage"] = "This complaint is already registered in the database!";
                GetEquipment(); 
                return View(compleen);
            }

            compleen.UserId = user.Id;
            compleen.Status = "Pending";
            compleen.CreatedAt = DateTime.Now;

            _context.Compleens.Add(compleen);
            TempData["usercomplain"] = "Complain Added Successfully";
            await _context.SaveChangesAsync();


            return RedirectToAction("Index");
        }

    }
}
