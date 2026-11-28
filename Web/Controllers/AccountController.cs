using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using YSTECH.HR.Biz.DTOs.Account;
using YSTECH.HR.Biz.Services.Interfaces;
using YSTECH.HR.Web.ViewModels.Account;

namespace YSTECH.HR.Web.Controllers;

public class AccountController : Controller
{
  private readonly IAccountService _accountService;

  public AccountController(IAccountService accountService)
  {
    _accountService = accountService;
  }

  [HttpGet]
  public IActionResult Login(string? returnUrl = null)
  {
    // 이미 로그인되어 있으면 바로 업무 화면(/Home)으로 이동
    if (User.Identity?.IsAuthenticated == true)
    {
      return Redirect("/Home");
    }

    return View(new LoginViewModel { ReturnUrl = returnUrl });
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
  {
    var authResult = await _accountService.AuthenticateAsync(
        new LoginRequestDto
        {
          UserId = model.UserId,
          Password = model.Password
        },
        cancellationToken);

    if (!authResult.Succeeded || authResult.User is null)
    {
      model.ErrorMessage = authResult.ErrorMessage;
      model.Password = null;
      return View(model);
    }

    // 인증 쿠키에 담을 사용자 정보(Claim) 구성
    var claims = new List<Claim>
    {
      new(ClaimTypes.Name, authResult.User.UserId),
      new("UserNm", authResult.User.UserNm),
      new("Site", authResult.User.Site)
    };

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var principal = new ClaimsPrincipal(identity);
    var authProperties = new AuthenticationProperties
    {
      IsPersistent = model.RememberMe
    };

    // 암호화된 인증 쿠키 발급
    await HttpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal,
        authProperties);

    return Redirect("/Home");
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Logout(CancellationToken cancellationToken)
  {
    var userId = User.Identity?.Name;
    if (!string.IsNullOrEmpty(userId))
    {
      await _accountService.RecordLogoutAsync(userId, cancellationToken);
    }

    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return RedirectToAction(nameof(Login));
  }
}
