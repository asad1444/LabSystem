using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eadministration.Models;
using System;
using System.Linq;
using Eadministration.Areas.Identity.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace Eadministration.Controllers
{
    [Authorize]
    public class CompleenController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager; 

        public CompleenController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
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
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(); 
            }

            compleen.UserId = user.Id; 
            compleen.Status = "Pending";
            compleen.CreatedAt = DateTime.Now;

    
                _context.Compleens.Add(compleen);
            TempData["complainaddedmessage"] = "Complain Added Successfully";
                await _context.SaveChangesAsync();
            GetEquipment();
                return RedirectToAction("Index");
           
         
        }
    }

}