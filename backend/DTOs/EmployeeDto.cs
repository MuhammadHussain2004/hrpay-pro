using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HRPayPro.Api.DTOs;

public class EmployeeDto : IValidatableObject
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Department { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Designation { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999.99")]
    public decimal BasicSalary { get; set; }

    [Range(typeof(decimal), "0", "999999999.99")]
    public decimal Allowances { get; set; }

    [Range(typeof(decimal), "0", "999999999.99")]
    public decimal Deductions { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (Deductions > BasicSalary + Allowances)
        {
            yield return new ValidationResult(
                "Deductions cannot exceed gross salary.",
                new[] { nameof(Deductions) }
            );
        }

        if (decimal.Round(BasicSalary, 2) != BasicSalary ||
            decimal.Round(Allowances, 2) != Allowances ||
            decimal.Round(Deductions, 2) != Deductions)
        {
            yield return new ValidationResult(
                "Salary amounts must have at most two decimal places."
            );
        }
    }
}