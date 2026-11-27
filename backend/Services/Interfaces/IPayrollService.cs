using HRPayPro.Api.DTOs;
using System.Threading.Tasks;

namespace HRPayPro.Api.Services.Interfaces;

public interface IPayrollService
{
    Task<PayrollReportDto> GetPayrollAsync();

    Task<PayrollEmployeeDto?> GetEmployeePayrollAsync(int id);
}