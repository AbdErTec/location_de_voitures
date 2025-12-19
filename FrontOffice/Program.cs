using location_de_voiture_.net.FrontOffice.DataAccess;
using location_de_voiture_.net.FrontOffice.Services;
using location_de_voiture_client_.net.FrontOffice.Services;

var builder = WebApplication.CreateBuilder(args);

// --- 1. REGISTER SERVICES (Ingredients) ---
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Auth and Database
builder.Services.AddSingleton<DbConnection>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<VehiculeService>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<UserService>();

// Session and Accessors (MUST be before Build)
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// --- 2. BUILD THE APP (The Boundary) ---
var app = builder.Build(); 

// --- 3. CONFIGURE MIDDLEWARE (Cooking) ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// UseSession must be here
app.UseSession(); 

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();