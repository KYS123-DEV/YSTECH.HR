using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using YSTECH.HR.Biz.Data;
using YSTECH.HR.Biz.Services;
using YSTECH.HR.Biz.Services.Interfaces;

namespace YSTECH.HR.Web.Extensions;

/// <summary>
/// Program.cs DI 등록 구성을 Web(앞단) / Biz(뒷단) 역할별로 분리한 확장 메서드
/// </summary>
public static class ServiceCollectionExtensions
{
  public static IServiceCollection AddWebMvc(this IServiceCollection services)
  {
    services.AddControllersWithViews()
        .AddRazorOptions(options =>
        {
          // Web/Views 폴더 구조에 맞춘 Razor 뷰 탐색 경로 등록
          options.ViewLocationFormats.Clear();
          options.ViewLocationFormats.Add("/Web/Views/{1}/{0}.cshtml");
          options.ViewLocationFormats.Add("/Web/Views/Shared/{0}.cshtml");
        });

    return services;
  }

  public static IServiceCollection AddCookieAuthentication(this IServiceCollection services)
  {
    services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
          options.LoginPath = "/Account/Login";
          options.LogoutPath = "/Account/Logout";
          options.ExpireTimeSpan = TimeSpan.FromHours(8);
          options.SlidingExpiration = true;
          options.Cookie.HttpOnly = true;
          options.Cookie.Name = "YSTECH_HR_AUTH";
        });

    return services;
  }

  public static IServiceCollection AddBizPersistence(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddHttpContextAccessor();
    services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

    return services;
  }

  public static IServiceCollection AddBizServices(this IServiceCollection services)
  {
    services.AddMemoryCache();

    services.AddScoped<IMenuService, MenuService>();
    services.AddScoped<IAccountService, AccountService>();
    services.AddScoped<IEmployeeService, EmployeeService>();

    return services;
  }
}
