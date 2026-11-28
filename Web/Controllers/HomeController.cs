using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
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

  [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
  public IActionResult Error()
  {
    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
  }
}
