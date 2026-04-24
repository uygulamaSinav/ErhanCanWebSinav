using Microsoft.EntityFrameworkCore;
using ErhanCan376Sınav.Data;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args); // Create değil, CreateBuilder olmalı!

// Servisleri ekle (builder.Services üzerinden)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", config => {
        config.LoginPath = "/Account/Login";
    });

builder.Services.AddControllersWithViews();

var app = builder.Build(); // Hata buradaydı, builder üzerinden Build() çağrılır.
// HTTP request pipeline ayarları
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // wwwroot içindeki resimlere erişim için şart!

app.UseRouting();

// 3. Önce Kimlik Doğrulama, Sonra Yetkilendirme
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();