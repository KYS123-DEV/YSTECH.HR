using YSTECH.HR.Biz.DTOs.Employee;

namespace YSTECH.HR.Web.ViewModels.Employee;

public class EmployeeIndexViewModel
{
  public EmployeeSearchDto Search { get; init; } = new();
  public IReadOnlyList<EmployeeListItemDto> Items { get; init; } = Array.Empty<EmployeeListItemDto>();
  public int TotalCount { get; init; }
  public int Page { get; init; } = 1;
  public int PageSize { get; init; } = 10;
  public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
  public int StartRowNumber => TotalCount == 0 ? 0 : ((Page - 1) * PageSize) + 1;
}
