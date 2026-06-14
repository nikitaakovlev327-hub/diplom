using Domain.Services.Auth;
using Domain.Services.Categoryes;
using Domain.Services.Dashboard;
using Domain.Services.Departments;
using Domain.Services.Equipment;
using Domain.Services.ExportReports;
using Domain.Services.Manufacturers;
using Domain.Services.Reports;
using Domain.Services.Stock;
using Domain.Services.Suppliers;
using Domain.Services.Users;
using Domain.Services.Warehouses;
using Microsoft.Extensions.DependencyInjection;
using Service.Auth;
using Service.Categoryes;
using Service.Categoryes.Repository;
using Service.Dashboard;
using Service.Dashboard.Repository;
using Service.Departments;
using Service.Departments.Repository;
using Service.Equipment;
using Service.Equipment.Repository;
using Service.ExportReports;
using Service.Manufacturers;
using Service.Reports;
using Service.Reports.Repository;
using Service.Stock;
using Service.Stock.Repository;
using Service.Suppliers;
using Service.Suppliers.Repository;
using Service.Users;
using Service.Users.Repository;
using Service.Warehouses;
using Service.Warehouses.Repository;
using System.Configuration;
using System.Data;
using System.Windows;
using WarehouseEquipment.ViewModels;
using WarehouseEquipment.Views.Pages;
using WarehouseEquipment.Views.Windows;
using WarehouseEquipment.Windows;

namespace WarehouseEquipment;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        ServiceCollection services = new();

        // Repositories
        services.AddSingleton<IUsersRepository, UsersRepository>();
        services.AddSingleton<IDepartmentsRepository, DepartmentsRepository>();
        services.AddSingleton<IWarehousesRepository, WarehousesRepository>();
        services.AddSingleton<ISuppliersRepository, SuppliersRepository>();
        services.AddSingleton<ICategoriesRepository, CategoriesRepository>();
        services.AddSingleton<IManufacturersRepository, ManufacturersRepository>();
        services.AddSingleton<IEquipmentItemsRepository, EquipmentItemsRepository>();
        services.AddSingleton<IStockBalancesRepository, StockBalancesRepository>();
        services.AddSingleton<IStockRequestsRepository, StockRequestsRepository>();
        services.AddSingleton<IStockOperationsRepository, StockOperationsRepository>();
        services.AddSingleton<IReportsRepository, ReportsRepository>();
        services.AddSingleton<IDashboardRepository, DashboardRepository>();

        // Services
        services.AddSingleton<ICurrentUserService, CurrentUserService>();
        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<IUsersService, UsersService>();
        services.AddSingleton<IDepartmentsService, DepartmentsService>();
        services.AddSingleton<IWarehousesService, WarehousesService>();
        services.AddSingleton<ISuppliersService, SuppliersService>();
        services.AddSingleton<ICategoriesService, CategoriesService>();
        services.AddSingleton<IManufacturersService, ManufacturersService>();
        services.AddSingleton<IEquipmentItemsService, EquipmentItemsService>();
        services.AddSingleton<IStockBalancesService, StockBalancesService>();
        services.AddSingleton<IStockRequestsService, StockRequestsService>();
        services.AddSingleton<IStockOperationsService, StockOperationsService>();
        services.AddSingleton<IReportsService, ReportsService>();
        services.AddSingleton<IDashboardService, DashboardService>();
        services.AddSingleton<IReportsExportService, ReportsExportService>();

        // ViewModels
        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<UsersViewModel>();
        services.AddTransient<DepartmentsViewModel>();
        services.AddTransient<WarehousesViewModel>();
        services.AddTransient<SuppliersViewModel>();
        services.AddTransient<CategoriesViewModel>();
        services.AddTransient<ManufacturersViewModel>();
        services.AddTransient<EquipmentItemsViewModel>();
        services.AddTransient<StockBalancesViewModel>();
        services.AddTransient<StockOperationsViewModel>();
        services.AddTransient<StockRequestsViewModel>();
        services.AddTransient<ReportsViewModel>();
        services.AddTransient<DashboardViewModel>();



        // Windows
        services.AddTransient<LoginWindow>();
        services.AddTransient<MainWindow>();

        // Pages
        services.AddTransient<DashboardPage>();
        services.AddTransient<UsersPage>();
        services.AddTransient<DepartmentsPage>();
        services.AddTransient<WarehousesPage>();
        services.AddTransient<SuppliersPage>();
        services.AddTransient<CategoriesPage>();
        services.AddTransient<ManufacturersPage>();
        services.AddTransient<EquipmentItemsPage>();
        services.AddTransient<StockBalancesPage>();
        services.AddTransient<StockOperationsPage>();
        services.AddTransient<StockRequestsPage>();
        services.AddTransient<ReportsPage>();
        services.AddTransient<DashboardPage>();
        services.AddTransient<DirectoriesPage>();

        Services = services.BuildServiceProvider();

        LoginWindow loginWindow = Services.GetRequiredService<LoginWindow>();
        loginWindow.Show();

        base.OnStartup(e);
    }
}
