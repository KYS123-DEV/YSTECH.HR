namespace YSTECH.HR.Biz.DTOs.Employee;

public class EmployeeSearchDto
{
  public DateTime? StartDate { get; set; }
  public DateTime? EndDate { get; set; }
  public string? UserId { get; set; }
  public string? UserNm { get; set; }
  public string? Status { get; set; }
  public int Page { get; set; } = 1;
  public int PageSize { get; set; } = 10;
}
