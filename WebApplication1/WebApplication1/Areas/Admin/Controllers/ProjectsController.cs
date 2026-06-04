using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Areas.Admin.ModelViews.ProjectVM;
using WebApplication1.Areas.Admin.Utilities.Enums;
using WebApplication1.Areas.Admin.Utilities.Extentions;
using WebApplication1.DAL.Contexts;
using WebApplication1.Models;

namespace WebApplication1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public ProjectsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Project> projects = await _context.Projects.ToListAsync();
            return View(projects);
        }
        public IActionResult AddProject()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddProject(AddProjectVM addVM)
        {
            if (!ModelState.IsValid)
            {
                return View(addVM);
            }

            bool IsExist = await _context.Projects.AnyAsync(p => p.Title.ToLower().Trim() == addVM.Title.ToLower().Trim());

            if (IsExist)
            {
                ModelState.AddModelError("Title", "This title is already exist");
                return View(addVM);
            }

            if (!addVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "Please select image file");
                return View(addVM);
            }

            if (!addVM.Photo.ValidateSize(2, FileSizeType.MB))
            {
                ModelState.AddModelError("Photo", "Please select image file less than 2MB");
                return View(addVM);
            }

            Project project = new Project
            {
                Title = addVM.Title,
                Job = addVM.Job,
                ImgPath = await addVM.Photo.CreateFileAsync(_env.WebRootPath, "assets", "images")
            };

            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> UpdateProject(int? id)
        {
            if (id == null || id < 1) { return BadRequest(); }
            Project project = await _context.Projects.FirstOrDefaultAsync(x => x.Id == id);
            if (project is null) { return NotFound(); }
            UpdateProjectVM updateVM = new UpdateProjectVM
            {
                Title = project.Title,
                Job = project.Job,
                ImgPath = project.ImgPath
            };
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateProject(int? id, UpdateProjectVM updateVM)
        {
            if (id == null || id < 1) { return BadRequest(); }
            Project project = await _context.Projects.FirstOrDefaultAsync(x => x.Id == id);
            if (project is null) { return NotFound(); }
            if (!ModelState.IsValid)
            {
                return View(updateVM);
            }
            if (updateVM.Photo != null)
            {
                if (!updateVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "Please select image file");
                    return View(updateVM);
                }

                if (!updateVM.Photo.ValidateSize(2, FileSizeType.MB))
                {
                    ModelState.AddModelError("Photo", "Please select image file less than 2MB");
                    return View(updateVM);
                }
                project.ImgPath = await updateVM.Photo.CreateFileAsync(_env.WebRootPath, "assets", "images");
            }

            project.Title = updateVM.Title;
            project.Job = updateVM.Job;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteProject(int? id)
        {
            if (id == null || id < 1) { return BadRequest(); }
            Project project = await _context.Projects.FirstOrDefaultAsync(x => x.Id == id);
            if (project is null) { return NotFound(); }
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}