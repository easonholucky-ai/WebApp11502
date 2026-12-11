using Microsoft.EntityFrameworkCore;
using MyModelDBFirst.Models;


var builder = WebApplication.CreateBuilder(args);

//建立資料庫連線的服務
//var connectionString = builder.Configuration.GetConnectionString("dbStudentsContext") ?? throw new InvalidOperationException("Connection string 'dbStudentsContext' not found.");
//builder.Services.AddDbContext<dbStudentsContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddDbContext<dbStudentsContext>();  //建立資料庫連線的服務

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
