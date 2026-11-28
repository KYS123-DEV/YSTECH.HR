namespace YSTECH.HR.Web.ViewModels.Account;

public class LoginViewModel
{
  public string? UserId { get; set; }
  public string? Password { get; set; }
  public bool RememberMe { get; set; }
  public string? ReturnUrl { get; set; }
  public string? ErrorMessage { get; set; }
}
