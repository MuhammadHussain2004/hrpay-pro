using HRPayPro.Api.DTOs;
using HRPayPro.Api.Models;
using HRPayPro.Api.Services.Interfaces;
using System.Threading.Tasks;

namespace HRPayPro.Api.Services.Implementations;

public class PayrollService : IPayrollService
{
    private readonly IEmployeeService _employeeService;

    public PayrollService(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task<PayrollReportDto> GetPayrollAsync()
    {
        var employees = await _employeeService.GetAllAsync();

        var payrollEmployees = employees
            .Select(employee => MapToPayroll(employee))
            .ToList();

        return new PayrollReportDto
        {
            Employees = payrollEmployees,

            TotalBasicSalary = payrollEmployees
                .Sum(e => e.BasicSalary),

            TotalAllowances = payrollEmployees
                .Sum(e => e.Allowances),

            TotalDeductions = payrollEmployees
                .Sum(e => e.Deductions),

            TotalPayroll = payrollEmployees
                .Sum(e => e.NetSalary)
        };
    }

    public async Task<PayrollEmployeeDto?> GetEmployeePayrollAsync(
        int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);

        if (employee == null)
        {
            return null;
        }

        return MapToPayroll(employee);
    }

    private static PayrollEmployeeDto MapToPayroll(Employee employee)
    {
        return new PayrollEmployeeDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Department = employee.Department,
            Designation = employee.Designation,
            Attendance = employee.Attendance,
            BasicSalary = employee.BasicSalary,
            Allowances = employee.Allowances,
            Deductions = employee.Deductions
        };
    }
}