namespace YSTECH.HR.Biz.DTOs.Employee;

public class EmployeeListItemDto
{
  public string UserId { get; init; } = string.Empty;
  public string? UserNm { get; init; }
  public string Site { get; init; } = string.Empty;
  public string? CompanyNm { get; init; }
  public string? EmpNo { get; init; }
  public DateTime? EntryDt { get; init; }
  public string? Status { get; init; }
}
