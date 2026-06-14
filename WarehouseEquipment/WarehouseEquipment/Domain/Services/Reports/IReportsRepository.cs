using Domain.Reports;

namespace Domain.Services.Reports;

public interface IReportsRepository
{
    Task<List<BalanceReportItem>> GetBalancesAsync();

    Task<List<BalanceReportItem>> GetLowBalancesAsync();

    Task<List<OperationReportItem>> GetOperationsAsync(DateTime dateFrom, DateTime dateTo);

    Task<List<RequestReportItem>> GetRequestsAsync(DateTime dateFrom, DateTime dateTo);
}
