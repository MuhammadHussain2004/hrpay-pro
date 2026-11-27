using System.Collections.Generic;

namespace HRPayPro.Api.DTOs;

public class DashboardDepartmentDto
{
    public string Name { get; set; } = string.Empty;

    public int Count { get; set; }

    public decimal Percentage { get; set; }
}

public class DashboardDto
{
    public int TotalEmployees { get; set; }

    public decimal TotalPayroll { get; set; }

    public int Present { get; set; }

    public int Absent { get; set; }

    public int OnLeave { get; set; }

    public int NotMarked { get; set; }

    public decimal AttendanceRate { get; set; }

    public List<DashboardDepartmentDto> Departments { get; set; } = new();

    public List<PayrollEmployeeDto> RecentEmployees { get; set; } = new();
}