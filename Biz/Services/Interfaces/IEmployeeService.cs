using YSTECH.HR.Biz.DTOs.Common;
using YSTECH.HR.Biz.DTOs.Employee;

namespace YSTECH.HR.Biz.Services.Interfaces;

public interface IEmployeeService
{
  Task<PagedResultDto<EmployeeListItemDto>> GetEmployeesAsync(
      EmployeeSearchDto search,
      CancellationToken cancellationToken = default);

  Task<ServiceResult> CreateEmployeeAsync(
      EmployeeCreateDto dto,
      CancellationToken cancellationToken = default);
}
