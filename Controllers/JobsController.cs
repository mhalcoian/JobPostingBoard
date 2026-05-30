using JobPostingBoard.Data;
using JobPostingBoard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPostingBoard.Controllers
{
    public class JobsController : Controller
    {
        private readonly JobsDBContext _context;

        public JobsController(JobsDBContext context) 
        {
            this._context = context;
        }

        public async Task<IActionResult> Index()
        {
            var jobs = await this._context.Jobs.OrderByDescending(job => job.Id).ToListAsync();
            return View(jobs);
        }

        public IActionResult Create()
        {
            return View();
        }

        public async Task<IActionResult> Update(int id)
        {
            var jobs = await this._context.Jobs.FirstOrDefaultAsync(i => i.Id == id);
            return View(jobs);
        }

        public async Task<IActionResult> Remove(int id)
        {
            var jobs = await this._context.Jobs.FirstOrDefaultAsync(i => i.Id == id);
            return View(jobs);
        }

        public async Task<IActionResult> Details(int id)
        {
            var jobs = await this._context.Jobs.FirstOrDefaultAsync(i => i.Id == id);
            if (jobs == null)
            {
                return NotFound();
            }
            return View(jobs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Jobs jobs)
        {
            if (ModelState.IsValid)
            {
                this._context.Jobs.Add(jobs);
                await this._context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(jobs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Jobs jobs)
        {
            if (ModelState.IsValid)
            {
                this._context.Jobs.Update(jobs);
                await this._context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(jobs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveJobPost(int id)
        {
            var jobs = await this._context.Jobs.FirstOrDefaultAsync(i => i.Id == id);
            if (jobs != null)
            {
                this._context.Jobs.Remove(jobs);
                await this._context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
