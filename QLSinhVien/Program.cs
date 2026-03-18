using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Models;

var builder = WebApplication.CreateBuilder(args);

// ================= SERVICES =================
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddDefaultTokenProviders()
    .AddDefaultUI()
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// ================= MIDDLEWARE =================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();

// 🔥 QUAN TRỌNG: ĐÚNG THỨ TỰ
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages(); // Identity dùng cái này

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=SinhViens}/{action=Index}/{id?}");

app.Run();