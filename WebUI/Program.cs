using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Net.Http.Headers;
using WebUI.TokenServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ITokenServices, TokenService>();

// Add services to the container.
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("ClientOYS", cfg => {
    var tokenService=builder.Services.BuildServiceProvider().GetRequiredService<ITokenServices>();
    var token = tokenService.GetUserToken;   
    cfg.BaseAddress = new Uri("https://localhost:7228/api/");
    if(token != null)
    {
        cfg.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenService.GetUserToken);
    }
    
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddCookie("Bearer",opt => {
    opt.LoginPath = "/Home/Index";
    opt.LogoutPath = "/Home/Logout";
    opt.AccessDeniedPath = "/ErrorPage/AccessDenied501";
    opt.Cookie.SameSite=SameSiteMode.Strict;
    opt.Cookie.HttpOnly = true;
    opt.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    opt.Cookie.Name = "OkulYonetimSistemiJwt";
});
var app = builder.Build();

// Configure the HTTP request pipeline.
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
app.UseStatusCodePagesWithReExecute("/ErrorPage/NotFound404");

app.MapControllerRoute(
  name: "areas",
  pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
