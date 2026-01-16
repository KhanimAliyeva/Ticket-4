using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ticket4.Context;
using Ticket4.Helpers;
using Ticket4.Models;
using Ticket4.ViewModels.Employee;

namespace Ticket4.Areas.Admin.Controllers;
[Area("Admin")]

public class EmployeeController(AppDbContext _context , IWebHostEnvironment _environment) : Controller
{
    public IActionResult Index()
    {
        var employees = _context.Employees.Select(e => new EmployeeGetVM
        {
            Id=e.Id,
            Name=e.Name,
            BranchName=e.Branch.Name
        }).ToList();
        return View(employees);
    }

    public IActionResult Create()
    {
        SendBranchesWithViews();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(EmployeeCreateVM vm)
    {
        SendBranchesWithViews();
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        if(vm.ImageFile is not null)
        {
            if (!vm.ImageFile.CheckSize(2))
            {
                ModelState.AddModelError("ImageFile", "Image size must be less than 2mb");
                return View(vm);
            }
            if (!vm.ImageFile.CheckType("image/"))
            {
                ModelState.AddModelError("ImageFile", "Image type must be in image format");
                return View(vm);
            }
        }

        var existBranch = _context.Branches.Any(x=>x.Id==vm.BranchId);
        if (!existBranch)
        {
            ModelState.AddModelError("BranchId", "Branch is not valid.");
        }

        string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img");
        string imageUrl = vm.ImageFile.SaveFile(folderPath);

        Employee employee = new()
        {
            Name = vm.Name,
            BranchId = vm.BranchId,
            ImageUrl = imageUrl
        };

        _context.Employees.Add(employee);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var employee = _context.Employees.Find(id);
        if(employee is null)
        {
            return NotFound();
        }

        string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img");
        string path = Path.Combine(folderPath, employee.ImageUrl);
        _context.Employees.Remove(employee);
        _context.SaveChanges();

        if (System.IO.File.Exists(path))
            System.IO.File.Delete(path);

        return RedirectToAction(nameof(Index));

    }


    public IActionResult Update(int id)
    {
        var employee = _context.Employees.Find(id);
        if(employee is null)
        {
            return NotFound();
        }

        EmployeeUpdateVM vm = new EmployeeUpdateVM()
        {
            Name=employee.Name,
            BranchId=employee.BranchId
        };
        SendBranchesWithViews();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(EmployeeUpdateVM vm)
    {
        SendBranchesWithViews();
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var exisEmployee = _context.Employees.Find(vm.Id);
        if(exisEmployee ==null)
        {
            return NotFound();
        }

        if (vm.ImageFile is not null)
        {
            if (!vm.ImageFile.CheckSize(2))
            {
                ModelState.AddModelError("ImageFile", "Image size must be less than 2mb");
                return View(vm);
            }
            if (!vm.ImageFile.CheckType("image/"))
            {
                ModelState.AddModelError("ImageFile", "Image type must be in image format");
                return View(vm);
            }
        }

        var existBranch = _context.Branches.Any(x => x.Id == vm.BranchId);
        if (!existBranch)
        {
            ModelState.AddModelError("BranchId", "Branch is not valid.");
        }

        if(vm.ImageFile is not null)
        {
            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img");
            string newPath = vm.ImageFile.SaveFile(folderPath);
            string oldPath = Path.Combine(folderPath, exisEmployee.ImageUrl);
            if (System.IO.File.Exists(oldPath))
                System.IO.File.Delete(oldPath);

            exisEmployee.ImageUrl = newPath;
        }
        exisEmployee.Name = vm.Name;
        exisEmployee.BranchId = vm.BranchId;

        _context.Employees.Update(exisEmployee);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));


    }











    private void SendBranchesWithViews()
    {
        var branches = _context.Branches.Select(b => new SelectListItem
        {
            Text = b.Name,
            Value = b.Id.ToString()
        }).ToList();

        ViewBag.Branches = branches;
    }
}
