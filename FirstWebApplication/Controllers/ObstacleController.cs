using FirstWebApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstWebApplication.Controllers
{
    [Authorize(Roles = "Pilot")]
    public class ObstacleController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ObstacleController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // Create new obstacle (Pending)
        [HttpGet]
        public IActionResult Create()
        {
            return View("DataForm", new ObstacleData());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ObstacleData model)
        {
            if (!ModelState.IsValid)
            {
                return View("DataForm", model);
            }

            var user = await _userManager.GetUserAsync(User);

            var obs = new Obstacle();
            obs.ObstacleName = model.ObstacleName;
            obs.ObstacleHeight = model.ObstacleHeight;
            obs.ObstacleDescription = model.ObstacleDescription;
            obs.GeometryGeoJson = model.GeometryGeoJson ?? string.Empty;
            obs.PilotUserId = user.Id;
            obs.Status = ObstacleStatus.Pending;
            obs.CreatedAt = DateTime.UtcNow;

            _db.Obstacles.Add(obs);
            await _db.SaveChangesAsync();

            return View("Overview", model);
        }

        // My pending obstacles
        [HttpGet]
        public async Task<IActionResult> MyPending()
        {
            var list = new List<Obstacle>();

            var user = await _userManager.GetUserAsync(User);
            // Avoid lambdas by using raw SQL query
            var sql = "SELECT * FROM Obstacles WHERE PilotUserId = {0} AND Status = {1}";
            foreach (var item in await _db.Obstacles.FromSqlRaw(sql, user.Id, (int)ObstacleStatus.Pending).ToListAsync())
            {
                list.Add(item);
            }
            return View(list);
        }

        // Approved obstacles - global
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Approved()
        {
            var list = new List<Obstacle>();
            var sql = "SELECT * FROM Obstacles WHERE Status = {0}";
            foreach (var item in await _db.Obstacles.FromSqlRaw(sql, (int)ObstacleStatus.Approved).ToListAsync())
            {
                list.Add(item);
            }
            return View(list);
        }

        // Edit obstacle
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var sql = "SELECT * FROM Obstacles WHERE Id = {0}";
            var entities = await _db.Obstacles.FromSqlRaw(sql, id).ToListAsync();
            if (entities.Count == 0) { return NotFound(); }
            var o = entities[0];

            var user = await _userManager.GetUserAsync(User);
            if (o.PilotUserId != user.Id) { return Forbid(); }


            var data = new ObstacleData();
            data.ObstacleName = o.ObstacleName;
            data.ObstacleHeight = o.ObstacleHeight;
            data.ObstacleDescription = o.ObstacleDescription;
            data.GeometryGeoJson = o.GeometryGeoJson;
            ViewBag.EntityId = o.Id;
            ViewBag.FormAction = "Edit";
            return View("DataForm", data);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ObstacleData model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EntityId = id;
                return View("DataForm", model);
            }
            var sql = "SELECT * FROM Obstacles WHERE Id = {0}";
            var found = await _db.Obstacles.FromSqlRaw(sql, id).ToListAsync();
            if (found.Count == 0) { return NotFound(); }
            var o = found[0];

            var user = await _userManager.GetUserAsync(User);
            if (o.PilotUserId != user.Id) { return Forbid(); }

            o.ObstacleName = model.ObstacleName;
            o.ObstacleHeight = model.ObstacleHeight;
            o.ObstacleDescription = model.ObstacleDescription;
            o.GeometryGeoJson = model.GeometryGeoJson ?? string.Empty;
            o.UpdatedAt = DateTime.UtcNow;
            o.Status = ObstacleStatus.Pending; // remain pending until case handler approves

            _db.Update(o);
            await _db.SaveChangesAsync();

            return RedirectToAction("MyPending");
        }

    }
}
