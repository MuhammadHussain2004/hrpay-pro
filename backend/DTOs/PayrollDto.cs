using System.Collections.Generic;

namespace HRPayPro.Api.DTOs;

public class PayrollEmployeeDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public string Designation { get; set; } = string.Empty;

    public string Attendance { get; set; } = string.Empty;

    public decimal BasicSalary { get; set; }

    public decimal Allowances { get; set; }

    public decimal Deductions { get; set; }

    public decimal NetSalary =>
        BasicSalary + Allowances - Deductions;
}

public class PayrollReportDto
{
    public List<PayrollEmployeeDto> Employees { get; set; } = new();

    public decimal TotalBasicSalary { get; set; }

    public decimal TotalAllowances { get; set; }

    public decimal TotalDeductions { get; set; }

    public decimal TotalPayroll { get; set; }
}