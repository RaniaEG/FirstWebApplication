using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstWebApplication.Controllers
{
    [Authorize(Roles = "CaseHandler")]
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // List all pending obstacles
        public async Task<IActionResult> Index()
        {
            var list = new List<Obstacle>();
            var sql = "SELECT * FROM Obstacles WHERE Status = {0}";
            foreach (var o in await _db.Obstacles.FromSqlRaw(sql, (int)ObstacleStatus.Pending).ToListAsync())
            {
                list.Add(o);
            }
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var sql = "SELECT * FROM Obstacles WHERE Id = {0}";
            var found = await _db.Obstacles.FromSqlRaw(sql, id).ToListAsync();
            if (found.Count == 0) { return NotFound(); }
            return View(found[0]);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var sqlList = await _db.Obstacles.FromSqlRaw("SELECT * FROM Obstacles WHERE Id = {0}", id).ToListAsync();
            if (sqlList.Count == 0) { return NotFound(); }
            var registeredObstacle = sqlList[0];


            // Approve as normal
            registeredObstacle.Status = ObstacleStatus.Approved;
            registeredObstacle.ApprovedAt = System.DateTime.UtcNow;
            registeredObstacle.ReviewerUserId = user.Id;
            _db.Update(registeredObstacle);
            await _db.SaveChangesAsync();


            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id, string feedback)
        {
            var user = await _userManager.GetUserAsync(User);
            var sqlList = await _db.Obstacles.FromSqlRaw("SELECT * FROM Obstacles WHERE Id = {0}", id).ToListAsync();
            if (sqlList.Count == 0) { return NotFound(); }
            var o = sqlList[0];

            o.Status = ObstacleStatus.Rejected;
            o.ReviewerUserId = user.Id;
            o.ReviewerFeedback = feedback ?? string.Empty;
            _db.Update(o);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
