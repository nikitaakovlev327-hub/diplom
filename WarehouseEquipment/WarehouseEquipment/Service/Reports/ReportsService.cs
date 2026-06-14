using Domain.Reports;
using Domain.Services.Reports;
using Tools;

namespace Service.Reports;

public class ReportsService : IReportsService
{
    private readonly IReportsRepository _reportsRepository;

    public ReportsService(IReportsRepository reportsRepository)
    {
        _reportsRepository = reportsRepository;
    }

    public async Task<Result<List<BalanceReportItem>>> GetBalancesAsync()
    {
        List<BalanceReportItem> items = await _reportsRepository.GetBalancesAsync();
        return Result<List<BalanceReportItem>>.Success(items);
    }

    public async Task<Result<List<BalanceReportItem>>> GetLowBalancesAsync()
    {
        List<BalanceReportItem> items = await _reportsRepository.GetLowBalancesAsync();
        return Result<List<BalanceReportItem>>.Success(items);
    }

    public async Task<Result<List<OperationReportItem>>> GetOperationsAsync(DateTime dateFrom, DateTime dateTo)
    {
        if (dateFrom > dateTo)
            return Result<List<OperationReportItem>>.Failure("Дата начала не может быть больше даты окончания.");

        List<OperationReportItem> items = await _reportsRepository.GetOperationsAsync(dateFrom, dateTo);
        return Result<List<OperationReportItem>>.Success(items);
    }

    public async Task<Result<List<RequestReportItem>>> GetRequestsAsync(DateTime dateFrom, DateTime dateTo)
    {
        if (dateFrom > dateTo)
            return Result<List<RequestReportItem>>.Failure("Дата начала не может быть больше даты окончания.");

        List<RequestReportItem> items = await _reportsRepository.GetRequestsAsync(dateFrom, dateTo);
        return Result<List<RequestReportItem>>.Success(items);
    }
}
