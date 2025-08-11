using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskApp.Data;
using TaskApp.Models;

namespace TaskApp.Controllers
{
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TasksController(ApplicationDbContext db) => _db = db;

        // GET: Tasks
        // GET: Tasks
        public IActionResult Index(string searchString, string category, string priority)
        {
            var tasks = _db.TaskItems.AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(searchString))
            {
                tasks = tasks.Where(t => t.Name.Contains(searchString) || t.Description.Contains(searchString));
            }

            // Category filter
            if (!string.IsNullOrEmpty(category))
            {
                tasks = tasks.Where(t => t.Category == category);
            }

            // Priority filter
            if (!string.IsNullOrEmpty(priority) && Enum.TryParse<PriorityLevel>(priority, out var parsedPriority))
            {
                tasks = tasks.Where(t => t.Priority == parsedPriority);
            }

            // Fixed sort: DueDate ascending, then by Name
            tasks = tasks.OrderBy(t => t.DueDate).ThenBy(t => t.Name);
            var now = DateTime.Now;
            var upcomingDeadlines = tasks
                .Where(t => t.DueDate.HasValue && t.DueDate.Value <= now.AddDays(1) && !t.IsCompleted)
                .ToList();

            ViewBag.UpcomingDeadlines = upcomingDeadlines;

            return View(tasks.ToList());
        }



        public IActionResult Dashboard()
        {
            var tasks = _db.TaskItems.ToList();

            ViewBag.CompletedTasks = tasks.Count(t => t.IsCompleted);
            ViewBag.PendingTasks = tasks.Count(t => !t.IsCompleted);

            var categoryData = tasks
                .GroupBy(t => t.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToList();

            ViewBag.Categories = categoryData.Select(c => c.Category).ToList();
            ViewBag.CategoryCounts = categoryData.Select(c => c.Count).ToList();

            return View();
        }


        // GET: Tasks/Create
        public IActionResult Create() => View();

        // POST: Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskItem task)
        {
            if (!ModelState.IsValid) return View(task);

            task.CreatedAt = DateTime.Now;
            _db.Add(task);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Task created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Tasks/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _db.TaskItems.FindAsync(id);
            if (task == null) return NotFound();
            return View(task);
        }

        // POST: Tasks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskItem task)
        {
            if (id != task.Id) return BadRequest();
            if (!ModelState.IsValid) return View(task);

            try
            {
                _db.Update(task);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Task updated.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.TaskItems.AnyAsync(e => e.Id == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Tasks/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _db.TaskItems.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) return NotFound();
            return View(task);
        }

        // POST: Tasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _db.TaskItems.FindAsync(id);
            if (task != null)
            {
                _db.TaskItems.Remove(task);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Task deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
