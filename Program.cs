using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using cafe_Shop_project.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using cafe_Shop_project.Models;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("SQLServerCafeConnection") ?? throw new InvalidOperationException("Connection string 'SQLServerCafeConnection' not found.");
builder.Services.AddDbContext<CafeDBContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<User, IdentityRole>()
                    .AddEntityFrameworkStores<CafeDBContext>()
                    .AddDefaultTokenProviders();
//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(op =>
//{

//});
builder.Services.ConfigureApplicationCookie(op => {
    op.LoginPath = "/Account/Login";
    op.AccessDeniedPath = "/Account/AccessDenied";
});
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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
