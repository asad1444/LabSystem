using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Eadministration.Models;
using Eadministration.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;

namespace Eadministration.Controllers
{
    [Authorize(Roles ="Admin")]
    public class EquipmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> roleManager;

        public EquipmentController(ApplicationDbContext context, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            this.roleManager = roleManager;
        }


        public IActionResult ShowEquipment()
        {
            var equipmentList = _context.Equipment
                .Include(e => e.Lab)
                .Include(e => e.User).
                Include(e => e.Compleen)
                .ToList();
            return View(equipmentList);
        }

        public IActionResult AddEquipment()
        {
            ViewBag.Labs = new SelectList(_context.Labs, "LabId", "LabName");
            ViewBag.Roles = new SelectList(_context.Roles, "Id", "Name");

            ViewBag.EnumStatus = new SelectList(Enum.GetValues(typeof(EquipmentStatus))
                .Cast<EquipmentStatus>()
                .Select(e => new { Value = (int)e, Text = e.ToString() }), "Value", "Text");

            return View();
        }

        [HttpPost]
        public IActionResult AddEquipment(Eadministration.Models.Equipment equipment)
        {
            var existingEquipment = _context.Equipment.FirstOrDefault(x => x.EquipmentName == equipment.EquipmentName);
            if (existingEquipment != null)
            {
                TempData["message"] = "This equipment already exists in the database or username is incorrect";

                ViewBag.EnumStatus = new SelectList(Enum.GetValues(typeof(EquipmentStatus))
                    .Cast<EquipmentStatus>()
                    .Select(e => new { Value = (int)e, Text = e.ToString() }), "Value", "Text", equipment.Status);
                ViewBag.Labs = new SelectList(_context.Labs, "LabId", "LabName", equipment.LabId);
                ViewBag.Roles = new SelectList(_context.Roles, "Id", "Name", equipment.Assigned);

                return View(equipment);
            }
            else
            {
                _context.Equipment.Add(equipment);
                TempData["equipmentmessage"] = "Equipment Added Successfully";
                _context.SaveChanges();

                return RedirectToAction(nameof(ShowEquipment));
            }
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Labs = new SelectList(_context.Labs, "LabId", "LabName");
            ViewBag.Users = new SelectList(_context.Users, "Id", "UserName");
            ViewBag.EnumStatus = new SelectList(Enum.GetValues(typeof(EquipmentStatus))
               .Cast<EquipmentStatus>()
               .Select(e => new { Value = (int)e, Text = e.ToString() }), "Value", "Text");
            var find = _context.Equipment.Include(e => e.Lab).FirstOrDefault(e=> e.EquipmentId == id);
            if(find == null)
            {
                return NotFound();
            }
            

            return View(find);
        }
        [HttpPost]
        public IActionResult Edit(Eadministration.Models.Equipment equipment)
        {
            var existingEquipment = _context.Equipment
                .FirstOrDefault(x => x.EquipmentName == equipment.EquipmentName && x.EquipmentId != equipment.EquipmentId);

            bool isAssignedValid = string.IsNullOrEmpty(equipment.Assigned) ||
                                   _context.Users.Any(u => u.Id == equipment.Assigned);

            if (existingEquipment != null || !isAssignedValid)
            {
                TempData["message"] = "This equipment already exists in the database or the username is incorrect.";
                ViewBag.Labs = new SelectList(_context.Labs, "LabId", "LabName", equipment.LabId);
                ViewBag.Users = new SelectList(_context.Users, "Id", "UserName", equipment.Assigned);
                ViewBag.EnumStatus = new SelectList(Enum.GetValues(typeof(EquipmentStatus))
                    .Cast<EquipmentStatus>()
                    .Select(e => new { Value = (int)e, Text = e.ToString() }), "Value", "Text", equipment.Status);
                return View(equipment);
            }
         

            _context.Equipment.Update(equipment);
            _context.SaveChanges();
            return RedirectToAction(nameof(ShowEquipment));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var delteequipment = _context.Equipment.Include(e => e.Lab).FirstOrDefault(e => e.EquipmentId == id);
            if(delteequipment == null)
            {
                return NotFound();
            }
            return View(delteequipment);
        }
        [HttpPost,ActionName("Delete")]  
        public IActionResult DeleteConfirmed(int id)
        {
            var equipment = _context.Equipment.Find(id);
            if(equipment == null)
            {
                return NotFound();
            }
            _context.Equipment.Remove(equipment);
            TempData["equipmentdeletemessage"] = "Equipement Deleted Successfully";
            _context.SaveChanges();
            return RedirectToAction("ShowEquipment");
         
        }
      
       
    }
}
