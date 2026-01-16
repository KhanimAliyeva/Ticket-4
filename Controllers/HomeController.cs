using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Ticket4.Context;
using Ticket4.Models;
using Ticket4.ViewModels.Employee;

namespace Ticket4.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {

      
        public IActionResult Index()
        {
            var employees = _context.Employees.Select(x => new EmployeeGetVM
            {
                Id=x.Id,
                Name=x.Name,
                ImageUrl=x.ImageUrl
            }).ToList();
            return View();
        }

       
    }
}
