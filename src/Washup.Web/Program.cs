using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Authentication.Cookies;
using Washup.Web.Data;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Persistent deployment storage
var persistentPath =
    builder.Configuration["Deployment:PersistentPath"];

if (!string.IsNullOrWhiteSpace(persistentPath))
{
    Directory.CreateDirectory(persistentPath);

    var keyPath = Path.Combine(persistentPath, "keys");

    Directory.CreateDirectory(keyPath);

    builder.Services.AddDataProtection()
        .SetApplicationName("WASHUP")
        .PersistKeysToFileSystem(new DirectoryInfo(keyPath));
}

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    var proxy = builder.Configuration["Deployment:TrustedProxy"];

    if (System.Net.IPAddress.TryParse(proxy, out var address))
    {
        options.KnownProxies.Add(address);
    }
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.Name = "Washup.Cart";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
});
builder.Services.AddScoped<Washup.Web.Services.VoucherService>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "Washup.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<Washup.Web.Services.MultiShopCheckoutService>();

var app = builder.Build();

app.UseForwardedHeaders();

// Deployment database initialization
if (app.Configuration.GetValue<bool>("Deployment:ApplyMigrations"))
{
    using var deploymentScope = app.Services.CreateScope();

    var deploymentDb = deploymentScope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await deploymentDb.Database.MigrateAsync();

    app.Logger.LogInformation(
        "WASHUP database migrations applied successfully.");
}

if (app.Environment.IsDevelopment() &&
    args.Contains("--seed-demo"))
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await db.Database.MigrateAsync();
    await SeedData.InitializeAsync(db, Path.Combine(app.Environment.ContentRootPath, "Data", "DemoCatalog.json"));
}

// Controlled deployment seed
if (app.Configuration.GetValue<bool>("Deployment:SeedDemo"))
{
    var rolePasswords = new[] { "ADMIN", "SELLER", "CUSTOMER" }
        .Select(role => Environment.GetEnvironmentVariable(
            "WASHUP_" + role + "_PASSWORD"))
        .ToArray();

    if (rolePasswords.Any(p =>
            string.IsNullOrWhiteSpace(p) ||
            p.Length < 16 ||
            p == "WashupDemo@2026") ||
        rolePasswords.Distinct().Count() != 3)
    {
        throw new InvalidOperationException(
            "Separate strong passwords are required for demo roles.");
    }

    using var seedScope = app.Services.CreateScope();

    var seedDb = seedScope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await seedDb.Database.MigrateAsync();

    if (await seedDb.Users.AnyAsync())
    {
        throw new InvalidOperationException(
            "Deployment seed requires a fresh database. Disable SeedDemo.");
    }

    await SeedData.InitializeAsync(seedDb);

    app.Logger.LogInformation(
        "WASHUP deployment seed completed.");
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
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/index.html", () => Results.Redirect("/"));

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


if (app.Environment.IsDevelopment() &&
    args.Contains("--seed-review-tests"))
{
    using var testScope = app.Services.CreateScope();

    var testDb = testScope.ServiceProvider
        .GetRequiredService<Washup.Web.Data.ApplicationDbContext>();

    await Washup.Web.Data.ReviewTestData
        .InitializeAsync(testDb);
}

app.Run();
