using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using YSTECH.HR.Biz.Services.Interfaces;
using YSTECH.HR.Biz.DTOs.Menu;

namespace YSTECH.HR.Web.Controllers.Base;

[Authorize] // 로그인 인증이 필요한 모든 컨트롤러에 적용
public abstract class BaseController : Controller
{
  private readonly IMenuService _menuService;

  protected BaseController(IMenuService menuService)
  {
    _menuService = menuService;
  }

  protected string CurrentUserId => User.Identity?.Name ?? string.Empty;
  protected string CurrentUserName => User.FindFirst("UserNm")?.Value ?? CurrentUserId;

  /// <summary>
  /// 상속받은 모든 컨트롤러의 액션이 실행되기 직전에 캐싱된 메뉴 목록을 자동으로 주입
  /// </summary>
  public override async Task OnActionExecutionAsync(
      ActionExecutingContext context,
      ActionExecutionDelegate next)
  {
        var isErrorAction = string.Equals(context.ActionDescriptor.RouteValues["action"], "Error", StringComparison.OrdinalIgnoreCase);

        if (isErrorAction || User.Identity?.IsAuthenticated != true)
        {
            ViewData["MenuList"] =  Array.Empty<MenuItemDto>();
        }
        else
        {
            ViewData["MenuList"] =  await _menuService.GetMenuListAsync(HttpContext.RequestAborted);
        }

        await next();
  }

  // DB에서 메뉴를 수정한 뒤 즉시 반영하고 싶을 때 호출할 헬퍼 메서드
  protected void ClearMenuCache()
  {
    _menuService.ClearMenuCache();
  }

  // 화면에 공통 알림 메시지 전달용 헬퍼
  protected void SetToastMessage(string message)
  {
    TempData["ToastMessage"] = message;
  }
}