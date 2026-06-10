using Bilet4.Areas.Admin.ViewModels.Member;
using Bilet4.DAL;
using Bilet4.Models;
using Bilet4.Utilities.Enums;
using Bilet4.Utilities.Extentions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Threading.Tasks;

namespace Bilet4.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MemberController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<TeamMember> members = await _context.Members.ToListAsync();
            return View(members);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateVM vm)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }

            bool isExists = await _context.Members.AnyAsync(x => x.FullName == vm.FullName);

            if(isExists)
            {
                ModelState.AddModelError("FullName", "FullName already exists.");
                return View(vm);
            }

            if (!vm.Photo.CheckFileType("image/"))
            {
                ModelState.AddModelError("Photo", "Photo extentions is not true.");
                return View(vm);
            }

            if(!vm.Photo.CheckFileSize(10, FileSizeType.MB))
            {
                ModelState.AddModelError("Photo", "Photo size is not true.(Max size is 5MB)");
                return View(vm);
            }

            TeamMember member = new TeamMember
            {
                FullName = vm.FullName,
                Designation = vm.Designation,
                Image = await vm.Photo.CreateFile(_env.WebRootPath, "assets", "img")
            };

            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();
                      

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if(id == null || id < 1)
            {
                return BadRequest();
            }

            TeamMember member = await _context.Members.FirstOrDefaultAsync(x => x.Id == id);

            if(member == null)
            {
                return NotFound();
            }

            UpdateVM vm = new UpdateVM
            {
                FullName = member.FullName,
                Designation = member.Designation,
                Image = member.Image,
            };

            return View(vm);
        }


        [HttpPost]


        public async Task<IActionResult> Update(UpdateVM vm, int? id)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }

            if (id == null || id < 1)
            {
                return BadRequest();
            }

            TeamMember member = await _context.Members.FirstOrDefaultAsync(x => x.Id == id);

            if (member == null)
            {
                return NotFound();
            }

            bool isExists = await _context.Members.AnyAsync(x => x.FullName == vm.FullName && x.Id != id);

            if (isExists)
            {
                vm.Image = member.Image;
                ModelState.AddModelError("FullName", "FullName is exists.");
                return View(vm);
            }

            if(vm.Photo is not null)
            {
                if (!vm.Photo.CheckFileType("image/"))
                {
                    vm.Image = member.Image;
                    ModelState.AddModelError("Photo", "Photo extentions is not true.");
                    return View(vm);
                }

                if (!vm.Photo.CheckFileSize(10, FileSizeType.MB))
                {
                    vm.Image = member.Image;
                    ModelState.AddModelError("Photo", "Photo size is not true.(Max size is 5MB)");
                    return View(vm);
                }

                member.Image.DeleteFile(_env.WebRootPath, "assets", "img");
                member.Image = await vm.Photo.CreateFile(_env.WebRootPath, "assets", "img");
            }

            member.FullName = vm.FullName;
            member.Designation = vm.Designation;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            TeamMember member = await _context.Members.FirstOrDefaultAsync(x  => x.Id == id);

            if (member == null)
            {
                return NotFound();
            }

            member.Image.DeleteFile(_env.WebRootPath, "assets", "img");
            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
