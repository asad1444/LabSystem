using Eadministration.Areas.Identity.Data;
using Eadministration.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eadministration.Controllers
{
    [Authorize(Roles ="Admin")]
    public class LabController : Controller
    {
        private readonly ApplicationDbContext _context;
        public LabController(ApplicationDbContext context)

        {
            this._context = context;

        }
        [HttpGet]
        public IActionResult AddLab()
        {
            return View();  
        }
        [HttpPost]
        public IActionResult AddLab(Lab lab)
        {
            var existinglab = _context.Labs.FirstOrDefault(l => l.LabName == lab.LabName);
            if(existinglab != null)
            {
                TempData["laberrormessage"] = "This lab is already in database";
                return View(existinglab);
            }
            var add = _context.Labs.Add(lab);
            TempData["SuccessMessage"] = "Lab Added Successfully";
            _context.SaveChanges();
            return RedirectToAction("ShowLab");
        }

        public IActionResult ShowLab()
        {
            var showlab = _context.Labs.ToList();
            return View(showlab);  
        }

        [HttpGet]
        public IActionResult Edit(int id)

        {
            var find = _context.Labs.Find(id);
            return View(find);

        }
        [HttpPost]  
        public IActionResult Edit(Lab lab)
        {
            _context.Labs.Update(lab);
            TempData["labeditmessage"] = "Lab Update Successfully";
            _context.SaveChanges();
            return RedirectToAction("ShowLab");
       

        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var lab = _context.Labs.Find(id);
            if (lab == null)
            {
                return NotFound();
            }
            return View(lab);
        }

        [HttpPost,ActionName("Delete")]
        public IActionResult DeleteConfirmed(int LabId)
        {
            var lab = _context.Labs.Find(LabId);
            if (lab == null)
            {
                return NotFound();
            }

            _context.Labs.Remove(lab);
            TempData["labdeletemessage"] = "Lab Delete Successfully";
            _context.SaveChanges();

            return RedirectToAction("ShowLab");
        }

    }
}
