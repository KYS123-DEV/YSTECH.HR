using Microsoft.EntityFrameworkCore;
using YSTECH.HR.Biz.Data;
using YSTECH.HR.Biz.DTOs.Account;
using YSTECH.HR.Biz.Security;
using YSTECH.HR.Biz.Services.Interfaces;

namespace YSTECH.HR.Biz.Services;

public class AccountService : IAccountService
{
  private const short MaxFailCount = 5;

  private readonly AppDbContext _context;

  public AccountService(AppDbContext context)
  {
    _context = context;
  }

  public async Task<LoginResultDto> AuthenticateAsync(
      LoginRequestDto request,
      CancellationToken cancellationToken = default)
  {
    var normalizedUserId = request.UserId?.Trim();
    if (string.IsNullOrWhiteSpace(normalizedUserId) || string.IsNullOrWhiteSpace(request.Password))
    {
      return LoginResultDto.Failure("아이디와 비밀번호를 모두 입력해 주세요.");
    }

    var user = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == normalizedUserId, cancellationToken);

    if (user is null)
    {
      return LoginResultDto.Failure("아이디 또는 비밀번호가 일치하지 않습니다.");
    }

    // 비밀번호 5회 이상 실패 계정 잠금 체크
    if ((user.FailCnt ?? 0) >= MaxFailCount)
    {
      return LoginResultDto.Failure($"로그인 {MaxFailCount}회 실패로 계정이 잠겼습니다. 관리자에게 문의하세요.");
    }

    // 비밀번호 검증 (varbinary 컬럼과 UTF-8 SHA-256 해시 바이트 상수 시간 비교)
    bool isValid = PasswordHasher.Verify(request.Password, user.Password);
    if (!isValid)
    {
      user.FailCnt = (short)((user.FailCnt ?? 0) + 1);
      await _context.SaveChangesAsync(cancellationToken);

      return LoginResultDto.Failure($"아이디 또는 비밀번호가 일치하지 않습니다. (실패 {user.FailCnt}/{MaxFailCount}회)");
    }

    // 로그인 성공: 실패 횟수 초기화 및 로그인 일시 기록 (yyyyMMddHHmmss)
    user.FailCnt = 0;
    user.LoginDt = DateTime.Now.ToString("yyyyMMddHHmmss");
    await _context.SaveChangesAsync(cancellationToken);

    return LoginResultDto.Success(new AuthenticatedUserDto
    {
      UserId = user.UserId,
      UserNm = user.UserNm ?? user.UserId,
      Site = user.Site
    });
  }

  public async Task RecordLogoutAsync(string userId, CancellationToken cancellationToken = default)
  {
    if (string.IsNullOrWhiteSpace(userId))
    {
      return;
    }

    var normalizedUserId = userId.Trim();
    var user = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == normalizedUserId, cancellationToken);

    if (user is null)
    {
      return;
    }

    user.LogoutDt = DateTime.Now.ToString("yyyyMMddHHmmss");
    await _context.SaveChangesAsync(cancellationToken);
  }
}
