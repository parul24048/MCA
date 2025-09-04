using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cookie authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
         options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// password hasher (from Microsoft.AspNetCore.Identity)
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();



var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
    


using (var scope = app.Services.CreateScope())
{
    // Optional: create DB and seed admin
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    ctx.Database.Migrate();

    // seed a default admin if none exists (only for dev)
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>();
    if (!ctx.AppUsers.Any(u => u.Role == Role.Admin))
    {
        var admin = new AppUser
        {
            FullName = "Super Admin",
            Email = "admin@local.test",
            Role = Role.Admin
        };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin@123"); // change password
        ctx.AppUsers.Add(admin);
        ctx.SaveChanges();
    }
}
app.Run();
