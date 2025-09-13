using Microsoft.EntityFrameworkCore;
using QuanLyLuong.Data;   // chứa ApplicationDbContext
using QuanLyLuong.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QuanLyLuong")));
builder.Services.AddDbContext<QuanLyLuongContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QuanLyLuong")));
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
//app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();