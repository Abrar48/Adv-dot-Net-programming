using BLL.Services;
using DAL.EF;
using DAL.Repos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// -------------------------
// DbContext connection
// -------------------------
builder.Services.AddDbContext<CoWorkingDbContext>(opt => {
    opt.UseSqlServer(builder.Configuration.GetConnectionString("CoWorkingDBContext"));
});

// -------------------------
// Repositories
// -------------------------
builder.Services.AddScoped<UsersRepo>();
builder.Services.AddScoped<WorkspacesRepo>();
builder.Services.AddScoped<BookingsRepo>();

// -------------------------
// Services (BLL)
// -------------------------
builder.Services.AddScoped<UsersService>();
builder.Services.AddScoped<WorkspacesService>();
builder.Services.AddScoped<BookingsService>();

// -------------------------
// Session Configuration
// -------------------------
builder.Services.AddDistributedMemoryCache(); // required for session storage

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // session timeout
    options.Cookie.HttpOnly = true; // prevent client-side access
    options.Cookie.IsEssential = true; // required for GDPR consent
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // ensure static files like CSS/JS work

app.UseRouting();

// -------------------------
// Session Middleware
// -------------------------
app.UseSession();

app.UseAuthorization();

// Map static assets (teacher style)
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();