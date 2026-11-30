using HRPayPro.Api.Data;
using HRPayPro.Api.DTOs;
using HRPayPro.Api.Models;
using HRPayPro.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRPayPro.Api.Services.Implementations;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _context;

    private readonly ICurrentUserService _currentUser;

    public EmployeeService(
        AppDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;

        _currentUser = currentUser;
    }

    private IQueryable<Employee> OwnedEmployees()
    {
        int userId = _currentUser.UserId;

        return _context.Employees
            .Where(e => e.UserId == userId);
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await OwnedEmployees()
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await OwnedEmployees()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Employee> CreateAsync(EmployeeDto dto)
    {
        var employee = new Employee
        {
            UserId = _currentUser.UserId,

            Attendance = "Not Marked"
        };

        ApplyDto(employee, dto);

        _context.Employees.Add(employee);

        await _context.SaveChangesAsync();

        return employee;
    }

    public async Task<Employee?> UpdateAsync(
        int id,
        EmployeeDto dto)
    {
        var employee = await OwnedEmployees()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
        {
            return null;
        }

        ApplyDto(employee, dto);

        await _context.SaveChangesAsync();

        return employee;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await OwnedEmployees()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
        {
            return false;
        }

        _context.Employees.Remove(employee);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<Employee?> UpdateAttendanceAsync(
        int id,
        string status)
    {
        var employee = await OwnedEmployees()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
        {
            return null;
        }

        employee.Attendance = status;

        await _context.SaveChangesAsync();

        return employee;
    }

    private static void ApplyDto(
        Employee employee,
        EmployeeDto dto)
    {
        employee.Name = dto.Name.Trim();

        employee.Email = dto.Email.Trim();

        employee.Department = dto.Department.Trim();

        employee.Designation = dto.Designation.Trim();

        employee.BasicSalary = dto.BasicSalary;

        employee.Allowances = dto.Allowances;

        employee.Deductions = dto.Deductions;
    }
}