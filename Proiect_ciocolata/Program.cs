using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Proiect_ciocolata.Data;
using Proiect_ciocolata.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<Proiect_ciocolataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Proiect_ciocolataContext") ?? throw new InvalidOperationException("Connection string 'Proiect_ciocolataContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<IAmountPredictionService, AmountPredictionService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope()) 
{ 
    var services = scope.ServiceProvider; 
    DbInitializer.Initialize(services);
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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
