using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Dashboard;
using Domain.Services.Dashboard;
using System.Collections.ObjectModel;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    [ObservableProperty]
    private int equipmentCount;

    [ObservableProperty]
    private int suppliersCount;

    [ObservableProperty]
    private int warehousesCount;

    [ObservableProperty]
    private int activeRequestsCount;

    [ObservableProperty]
    private int lowBalancesCount;

    [ObservableProperty]
    private decimal totalBalanceAmount;

    [ObservableProperty]
    private ObservableCollection<DashboardRecentOperation> recentOperations = new();

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public DashboardViewModel(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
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
            Result<DashboardSummary> summaryResult = await _dashboardService.GetSummaryAsync();

            if (!summaryResult.IsSuccess || summaryResult.Value is null)
            {
                ErrorMessage = summaryResult.Error;
                return;
            }

            EquipmentCount = summaryResult.Value.EquipmentCount;
            SuppliersCount = summaryResult.Value.SuppliersCount;
            WarehousesCount = summaryResult.Value.WarehousesCount;
            ActiveRequestsCount = summaryResult.Value.ActiveRequestsCount;
            LowBalancesCount = summaryResult.Value.LowBalancesCount;
            TotalBalanceAmount = summaryResult.Value.TotalBalanceAmount;

            Result<List<DashboardRecentOperation>> operationsResult =
                await _dashboardService.GetRecentOperationsAsync();

            if (!operationsResult.IsSuccess || operationsResult.Value is null)
            {
                ErrorMessage = operationsResult.Error;
                return;
            }

            RecentOperations = new ObservableCollection<DashboardRecentOperation>(operationsResult.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
