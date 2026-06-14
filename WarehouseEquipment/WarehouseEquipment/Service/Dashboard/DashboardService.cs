using Domain.Dashboard;
using Domain.Services.Dashboard;
using Tools;

namespace Service.Dashboard;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<Result<DashboardSummary>> GetSummaryAsync()
    {
        DashboardSummary summary = await _dashboardRepository.GetSummaryAsync();
        return Result<DashboardSummary>.Success(summary);
    }

    public async Task<Result<List<DashboardRecentOperation>>> GetRecentOperationsAsync()
    {
        List<DashboardRecentOperation> operations = await _dashboardRepository.GetRecentOperationsAsync();
        return Result<List<DashboardRecentOperation>>.Success(operations);
    }
}
