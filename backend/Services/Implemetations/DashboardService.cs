using HRPayPro.Api.DTOs;
using HRPayPro.Api.Services.Interfaces;
using System.Threading.Tasks;

namespace HRPayPro.Api.Services.Implementations;

public class DashboardService : IDashboardService
{
    private readonly IPayrollService _payrollService;

    public DashboardService(IPayrollService payrollService)
    {
        _payrollService = payrollService;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var payroll = await _payrollService.GetPayrollAsync();

        var employees = payroll.Employees;

        var total = employees.Count;

        var present = employees.Count(
            e => e.Attendance == "Present"
        );

        var absent = employees.Count(
            e => e.Attendance == "Absent"
        );

        var onLeave = employees.Count(
            e => e.Attendance == "On Leave"
        );

        var notMarked = employees.Count(
            e => e.Attendance == "Not Marked"
        );

        var departments = employees
            .GroupBy(e => e.Department)
            .OrderBy(group => group.Key)
            .Select(group => new DashboardDepartmentDto
            {
                Name = group.Key,

                Count = group.Count(),

                Percentage = total == 0
                    ? 0
                    : group.Count() * 100m / total
            })
            .ToList();

        return new DashboardDto
        {
            TotalEmployees = total,

            TotalPayroll = payroll.TotalPayroll,

            Present = present,

            Absent = absent,

            OnLeave = onLeave,

            NotMarked = notMarked,

            AttendanceRate = total == 0
                ? 0
                : present * 100m / total,

            Departments = departments,

            RecentEmployees = employees
                .OrderByDescending(e => e.Id)
                .Take(5)
                .ToList()
        };
    }
}