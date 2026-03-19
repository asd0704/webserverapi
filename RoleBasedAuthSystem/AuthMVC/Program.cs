using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Add services
builder.Services.AddControllersWithViews();

// 🔹 FIX: HttpClient (MUST be before build)
builder.Services.AddHttpClient();

// 🔹 FIX: Session support
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// 🔹 Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🔹 FIX: Enable session
app.UseSession();

app.UseAuthorization();

// 🔹 Routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();