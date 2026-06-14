using Domain.Reports;
using Tools;

namespace Domain.Services.Reports;

public interface IReportsService
{
    Task<Result<List<BalanceReportItem>>> GetBalancesAsync();

    Task<Result<List<BalanceReportItem>>> GetLowBalancesAsync();

    Task<Result<List<OperationReportItem>>> GetOperationsAsync(DateTime dateFrom, DateTime dateTo);

    Task<Result<List<RequestReportItem>>> GetRequestsAsync(DateTime dateFrom, DateTime dateTo);
}
