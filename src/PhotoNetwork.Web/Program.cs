using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhotoNetwork.Data;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Data.Seeding;
using PhotoNetwork.Services.Albums;
using PhotoNetwork.Services.Comments;
using PhotoNetwork.Services.Follows;
using PhotoNetwork.Services.Photos;
using PhotoNetwork.Services.Profiles;
using PhotoNetwork.Services.Seeding;
using PhotoNetwork.Services.Storage;

var builder = WebApplication.CreateBuilder(args);

// Низът за връзка е в User Secrets, не в appsettings.json.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Home/Error";
});

// Снимките се пазят извън wwwroot, за да не се достъпват директно по URL.
var storageProvider = builder.Configuration["FileStorage:Provider"] ?? "Local";

if (storageProvider == "Memory")
{
    builder.Services.AddSingleton<IFileStorage, InMemoryFileStorage>();
}
else
{
    builder.Services.AddSingleton<IFileStorage>(
        new LocalFileStorage(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "uploads")));
}

// Услугите с бизнес логиката. Scoped - по една на заявка, като DbContext.
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IPhotoService, PhotoService>();
builder.Services.AddScoped<IAlbumService, AlbumService>();
builder.Services.AddScoped<IFollowService, FollowService>();
builder.Services.AddScoped<ICommentService, CommentService>();

// Всяка POST заявка се проверява за anti-forgery token (защита от CSRF).
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

var app = builder.Build();

// Прилага миграциите и създава ролите и демо потребителите.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    await services.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();

    var demoPassword = app.Configuration["Seed:DemoPassword"];

    await DbSeeder.SeedAsync(
        services.GetRequiredService<RoleManager<IdentityRole>>(),
        services.GetRequiredService<UserManager<ApplicationUser>>(),
        demoPassword);

    if (!string.IsNullOrWhiteSpace(demoPassword))
    {
        await DemoContentSeeder.SeedAsync(
            services.GetRequiredService<ApplicationDbContext>(),
            services.GetRequiredService<IFileStorage>());
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Status", "?code={0}");

app.UseHttpsRedirection();

// Основни защитни заглавки за всеки отговор:
// браузърът не гадае типа на файла и сайтът не може да се вгради в чужда страница.
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
