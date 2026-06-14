using Domain.Dashboard;
using Tools;

namespace Domain.Services.Dashboard;

public interface IDashboardService
{
    Task<Result<DashboardSummary>> GetSummaryAsync();

    Task<Result<List<DashboardRecentOperation>>> GetRecentOperationsAsync();
}
