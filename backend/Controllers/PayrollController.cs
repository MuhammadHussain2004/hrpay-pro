using HRPayPro.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HRPayPro.Api.Controllers;

[ApiController]
[Route("api/payroll")]
public class PayrollController : ControllerBase
{
    private readonly IPayrollService _payrollService;

    public PayrollController(IPayrollService payrollService)
    {
        _payrollService = payrollService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPayroll()
    {
        var payroll = await _payrollService.GetPayrollAsync();

        return Ok(payroll);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetEmployeePayroll(int id)
    {
        var payroll = await _payrollService
            .GetEmployeePayrollAsync(id);

        if (payroll == null)
        {
            return NotFound();
        }

        return Ok(payroll);
    }
}