using Eadministration.Areas.Identity.Data;
using Eadministration.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Eadministration.Controllers.Equipment
{
    [Authorize(Roles ="User")]
    public class SoftwareController : Controller
    {
        
            private readonly ApplicationDbContext _context;

            public SoftwareController(ApplicationDbContext context)
            {
                _context = context;
            }

            public IActionResult Create()
            {
            ViewBag.LabId = new SelectList(_context.Labs, "LabId", "LabName");

            return View();
            }

        [HttpPost]
        public IActionResult Create(Software model)
        {
           
                model.DownloadLink = $"https://www.google.com/search?q={Uri.EscapeDataString(model.SoftwareName + " download")}";
                model.GuideLink = $"https://www.google.com/search?q={Uri.EscapeDataString(model.SoftwareName + " user guide")}";

                _context.Softwares.Add(model);
            TempData["softwareadded"] = "Software Added Successfully";
                _context.SaveChanges();
                return RedirectToAction("Index");
            

        }



        public IActionResult Index()
        {
            var showsoftware = _context.Softwares.Include(s => s.Lab).ToList();
            return View(showsoftware);
        }
        }

    }

