using HRPayPro.Api.Data;
using HRPayPro.Api.DTOs;
using HRPayPro.Api.Models;
using HRPayPro.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRPayPro.Api.Services.Implementations;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _context.Employees
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees.FindAsync(id);
    }

    public async Task<Employee> CreateAsync(EmployeeDto dto)
    {
        var employee = new Employee();

        ApplyDto(employee, dto);

        employee.Attendance = "Not Marked";

        _context.Employees.Add(employee);

        await _context.SaveChangesAsync();

        return employee;
    }

    public async Task<Employee?> UpdateAsync(
        int id, EmployeeDto dto)
    {
        var employee = await _context.Employees.FindAsync(id);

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
        var employee = await _context.Employees.FindAsync(id);

        if (employee == null)
        {
            return false;
        }

        _context.Employees.Remove(employee);

        await _context.SaveChangesAsync();

        return true;
    }

    private static void ApplyDto(
        Employee employee, EmployeeDto dto)
    {
        employee.Name = dto.Name.Trim();
        employee.Email = dto.Email.Trim();
        employee.Department = dto.Department.Trim();
        employee.Designation = dto.Designation.Trim();
        employee.BasicSalary = dto.BasicSalary;
        employee.Allowances = dto.Allowances;
        employee.Deductions = dto.Deductions;
    }

    public async Task<Employee?> UpdateAttendanceAsync(
    int id, string status)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee == null)
        {
            return null;
        }

        employee.Attendance = status;

        await _context.SaveChangesAsync();

        return employee;
    }
}