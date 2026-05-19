using Microsoft.EntityFrameworkCore;
using Pluralsight_ASPdotNET_2_SampleEmpty.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IPieRepository, PieRepository>();

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<BethanysPieShopDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration["ConnectionStrings:BethanysPieShopDbContextConnection"]);
});

var app = builder.Build();

app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.MapDefaultControllerRoute();

app.Run();

/*
 * How to find Package Manager Console:
 * - In Visual Studio, go to the "Tools" menu.
 * - Select "NuGet Package Manager" from the dropdown.
 * - Click on "Package Manager Console" to open the console window at the bottom of Visual Studio.
 * 
 Package Manager Console Commands:

    Add-Migration InitialMigration
 
 */
