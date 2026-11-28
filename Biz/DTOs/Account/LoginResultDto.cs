namespace YSTECH.HR.Biz.DTOs.Account;

public class LoginResultDto
{
  public bool Succeeded { get; init; }
  public string? ErrorMessage { get; init; }
  public AuthenticatedUserDto? User { get; init; }

  public static LoginResultDto Success(AuthenticatedUserDto user) => new()
  {
    Succeeded = true,
    User = user
  };

  public static LoginResultDto Failure(string errorMessage) => new()
  {
    Succeeded = false,
    ErrorMessage = errorMessage
  };
}
