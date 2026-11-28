using Microsoft.AspNetCore.Mvc;
using YSTECH.HR.Biz.DTOs.Employee;
using YSTECH.HR.Biz.Services.Interfaces;
using YSTECH.HR.Web.Controllers.Base;
using YSTECH.HR.Web.ViewModels.Employee;

namespace YSTECH.HR.Web.Controllers;

public class EmployeeController : BaseController
{
  private readonly IEmployeeService _employeeService;

  public EmployeeController(IEmployeeService employeeService, IMenuService menuService)
      : base(menuService)
  {
    _employeeService = employeeService;
  }

  [HttpGet]
  public async Task<IActionResult> Index(
      [FromQuery] EmployeeSearchDto search,
      CancellationToken cancellationToken)
  {
    var pagedResult = await _employeeService.GetEmployeesAsync(search, cancellationToken);

    var viewModel = new EmployeeIndexViewModel
    {
      Search = search,
      Items = pagedResult.Items,
      TotalCount = pagedResult.TotalCount,
      Page = pagedResult.Page,
      PageSize = pagedResult.PageSize
    };

    return View(viewModel);
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Create(
      EmployeeCreateDto dto,
      CancellationToken cancellationToken)
  {
    if (!ModelState.IsValid)
    {
      SetToastMessage("입력 값을 확인해 주세요.");
      return RedirectToAction(nameof(Index));
    }

    var result = await _employeeService.CreateEmployeeAsync(dto, cancellationToken);
    if (!result.Succeeded)
    {
      SetToastMessage(result.ErrorMessage ?? "사원 등록에 실패했습니다.");
      return RedirectToAction(nameof(Index));
    }

    SetToastMessage("사원이 등록되었습니다.");
    return RedirectToAction(nameof(Index));
  }
}
