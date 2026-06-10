using System.Diagnostics;
using System.Threading.Tasks;
using Bilet4.DAL;
using Bilet4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet4.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<TeamMember> members = await _context.Members.ToListAsync();
            return View(members);
        }

        
    }
}
