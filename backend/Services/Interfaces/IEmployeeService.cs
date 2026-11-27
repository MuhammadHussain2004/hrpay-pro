using HRPayPro.Api.DTOs;
using HRPayPro.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRPayPro.Api.Services.Interfaces;

public interface IEmployeeService
{
    Task<List<Employee>> GetAllAsync();

    Task<Employee?> GetByIdAsync(int id);

    Task<Employee> CreateAsync(EmployeeDto dto);

    Task<Employee?> UpdateAsync(int id, EmployeeDto dto);

    Task<bool> DeleteAsync(int id);

    Task<Employee?> UpdateAttendanceAsync(int id, string status);
}