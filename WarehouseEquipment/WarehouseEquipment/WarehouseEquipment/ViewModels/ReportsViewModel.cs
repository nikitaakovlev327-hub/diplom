using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Reports;
using Domain.Services.ExportReports;
using Domain.Services.Reports;
using System.Collections.ObjectModel;
using Tools;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WarehouseEquipment.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly IReportsService _reportsService;
    private readonly IReportsExportService _reportsExportService;

    [ObservableProperty]
    private ObservableCollection<BalanceReportItem> balances = new();

    [ObservableProperty]
    private ObservableCollection<BalanceReportItem> lowBalances = new();

    [ObservableProperty]
    private ObservableCollection<OperationReportItem> operations = new();

    [ObservableProperty]
    private ObservableCollection<RequestReportItem> requests = new();

    [ObservableProperty]
    private DateTime? dateFrom = DateTime.Now.Date.AddDays(-30);

    [ObservableProperty]
    private DateTime? dateTo = DateTime.Now.Date;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public decimal TotalBalanceAmount => Balances.Sum(x => x.TotalPrice);

    public decimal TotalOperationsAmount => Operations.Sum(x => x.TotalAmount);

    public int RequestsCount => Requests.Count;

    public int LowBalancesCount => LowBalances.Count;

    public ReportsViewModel(
        IReportsService reportsService,
        IReportsExportService reportsExportService)
    {
        _reportsService = reportsService;
        _reportsExportService = reportsExportService;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Result<List<BalanceReportItem>> balancesResult = await _reportsService.GetBalancesAsync();

            if (!balancesResult.IsSuccess || balancesResult.Value is null)
            {
                ErrorMessage = balancesResult.Error;
                return;
            }

            Balances = new ObservableCollection<BalanceReportItem>(balancesResult.Value);

            Result<List<BalanceReportItem>> lowBalancesResult = await _reportsService.GetLowBalancesAsync();

            if (!lowBalancesResult.IsSuccess || lowBalancesResult.Value is null)
            {
                ErrorMessage = lowBalancesResult.Error;
                return;
            }

            LowBalances = new ObservableCollection<BalanceReportItem>(lowBalancesResult.Value);

            await LoadPeriodReportsAsync();

            OnPropertyChanged(nameof(TotalBalanceAmount));
            OnPropertyChanged(nameof(LowBalancesCount));
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task ExportAsync(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            ErrorMessage = "Не выбран файл для сохранения.";
            return;
        }

        DateTime from = DateFrom ?? DateTime.Now.Date.AddDays(-30);
        DateTime to = DateTo ?? DateTime.Now.Date;

        Result result = await _reportsExportService.ExportAllAsync(from, to, filePath);

        if (!result.IsSuccess)
        {
            ErrorMessage = result.Error;
            return;
        }

        ErrorMessage = "Отчет успешно экспортирован.";
    }

    [RelayCommand]
    public async Task LoadPeriodReportsAsync()
    {
        Result<List<OperationReportItem>> operationsResult = await _reportsService.GetOperationsAsync(DateFrom.Value, DateTo.Value);

        if (!operationsResult.IsSuccess || operationsResult.Value is null)
        {
            ErrorMessage = operationsResult.Error;
            return;
        }

        Operations = new ObservableCollection<OperationReportItem>(operationsResult.Value);

        Result<List<RequestReportItem>> requestsResult = await _reportsService.GetRequestsAsync(DateFrom.Value, DateTo.Value);

        if (!requestsResult.IsSuccess || requestsResult.Value is null)
        {
            ErrorMessage = requestsResult.Error;
            return;
        }

        Requests = new ObservableCollection<RequestReportItem>(requestsResult.Value);

        ErrorMessage = null;

        OnPropertyChanged(nameof(TotalOperationsAmount));
        OnPropertyChanged(nameof(RequestsCount));
    }
}
