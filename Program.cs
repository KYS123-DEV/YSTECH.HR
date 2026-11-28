using YSTECH.HR.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

// appsettings.json에 적힌 외부 설정 파일 경로를 읽어 Configuration에 병합
var secretConfigPath = builder.Configuration["SecretConfigPath"];
if (!string.IsNullOrWhiteSpace(secretConfigPath))
{
  // optional: false -> 파일이 없으면 실행 시 즉시 예외를 띄워 누락 방지
  // reloadOnChange: true -> 파일 수정 시 재시작 없이 변경 감지
  builder.Configuration.AddJsonFile(secretConfigPath, optional: false, reloadOnChange: true);
}

// 서비스 등록 (Web 앞단 / Biz 뒷단)
builder.Services.AddWebMvc();
builder.Services.AddCookieAuthentication();
builder.Services.AddBizPersistence(builder.Configuration);
builder.Services.AddBizServices();

var app = builder.Build();

// HTTP 요청 파이프라인 구성
if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Home/Error");
  app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
