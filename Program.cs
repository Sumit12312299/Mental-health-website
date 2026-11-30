using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MindCare.Data;
using MindCare.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddDbContext<MindCareDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MindCareDb")
        ?? "Data Source=mindcare.db"));
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "MindCare.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MindCareDbContext>();
    await db.Database.EnsureCreatedAsync();

    // Additive schema upgrade for users who already have an EnsureCreated database.
    // Existing accounts, reports and assessment history are preserved.
    await db.Database.ExecuteSqlRawAsync("""
        CREATE TABLE IF NOT EXISTS "MoodEntries" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_MoodEntries" PRIMARY KEY AUTOINCREMENT,
            "UserId" INTEGER NOT NULL,
            "Mood" TEXT NOT NULL,
            "Note" TEXT NULL,
            "MoodDateUtc" TEXT NOT NULL,
            "CreatedUtc" TEXT NOT NULL,
            CONSTRAINT "FK_MoodEntries_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
        );
        CREATE UNIQUE INDEX IF NOT EXISTS "IX_MoodEntries_UserId_MoodDateUtc" ON "MoodEntries" ("UserId", "MoodDateUtc");
        CREATE TABLE IF NOT EXISTS "JournalEntries" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_JournalEntries" PRIMARY KEY AUTOINCREMENT,
            "UserId" INTEGER NOT NULL,
            "Title" TEXT NOT NULL,
            "Content" TEXT NOT NULL,
            "CreatedUtc" TEXT NOT NULL,
            "UpdatedUtc" TEXT NOT NULL,
            CONSTRAINT "FK_JournalEntries_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
        );
        CREATE INDEX IF NOT EXISTS "IX_JournalEntries_UserId_UpdatedUtc" ON "JournalEntries" ("UserId", "UpdatedUtc");
        """);

    // Optional first-admin bootstrap. Set these environment variables before first run.
    var adminEmail = Environment.GetEnvironmentVariable("MINDCARE_ADMIN_EMAIL");
    var adminPassword = Environment.GetEnvironmentVariable("MINDCARE_ADMIN_PASSWORD");

    if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
    {
        var normalized = adminEmail.Trim().ToUpperInvariant();
        var admin = await db.Users.SingleOrDefaultAsync(u => u.NormalizedEmail == normalized);
        if (admin is null)
        {
            admin = new AppUser
            {
                FullName = "MindCare Administrator",
                Email = adminEmail.Trim(),
                NormalizedEmail = normalized,
                IsAdmin = true
            };
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>();
            admin.PasswordHash = hasher.HashPassword(admin, adminPassword);
            db.Users.Add(admin);
            await db.SaveChangesAsync();
        }
        else if (!admin.IsAdmin)
        {
            admin.IsAdmin = true;
            await db.SaveChangesAsync();
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
