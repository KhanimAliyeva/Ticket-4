using Microsoft.AspNetCore.Mvc;
using Ticket4.Context;
using Ticket4.Models;

namespace Ticket4.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController(AppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        
    }
}
