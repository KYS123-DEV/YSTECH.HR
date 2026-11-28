namespace YSTECH.HR.Biz.DTOs.Common;

public class ServiceResult
{
  public bool Succeeded { get; init; }
  public string? ErrorMessage { get; init; }

  public static ServiceResult Ok() => new() { Succeeded = true };
  public static ServiceResult Fail(string errorMessage) => new() { Succeeded = false, ErrorMessage = errorMessage };
}
