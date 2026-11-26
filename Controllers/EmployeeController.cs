using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YSTECH.HR.Controllers.Base;
using YSTECH.HR.Core;
using YSTECH.HR.Models;

namespace YSTECH.HR.Controllers
{
  public class EmployeeController : BaseController
  {
    public EmployeeController(AppDbContext context) : base(context) { }

    public async Task<IActionResult> Index()
    {
      var list = await _context.Employees.AsNoTracking().ToListAsync();
      return View(list);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Employee model)
    {
      model.EntryDt = DateTime.Now;
      model.EntryId = CurrentUserId; // BaseController에서 상속받은 속성 사용

      _context.Employees.Add(model);
      await _context.SaveChangesAsync();

      SetToastMessage("사원이 등록되었습니다.");
      return RedirectToAction(nameof(Index));
    }
  }
}
