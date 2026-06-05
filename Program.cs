using JordanInsider.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using JordanInsider.Services;

var builder = WebApplication.CreateBuilder(args);

// قراءة المفاتيح من Environment Variables (Azure) أولاً
var googleClientId = Environment.GetEnvironmentVariable("Google__ClientId") 
                     ?? builder.Configuration["Authentication:Google:ClientId"];

var googleClientSecret = Environment.GetEnvironmentVariable("Google__ClientSecret") 
                         ?? builder.Configuration["Authentication:Google:ClientSecret"];

// MVC
builder.Services.AddControllersWithViews();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// HTTP Client & Services
builder.Services.AddHttpClient();
builder.Services.AddScoped<JordanInsider.Services.GeminiChatService>();
builder.Services.AddHttpContextAccessor();

// Authentication (Cookie + Google)
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
})
.AddGoogle("Google", options =>
{
    options.ClientId = googleClientId ?? throw new Exception("Google Client ID not found");
    options.ClientSecret = googleClientSecret ?? throw new Exception("Google Client Secret not found");
});

// Authorization
builder.Services.AddAuthorization();

// Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Custom Services
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<CommentModerationService>();
builder.Services.AddScoped<DestinationRankingService>();
builder.Services.AddScoped<StripeCheckoutService>();  // ✅ هذا يبقى لأنها خدمتك الخاصة

var app = builder.Build();

// Error Handling (Production)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Static Files with MP4 support
var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".mp4"] = "video/mp4";

app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = provider
});

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();