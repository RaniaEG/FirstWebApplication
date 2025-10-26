using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using FirstWebApplication;

namespace FirstWebApplication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(UserManager<ApplicationUser> userManager,
                               RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // List all users
        public IActionResult Index()
        {
            var usersList = new List<ApplicationUser>();
            foreach (var u in _userManager.Users)
            {
                usersList.Add(u);
            }
            return View(usersList);
        }

        // Approve user
        [HttpPost]
        public async Task<IActionResult> Approve(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) { return RedirectToAction("Index"); }
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                user.IsApproved = true;
                await _userManager.UpdateAsync(user);
            }
            return RedirectToAction("Index");
        }

        // Edit names / email (simplified)
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) { return RedirectToAction("Index"); }
            var user = await _userManager.FindByIdAsync(id);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string id, string firstName, string lastName, string email)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) { return RedirectToAction("Index"); }

            if (!string.IsNullOrWhiteSpace(firstName)) { user.FirstName = firstName; }
            if (!string.IsNullOrWhiteSpace(lastName)) { user.LastName = lastName; }
            if (!string.IsNullOrWhiteSpace(email)) { user.Email = email; user.UserName = email; }

            await _userManager.UpdateAsync(user);
            return RedirectToAction("Index");
        }

        // Change role
        [HttpGet]
        public async Task<IActionResult> ChangeRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            ViewBag.AllRoles = new string[] { "Admin", "Pilot", "CaseHandler" };
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(string id, string role)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) { return RedirectToAction("Index"); }

            var currentRoles = await _userManager.GetRolesAsync(user);
            foreach (var r in currentRoles)
            {
                await _userManager.RemoveFromRoleAsync(user, r);
            }

            if (string.IsNullOrWhiteSpace(role)) { role = "Pilot"; }

            var roleExists = await _roleManager.RoleExistsAsync(role);
            if (!roleExists) { await _roleManager.CreateAsync(new IdentityRole(role)); }

            await _userManager.AddToRoleAsync(user, role);
            return RedirectToAction("Index");
        }
    }
}
