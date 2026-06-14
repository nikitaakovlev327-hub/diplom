using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using WarehouseEquipment.ViewModels;
using WarehouseEquipment.Views.Pages;
using WarehouseEquipment.Views.Windows;

namespace WarehouseEquipment.Windows;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;

    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();

        ForceFullWindowSize();

        _viewModel = viewModel;
        DataContext = _viewModel;

        _viewModel.NavigationRequested += OnNavigationRequested;
        _viewModel.LogoutRequested += OnLogoutRequested;

        Loaded += (_, _) =>
        {
            ForceFullWindowSize();
            NavigateTo("Dashboard");
        };

        StateChanged += (_, _) =>
        {
            WindowState = WindowState.Normal;
            ForceFullWindowSize();
        };

        SizeChanged += (_, _) => ForceFullWindowSize();
    }

    private void ForceFullWindowSize()
    {
        Rect workArea = SystemParameters.WorkArea;

        WindowState = WindowState.Normal;

        Left = workArea.Left;
        Top = workArea.Top;

        Width = workArea.Width;
        Height = workArea.Height;

        MinWidth = workArea.Width;
        MaxWidth = workArea.Width;

        MinHeight = workArea.Height;
        MaxHeight = workArea.Height;
    }

    private void OnNavigationRequested(string pageKey)
    {
        NavigateTo(pageKey);
    }

    private void NavigateTo(string pageKey)
    {
        object page = pageKey switch
        {
            "Dashboard" => App.Services.GetRequiredService<DashboardPage>(),
            "Suppliers" => App.Services.GetRequiredService<SuppliersPage>(),
            "Departments" => App.Services.GetRequiredService<DepartmentsPage>(),
            "Warehouses" => App.Services.GetRequiredService<WarehousesPage>(),
            "Categories" => App.Services.GetRequiredService<CategoriesPage>(),
            "Manufacturers" => App.Services.GetRequiredService<ManufacturersPage>(),
            "Users" => App.Services.GetRequiredService<UsersPage>(),

            "Equipment" => App.Services.GetRequiredService<EquipmentItemsPage>(),
            "Balances" => App.Services.GetRequiredService<StockBalancesPage>(),
            "Requests" => App.Services.GetRequiredService<StockRequestsPage>(),
            "Operations" => App.Services.GetRequiredService<StockOperationsPage>(),
            "Directories" => App.Services.GetRequiredService<DirectoriesPage>(),
            "Reports" => App.Services.GetRequiredService<ReportsPage>(),

            _ => App.Services.GetRequiredService<DashboardPage>()
        };

        MainFrame.Navigate(page);
    }

    private void OnLogoutRequested()
    {
        LoginWindow loginWindow = App.Services.GetRequiredService<LoginWindow>();
        loginWindow.Show();

        Close();
    }
}