using HRPayPro.Api.Data;
using HRPayPro.Api.DTOs;
using HRPayPro.Api.Models;
using HRPayPro.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRPayPro.Api.Services.Implementations;

public class EmployeeService : IEmployeeService
{
    private const int MaxEmployeesPerAccount = 50;

    private readonly AppDbContext _context;

    private readonly ICurrentUserService _currentUser;


    public EmployeeService(
        AppDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;

        _currentUser = currentUser;
    }


    // Get only current user's employees

    private IQueryable<Employee> OwnedEmployees()
    {
        int userId = _currentUser.UserId;

        return _context.Employees
            .Where(e => e.UserId == userId);
    }


    // Get All Employees

    public async Task<List<Employee>> GetAllAsync()
    {
        return await OwnedEmployees()
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .ToListAsync();
    }


    // Get Employee By ID

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await OwnedEmployees()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }


    // Create Employee

    public async Task<Employee> CreateAsync(
        EmployeeDto dto)
    {
        int userId = _currentUser.UserId;


        await using var transaction =
            await _context.Database
                .BeginTransactionAsync();


        // Independent database lock for each account

        var lockResource =
            $"HRPayPro:Employees:{userId}";


        await _context.Database
            .ExecuteSqlInterpolatedAsync(
                $"""
                DECLARE @result int;

                EXEC @result = sys.sp_getapplock
                    @Resource = {lockResource},
                    @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction',
                    @LockTimeout = 10000;

                IF @result < 0
                    THROW 51001, 'Employee lock unavailable.', 1;
                """
            );


        // Check employee limit

        int totalEmployees =
            await OwnedEmployees().CountAsync();


        if (totalEmployees >= MaxEmployeesPerAccount)
        {
            throw new EmployeeLimitException(
                "Maximum limit of 50 employees reached. " +
                "Delete an existing employee before adding another."
            );
        }


        var employee = new Employee
        {
            UserId = userId,

            Attendance = "Not Marked"
        };


        ApplyDto(employee, dto);


        _context.Employees.Add(employee);


        await _context.SaveChangesAsync();


        await transaction.CommitAsync();


        return employee;
    }


    // Update Employee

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


    // Delete Employee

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


    // Update Attendance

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


    // Map DTO to Employee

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


// Custom Exception for Employee Limit

public sealed class EmployeeLimitException : Exception
{
    public EmployeeLimitException(string message)
        : base(message)
    {
    }
}