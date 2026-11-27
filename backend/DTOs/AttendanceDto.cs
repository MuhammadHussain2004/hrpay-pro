using System.ComponentModel.DataAnnotations;

namespace HRPayPro.Api.DTOs;

public class AttendanceDto
{
    [Required]
    [RegularExpression("Present|Absent|On Leave|Not Marked")]
    public string Status { get; set; } = string.Empty;
}