using HRPayPro.Api.DTOs;
using System.Threading.Tasks;

namespace HRPayPro.Api.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync();
}