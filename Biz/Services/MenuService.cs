using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using YSTECH.HR.Biz.Data;
using YSTECH.HR.Biz.DTOs.Menu;
using YSTECH.HR.Biz.Services.Interfaces;

namespace YSTECH.HR.Biz.Services;

public class MenuService : IMenuService
{
  private const string MenuCacheKey = "YSTECH_HR_MENU_LIST";
  private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

  private readonly AppDbContext _context;
  private readonly IMemoryCache _cache;

  public MenuService(AppDbContext context, IMemoryCache cache)
  {
    _context = context;
    _cache = cache;
  }

  public async Task<IReadOnlyList<MenuItemDto>> GetMenuListAsync(CancellationToken cancellationToken = default)
  {
    var menus = await _cache.GetOrCreateAsync<IReadOnlyList<MenuItemDto>>(MenuCacheKey, async entry =>
    {
      entry.AbsoluteExpirationRelativeToNow = CacheDuration;

      return await _context.Menus
          .AsNoTracking()
          .OrderBy(m => m.LevelNo)
          .ThenBy(m => m.SeqNo)
          .ThenBy(m => m.PgmId)
          .Select(m => new MenuItemDto
          {
            PgmId = m.PgmId,
            SysKind = m.SysKind,
            PgmNm = m.PgmNm,
            PgmDesc = m.PgmDesc,
            ParentId = m.ParentId,
            PgmKind = m.PgmKind,
            LevelNo = m.LevelNo,
            SeqNo = m.SeqNo,
            Url = m.Url
          })
          .ToListAsync(cancellationToken);
    });

    return menus ?? Array.Empty<MenuItemDto>();
  }

  public void ClearMenuCache()
  {
    _cache.Remove(MenuCacheKey);
  }
}
