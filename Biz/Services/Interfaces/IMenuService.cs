using YSTECH.HR.Biz.DTOs.Menu;

namespace YSTECH.HR.Biz.Services.Interfaces;

public interface IMenuService
{
  Task<IReadOnlyList<MenuItemDto>> GetMenuListAsync(CancellationToken cancellationToken = default);
  void ClearMenuCache();
}
