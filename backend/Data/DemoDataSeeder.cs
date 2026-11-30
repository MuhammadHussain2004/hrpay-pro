using HRPayPro.Api.Models;
using System.Collections.Generic;

namespace HRPayPro.Api.Data;

public static class DemoDataSeeder
{
    public static List<Employee> GenerateEmployees(int userId)
    {
        return new List<Employee>
        {
            CreateEmployee(
                userId, "Ahmed Khan", "ahmed@example.com",
                "IT", "Software Engineer",
                85000, 12000, 3000, "Present"
            ),

            CreateEmployee(
                userId, "Sara Ali", "sara@example.com",
                "HR", "HR Manager",
                95000, 15000, 5000, "Present"
            ),

            CreateEmployee(
                userId, "Bilal Ahmed", "bilal@example.com",
                "Finance", "Accountant",
                90000, 10000, 5000, "Present"
            ),

            CreateEmployee(
                userId, "Ayesha Malik", "ayesha@example.com",
                "Marketing", "Marketing Executive",
                65000, 8000, 2000, "On Leave"
            ),

            CreateEmployee(
                userId, "Usman Shah", "usman@example.com",
                "IT", "Frontend Developer",
                75000, 10000, 3000, "Present"
            ),

            CreateEmployee(
                userId, "Fatima Noor", "fatima@example.com",
                "Finance", "Financial Analyst",
                105000, 18000, 6000, "Present"
            ),

            CreateEmployee(
                userId, "Hamza Siddiqui", "hamza@example.com",
                "Operations", "Operations Officer",
                60000, 7000, 2000, "Absent"
            ),

            CreateEmployee(
                userId, "Zainab Hassan", "zainab@example.com",
                "HR", "HR Executive",
                55000, 6000, 1500, "Present"
            ),

            CreateEmployee(
                userId, "Abdullah Raza", "abdullah@example.com",
                "IT", "Backend Developer",
                110000, 20000, 7000, "Present"
            ),

            CreateEmployee(
                userId, "Maryam Iqbal", "maryam@example.com",
                "Marketing", "Marketing Manager",
                100000, 15000, 5000, "Not Marked"
            )
        };
    }

    private static Employee CreateEmployee(
        int userId,
        string name,
        string email,
        string department,
        string designation,
        decimal basicSalary,
        decimal allowances,
        decimal deductions,
        string attendance)
    {
        return new Employee
        {
            UserId = userId,
            Name = name,
            Email = email,
            Department = department,
            Designation = designation,
            BasicSalary = basicSalary,
            Allowances = allowances,
            Deductions = deductions,
            Attendance = attendance
        };
    }
}