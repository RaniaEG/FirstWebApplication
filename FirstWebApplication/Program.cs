using MySqlConnector;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using FirstWebApplication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using Microsoft.EntityFrameworkCore.Infrastructure;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


// Connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
DbConfigurator.ConnectionString = connectionString;

// DbContext for EF + Identity (MySQL)
builder.Services.AddDbContext<ApplicationDbContext>(DbConfigurator.Configure);


// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(IdentityConfigurator.Configure)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(CookieConfigurator.Configure);

// Register MySqlConnection if needed by other services
builder.Services.AddSingleton(new MySqlConnection(connectionString));

var app = builder.Build();

// Seed Roles (Admin, Pilot, CaseHandler) and optional default admin
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FirstWebApplication.ApplicationDbContext>();
    db.Database.Migrate();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Admin", "Pilot", "CaseHandler" };

    foreach (var roleName in roles)
    {
        var roleExists = roleManager.RoleExistsAsync(roleName).GetAwaiter().GetResult();
        if (!roleExists)
        {
            var createResult = roleManager.CreateAsync(new IdentityRole(roleName)).GetAwaiter().GetResult();
        }
    }

    // Optional: create a default admin if configured in appsettings (this is required only for the first run in order to create the admin account)
    var adminEmail = builder.Configuration["AdminUser:Email"];
    var adminPassword = builder.Configuration["AdminUser:Password"];
    var adminFirst = builder.Configuration["AdminUser:FirstName"];
    var adminLast = builder.Configuration["AdminUser:LastName"];

    if (!string.IsNullOrEmpty(adminEmail) && !string.IsNullOrEmpty(adminPassword))
    {
        var existing = userManager.FindByEmailAsync(adminEmail).GetAwaiter().GetResult();
        if (existing == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = adminFirst ?? "Admin",
                LastName = adminLast ?? "User",
                EmailConfirmed = true,
                IsApproved = true
            };
            var create = userManager.CreateAsync(admin, adminPassword).GetAwaiter().GetResult();
            if (create.Succeeded)
            {
                var addRole = userManager.AddToRoleAsync(admin, "Admin").GetAwaiter().GetResult();
            }
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();











