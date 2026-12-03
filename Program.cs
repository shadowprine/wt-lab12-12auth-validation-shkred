using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using WtLab12Music.Razor.Data;
using WtLab12Music.Razor.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(options => DatabaseConfiguration.Configure(options, builder.Configuration));
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.Name = ".MusicLibrary.WT12.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});
var app = builder.Build();
if (Environment.GetEnvironmentVariable("WT12_SCHEMA_STAGE") == "baseline")
    throw new InvalidOperationException("Baseline is only for generating migrations.");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Database.GetMigrations().Any())
        throw new InvalidOperationException("Generate WT-12 migrations first.");
    await db.Database.ExecuteSqlRawAsync("CREATE SCHEMA IF NOT EXISTS wt12");
    await db.Database.MigrateAsync();
    // Local demo credentials only; production password comes from environment.
    var password = app.Configuration["WT12_DEMO_PASSWORD"];
    if (string.IsNullOrEmpty(password) && app.Environment.IsDevelopment()) password = "1234";
    if (!string.IsNullOrEmpty(password) && !await db.Users.AnyAsync(u => u.Login == "student"))
    {
        var user = new User { Login = "student" };
        user.Password = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>().HashPassword(user, password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }
}
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Error");
app.UseStatusCodePagesWithReExecute("/Error", "?statusCode={0}");
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapRazorPages();
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
var host = builder.Configuration["WT12_BIND_HOST"] ?? "0.0.0.0";
app.Run($"http://{host}:{port}");
