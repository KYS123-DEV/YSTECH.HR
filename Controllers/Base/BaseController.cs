using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using YSTECH.HR.Core;
using YSTECH.HR.Models;

namespace YSTECH.HR.Controllers.Base
{
  public class BaseController : Controller
  {
    protected readonly AppDbContext _context;

    protected BaseController(AppDbContext context)
    {
      _context = context;
    }

    // 스터디용 임시 로그인 사용자 ID (추후 인증 도입 시 여기만 수정)
    protected string CurrentUserId => User.Identity?.Name ?? "ADMIN";
    private const string MenuCacheKey = "YSTECH_HR_MENU_LIST";

    /// <summary>
    /// 상속받은 모든 컨트롤러의 액션이 실행되기 직전에 자동으로 메뉴 목록을 읽음
    /// </summary>
    /// <param name="context"></param>
    /// <param name="next"></param>
    /// <returns></returns>
    public override async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
      // 정렬 순서: 레벨 -> 순번 -> 프로그램ID
      // 자식 컨트롤러 생성자를 건드리지 않고 DI 컨테이너에서 캐시 서비스 획득
      var cache = HttpContext.RequestServices.GetRequiredService<IMemoryCache>();

      // 캐시에 있으면 메모리에서 즉시 반환, 없을 때만 DB 조회 후 30분간 보관
      var menus = await cache.GetOrCreateAsync(MenuCacheKey, async entry =>
      {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

        return await _context.Menus
            .AsNoTracking()
            .OrderBy(m => m.LevelNo)
            .ThenBy(m => m.SeqNo)
            .ThenBy(m => m.PgmId)
            .ToListAsync();
      });

      ViewData["MenuList"] = menus ?? new List<MenuItem>();

      await next();
    }

    // DB에서 메뉴를 수정한 뒤 즉시 반영하고 싶을 때 호출할 헬퍼 메서드
    protected void ClearMenuCache()
    {
      var cache = HttpContext.RequestServices.GetRequiredService<IMemoryCache>();
      cache.Remove(MenuCacheKey);
    }

    // 화면에 공통 알림 메시지 전달용 헬퍼
    protected void SetToastMessage(string message)
    {
      TempData["ToastMessage"] = message;
    }

  }
}
