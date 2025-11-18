using MeineMensa.DataAccess.Data;
using MeineMensa.DataAccess.Implementation;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Utilities;
using MeineMensa.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix);

builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.Configure<StripeData>(builder.Configuration.GetSection("stripe"));

builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));


// Identity mit Rollen
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddSingleton<IEmailSender, EmailSender>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<TopUpService>();
builder.Services.AddScoped<PaymentService>();


builder.Services.AddScoped<OrderService>();

builder.Services.AddScoped<MitarbeiterOrderService>();

builder.Services.AddScoped<GuardianReportService>();

builder.Services.Configure<RequestLocalizationOptions>(option =>
{
    var supportedCultures = new[]
    {
        new CultureInfo("en-US"),
        new CultureInfo("de-DE"),
        new CultureInfo("ar-SA")
    };

    option.DefaultRequestCulture = new RequestCulture("en-US");
    option.SupportedUICultures = supportedCultures;
    option.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider());
});

var app = builder.Build();

var locOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;
app.UseRequestLocalization(locOptions);

// ===== Apply Migrations and Seed Roles/Admin =====
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    //  Get ApplicationDbContext and apply migrations
    var context = services.GetRequiredService<ApplicationDbContext>();
    await context.Database.MigrateAsync();

    //  Get IUnitOfWork from DI container
    var unitOfWork = services.GetRequiredService<IUnitOfWork>();

    // Call SeedData
    await SeedData.InitializeAsync(services, unitOfWork);
}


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

StripeConfiguration.ApiKey = builder.Configuration.GetSection("stripe:SecretKey").Get<string>();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();



app.MapGet("/Register", context =>
{
    context.Response.Redirect("/Identity/Account/Register");
    return Task.CompletedTask;
});

app.MapGet("/Login", context =>
{
    context.Response.Redirect("/Identity/Account/Login");
    return Task.CompletedTask;
});

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


//app.MapControllerRoute(
//    name: "Home",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

