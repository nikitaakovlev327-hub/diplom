using Domain.Dashboard;

namespace Domain.Services.Dashboard;

public interface IDashboardRepository
{
    Task<DashboardSummary> GetSummaryAsync();

    Task<List<DashboardRecentOperation>> GetRecentOperationsAsync();
}
