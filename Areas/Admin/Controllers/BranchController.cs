using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticket4.Context;
using Ticket4.Models;
using Ticket4.ViewModels.Branch;

namespace Ticket4.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BranchController(AppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var branches = _context.Branches.Select(x => new BranchVM()
            {
                Id=x.Id,
                Name=x.Name
            }).ToList();
            return View(branches);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BranchVM branch)
        {
            if (!ModelState.IsValid)
            {
                return View(branch);
            }

            Branch newBranch = new()
            {
                Name = branch.Name,
                Id = branch.Id
            };

            _context.Branches.Add(newBranch);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var branch = _context.Branches.Find(id);
            if (branch is null)
            {
                ModelState.AddModelError("BranchId", "Invalid Branch");
            }

            _context.Branches.Remove(branch);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var branch = _context.Branches.Find(id);
            if (branch == null)
                return NotFound();

            BranchVM vm = new()
            {
                Id = branch.Id,
                Name = branch.Name
            };

            return View(vm); 
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(BranchVM branch)
        {
            if (!ModelState.IsValid)
            {
                return View(branch);
            }
            var existBranch = _context.Branches.Find(branch.Id);
            if (existBranch is null)
            {
                ModelState.AddModelError("BranchId", "Invalid Branch");
            }

            existBranch.Name = branch.Name;
            _context.Branches.Update(existBranch);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
