using YSTECH.HR.Biz.DTOs.Account;

namespace YSTECH.HR.Biz.Services.Interfaces;

public interface IAccountService
{
  Task<LoginResultDto> AuthenticateAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
  Task RecordLogoutAsync(string userId, CancellationToken cancellationToken = default);
}
