using System.ComponentModel.DataAnnotations;

namespace YSTECH.HR.Biz.DTOs.Employee;

public class EmployeeCreateDto
{
  [Required(ErrorMessage = "사용자 ID는 필수입니다.")]
  [MaxLength(20)]
  public string UserId { get; set; } = string.Empty;

  [MaxLength(30)]
  public string? UserNm { get; set; }

  [Required]
  [MaxLength(1)]
  public string Site { get; set; } = "1";

  [MaxLength(5)]
  public string? Status { get; set; } = "Y";

  [MaxLength(11)]
  public string? EmpNo { get; set; }

  public string? Password { get; set; }
}
