using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PhotoGalleryApp.Data;
using PhotoGalleryApp.Models;
using PhotoGalleryApp.Services.ImageProcessing;
using PhotoGalleryApp.Services.Logging;
using PhotoGalleryApp.Services.Storage;
using PhotoGalleryApp.Services.Metrics;
using PhotoGalleryApp.Services.Photos;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null);
    }));

builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
        options.CallbackPath = "/signin-google";
    })
    .AddGitHub(options =>
    {
        options.ClientId = builder.Configuration["Authentication:GitHub:ClientId"]!;
        options.ClientSecret = builder.Configuration["Authentication:GitHub:ClientSecret"]!;
        options.CallbackPath = "/signin-github";

        options.Scope.Add("user:email");
    });


builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddScoped<IImageProcessor, ImageSharpProcessor>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IAppMetrics, AppMetrics>();
builder.Services.AddScoped<IActionLogger, ActionLogger>();

builder.Services.AddScoped<LocalPhotoStorageService>();
builder.Services.AddScoped<CloudPhotoStorageService>();
builder.Services.AddScoped<PhotoStorageFactory>();
builder.Services.AddScoped<IPhotoAuthorizationService, PhotoAuthorizationService>();

builder.Services.AddScoped<IPhotoStorageService>(serviceProvider =>
{
    var factory = serviceProvider.GetRequiredService<PhotoStorageFactory>();

    return factory.Create();
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

if (!app.Environment.IsEnvironment("Testing"))
{
await DbInitializer.SeedAsync(app.Services);
}

app.Run();

public partial class Program { }