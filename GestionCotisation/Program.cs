using GestionCotisation.Data;
using GestionCotisation.Models;
using GestionCotisation.Services;
using GestionCotisation.Middleware;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

// 🔗 Connexion base de données
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 📦 Ajouter DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 🔐 Ajouter Identity (login/register) et UI
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.SignIn.RequireConfirmedEmail = false;
        
        // Politiques de mot de passe sécurisées
        options.Password.RequiredLength = 8;
        options.Password.RequiredUniqueChars = 3;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireDigit = true;
        
        // Configuration du verrouillage
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

// MVC + Razor Pages (Identity UI)
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});
builder.Services.AddRazorPages();

// Configuration des headers de sécurité
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "X-CSRF-TOKEN";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() 
        ? CookieSecurePolicy.None 
        : CookieSecurePolicy.Always;
    options.HeaderName = "X-XSRF-TOKEN";
});

// Ajout des services
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<AuditService>();

var app = builder.Build();

var env = app.Environment;
Rotativa.AspNetCore.RotativaConfiguration.Setup(env.WebRootPath, "Rotativa");

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Middleware de logging et sécurité
app.UseRequestLogging();
app.UseSecurityHeaders();

// IMPORTANT (authentification)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// endpoints for identity UI
app.MapRazorPages();

// Seed roles, admin user and default member
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    var roles = new[] { "Admin", "Treasurer", "Member" };
    foreach (var role in roles)
    {
        if (!roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
        {
            roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
        }
    }

    var adminEmail = builder.Configuration["AdminUser:Email"] ?? "admin@local.test";
    var adminPassword = builder.Configuration["AdminUser:Password"] ?? "Admin123!";
    var admin = userManager.FindByEmailAsync(adminEmail).GetAwaiter().GetResult();
    if (admin == null)
    {
        admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        var result = userManager.CreateAsync(admin, adminPassword).GetAwaiter().GetResult();
        if (result.Succeeded)
        {
            userManager.AddToRoleAsync(admin, "Admin").GetAwaiter().GetResult();
        }
    }

    // Seed a sample member for testing
    if (!db.Members.Any())
    {
        db.Members.Add(new GestionCotisation.Models.Member { Nom = "Doe", Prenom = "John", Telephone = "000000000" });
        db.SaveChanges();
    }

    // Donner rôle Member aux nouveaux utilisateurs
    var users = userManager.Users.ToList();
    foreach (var user in users)
    {
        if (!userManager.IsInRoleAsync(user, "Admin").GetAwaiter().GetResult())
        {
            userManager.AddToRoleAsync(user, "Member").GetAwaiter().GetResult();
        }
    }
}

app.Run();

