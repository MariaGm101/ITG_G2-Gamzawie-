using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using cafe_Shop_project.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using cafe_Shop_project.Models;
using cafe_Shop_project.Models.ViewModels.AdminSettings;
using Microsoft.AspNetCore.Authentication.Facebook;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("SQLServerCafeConnection") ?? throw new InvalidOperationException("Connection string 'SQLServerCafeConnection' not found.");
builder.Services.AddDbContext<CafeDBContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<User, IdentityRole>(
                options =>
                {
                    //Password settings
                    options.Password.RequireDigit = true;
                    options.Password.RequiredLength = 8;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequiredUniqueChars = 1;
                    // Lockout settings
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3); // Lockout duration
                    options.Lockout.MaxFailedAccessAttempts = 7; // Number of failed attempts allowed
                    options.Lockout.AllowedForNewUsers = true; // Lockout new users
                })
                    .AddEntityFrameworkStores<CafeDBContext>()
                    .AddDefaultTokenProviders();

// Configure token lifespan
builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
    // Set token lifespan to 2 hours
    options.TokenLifespan = TimeSpan.FromHours(2);
});

builder.Services.AddTransient<ISenderEmail, EmailSender>();
builder.Services.AddAuthentication()

.AddGoogle(options =>
{
    options.ClientId = "554677717402-m7hj50fntps6i1vnf84c009qkmb0sjav.apps.googleusercontent.com";
    options.ClientSecret = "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";
})
.AddFacebook(facebookOptions =>
 {
     facebookOptions.ClientId = "450166157386947";
     facebookOptions.ClientSecret = "149b98e345573b3ce419194ac2be229b";
 });

builder.Services.ConfigureApplicationCookie(op => {
    op.LoginPath = "/Account/Login";
    op.AccessDeniedPath = "/Account/AccessDenied";
    op.Cookie.Name = "Cafe_website_project";
    op.Cookie.HttpOnly = true;
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("DeleteRolePolicy",
        policy => policy.RequireClaim("Delete Role"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseStatusCodePagesWithReExecute("/Error/{0}");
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
