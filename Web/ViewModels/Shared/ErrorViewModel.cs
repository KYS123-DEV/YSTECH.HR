namespace YSTECH.HR.Web.ViewModels.Shared;

public class ErrorViewModel
{
  public string? RequestId { get; set; }
  public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public string ErrorTitle { get; set; } = "시스템 오류가 발생했습니다.";
    public string? ErrorMessage { get; set; }
    public string? ExceptionType { get; set; }
}
