using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Veritabanı bağlantısı (Database First ile üretilen DbContext)
builder.Services.AddDbContext<BlogDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BlogDb")));

// Cookie tabanlı kimlik doğrulama (Authentication)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";               // Giriş yapmamış kullanıcı buraya yönlenir
        options.AccessDeniedPath = "/Account/AccessDenied"; // Yetkisi olmayan kullanıcı buraya yönlenir
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;

        // AJAX isteklerinde HTML sayfasına yönlendirmek yerine 401 / 403 durum kodu dönülür,
        // böylece JavaScript tarafı duruma göre davranabilir.
        options.Events.OnRedirectToLogin = context =>
        {
            if (IsAjaxRequest(context.Request))
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            else
                context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            if (IsAjaxRequest(context.Request))
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
            else
                context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 404 gibi durum kodlarında boş sayfa yerine anlaşılır bir sayfa göster
app.UseStatusCodePagesWithReExecute("/Home/StatusCodePage", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();   // 1) Kimsin? (kimlik doğrulama)
app.UseAuthorization();    // 2) Buna yetkin var mı? (yetkilendirme)

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// jQuery, AJAX isteklerine "X-Requested-With: XMLHttpRequest" başlığını otomatik ekler
static bool IsAjaxRequest(HttpRequest request) =>
    request.Headers["X-Requested-With"] == "XMLHttpRequest";
