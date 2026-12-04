using Microsoft.EntityFrameworkCore;
using YSTECH.HR.Biz.Data;
using YSTECH.HR.Biz.DTOs.Common;
using YSTECH.HR.Biz.DTOs.Employee;
using YSTECH.HR.Biz.Models;
using YSTECH.HR.Biz.Security;
using YSTECH.HR.Biz.Services.Interfaces;

namespace YSTECH.HR.Biz.Services;

public class EmployeeService : IEmployeeService
{
  private const int DefaultPageSize = 10;
  private const int MaxPageSize = 100;

  private readonly AppDbContext _context;

  public EmployeeService(AppDbContext context)
  {
    _context = context;
  }

  public async Task<PagedResultDto<EmployeeListItemDto>> GetEmployeesAsync(
      EmployeeSearchDto search,
      CancellationToken cancellationToken = default)
  {
    var page = Math.Max(1, search.Page);
    var pageSize = search.PageSize is > 0 and <= MaxPageSize
        ? search.PageSize
        : DefaultPageSize;

    var query = _context.Employees.AsNoTracking();

    if (search.StartDate.HasValue)
    {
      var startDate = search.StartDate.Value.Date;
      query = query.Where(e => e.EntryDt >= startDate);
    }

    if (search.EndDate.HasValue)
    {
      var endExclusive = search.EndDate.Value.Date.AddDays(1);
      query = query.Where(e => e.EntryDt < endExclusive);
    }

    if (!string.IsNullOrWhiteSpace(search.UserId))
    {
      var userIdKeyword = search.UserId.Trim();
      query = query.Where(e => e.UserId.Contains(userIdKeyword));
    }

    if (!string.IsNullOrWhiteSpace(search.UserNm))
    {
      var userNmKeyword = search.UserNm.Trim();
      query = query.Where(e => e.UserNm != null && e.UserNm.Contains(userNmKeyword));
    }

    if (!string.IsNullOrWhiteSpace(search.Status))
    {
      var status = search.Status.Trim();
      query = query.Where(e => e.Status == status);
    }

    var joinedQuery =
        from e in query
        join c in _context.Companies.AsNoTracking()
            on e.Site equals c.Site
        select new
        {
          Employee = e,
          c.CompanyNm
        };

    var totalCount = await joinedQuery.CountAsync(cancellationToken);
    var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)pageSize);
    if (page > totalPages)
    {
      page = totalPages;
    }

    var items = await joinedQuery
        .OrderByDescending(x => x.Employee.EntryDt)
        .ThenBy(x => x.Employee.UserId)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(x => new EmployeeListItemDto
        {
          UserId = x.Employee.UserId,
          UserNm = x.Employee.UserNm,
          Site = x.Employee.Site,
          CompanyNm = x.CompanyNm,
          EmpNo = x.Employee.EmpNo,
          EntryDt = x.Employee.EntryDt,
          Status = x.Employee.Status
        })
        .ToListAsync(cancellationToken);

    return new PagedResultDto<EmployeeListItemDto>
    {
      Items = items,
      TotalCount = totalCount,
      Page = page,
      PageSize = pageSize
    };
  }

  public async Task<ServiceResult> CreateEmployeeAsync(
      EmployeeCreateDto dto,
      CancellationToken cancellationToken = default)
  {
    var userId = dto.UserId?.Trim();
    if (string.IsNullOrWhiteSpace(userId))
    {
      return ServiceResult.Fail("사용자 ID는 필수입니다.");
    }

    bool exists = await _context.Employees
        .AsNoTracking()
        .AnyAsync(e => e.UserId == userId, cancellationToken);

    if (exists)
    {
      return ServiceResult.Fail("이미 등록된 사용자 ID입니다.");
    }

    var employee = new Employee
    {
      UserId = userId,
      UserNm = dto.UserNm?.Trim(),
      Site = string.IsNullOrWhiteSpace(dto.Site) ? "1" : dto.Site.Trim(),
      Status = string.IsNullOrWhiteSpace(dto.Status) ? "Y" : dto.Status.Trim(),
      EmpNo = dto.EmpNo?.Trim(),
      Password = string.IsNullOrEmpty(dto.Password) ? null : PasswordHasher.Hash(dto.Password),
      FailCnt = 0
    };

    // EntryDt, EntryId는 AppDbContext.SaveChangesAsync()에서 자동 기록
    _context.Employees.Add(employee);
    await _context.SaveChangesAsync(cancellationToken);

    return ServiceResult.Ok();
  }
}
