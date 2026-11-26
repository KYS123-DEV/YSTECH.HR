using YSTECH.HR.Core;
using Microsoft.EntityFrameworkCore;

namespace YSTECH.HR
{
  public class Program
  {
    public static void Main(string[] args)
    {
      var builder = WebApplication.CreateBuilder(args);

      // appsettings.json에 적힌 외부 설정 파일 경로를 읽어 Configuration에 병합
      var secretConfigPath = builder.Configuration["SecretConfigPath"];
      if (!string.IsNullOrWhiteSpace(secretConfigPath))
      {
        // optional: false -> 파일이 없으면 실행 시 즉시 예외를 띄워 누락 방지
        // reloadOnChange: true -> 파일 수정 시 재시작 없이 변경 감지
        builder.Configuration.AddJsonFile(secretConfigPath, optional: false, reloadOnChange: true);
      }

      builder.Services.AddControllersWithViews();  // Add services to the container.
      builder.Services.AddMemoryCache();           // 메모리 캐시 서비스 등록

      // EF Core - SQL Server 연결 등록
      builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

      var app = builder.Build();

      // Configure the HTTP request pipeline.
      if (!app.Environment.IsDevelopment())
      {
        app.UseExceptionHandler("/Home/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
      }

      app.UseHttpsRedirection();
      app.UseRouting();

      app.UseAuthorization();

      app.MapStaticAssets();
      app.MapControllerRoute(
          name: "default",
          pattern: "{controller=Home}/{action=Index}/{id?}")
          .WithStaticAssets();

      app.Run();
    }
  }
}
