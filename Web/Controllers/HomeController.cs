using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using YSTECH.HR.Biz.Services.Interfaces;
using YSTECH.HR.Web.Controllers.Base;
using YSTECH.HR.Web.ViewModels.Shared;

namespace YSTECH.HR.Web.Controllers;

public class HomeController : BaseController
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger, IMenuService menuService)
        : base(menuService)
    {
        _logger = logger;
    }

    [HttpGet("/")]
    public IActionResult Root()
    {
        return Redirect("/Home");
    }

    [HttpGet("/Home")]
    public IActionResult Index()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0,  Location = ResponseCacheLocation.None,  NoStore = true)]
    public IActionResult Error()
    {
        var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        var ex = feature?.Error;
        var rootEx = ex?.GetBaseException(); // 실제 근본 원인 예외

        if (ex is not null)
        {
            _logger.LogError(ex, "처리되지 않은 예외 발생 - Path: {Path}", feature?.Path);
        }

        var model = new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            ExceptionType = rootEx?.GetType().Name
        };

        if (rootEx is SqlException sqlEx)
        {
            model.ErrorTitle = "데이터베이스 서버에 연결할 수 없습니다.";
            model.ErrorMessage = $"SQL 오류(#{sqlEx.Number}): {sqlEx.Message}";
        }
        else if (rootEx is not null)
        {
            model.ErrorTitle = "요청 처리 중 오류가 발생했습니다.";
            model.ErrorMessage = rootEx.Message;
        }

        return View(model);
    }
}
