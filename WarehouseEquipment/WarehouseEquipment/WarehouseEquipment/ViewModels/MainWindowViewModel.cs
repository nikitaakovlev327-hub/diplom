using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Services.Users;
using Domain.Users;

namespace WarehouseEquipment.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly ICurrentUserService _currentUserService;

    public event Action<string>? NavigationRequested;
    public event Action? LogoutRequested;

    [ObservableProperty]
    private string fullName = string.Empty;

    [ObservableProperty]
    private string roleName = string.Empty;

    [ObservableProperty]
    private bool canOpenDashboard;

    [ObservableProperty]
    private bool canOpenSuppliers;

    [ObservableProperty]
    private bool canOpenEquipment;

    [ObservableProperty]
    private bool canOpenBalances;

    [ObservableProperty]
    private bool canOpenRequests;

    [ObservableProperty]
    private bool canOpenOperations;

    [ObservableProperty]
    private bool canOpenUsers;

    [ObservableProperty]
    private bool canOpenReports;

    [ObservableProperty]
    private bool canOpenDirectories;

    public MainWindowViewModel(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;

        InitUser();
    }

    private void InitUser()
    {
        CurrentUser? user = _currentUserService.User;

        if (user is null)
            return;

        FullName = user.FullName;
        RoleName = GetRoleName(user.RoleType);

        ApplyPermissions(user.RoleType);
    }

    private void ApplyPermissions(UserRoleType roleType)
    {
        CanOpenDashboard = true;

        switch (roleType)
        {
            case UserRoleType.Administrator:
                CanOpenSuppliers = true;
                CanOpenEquipment = true;
                CanOpenBalances = true;
                CanOpenRequests = true;
                CanOpenOperations = true;
                CanOpenUsers = true;
                CanOpenReports = true;
                CanOpenDirectories = true;
                break;

            case UserRoleType.Director:
                CanOpenSuppliers = true;
                CanOpenEquipment = true;
                CanOpenBalances = true;
                CanOpenRequests = true;
                CanOpenOperations = true;
                CanOpenUsers = false;
                CanOpenReports = true;
                CanOpenDirectories = true;
                break;

            case UserRoleType.DeputyDirector:
                CanOpenSuppliers = false;
                CanOpenEquipment = true;
                CanOpenBalances = true;
                CanOpenRequests = true;
                CanOpenOperations = true;
                CanOpenUsers = false;
                CanOpenReports = true;
                CanOpenDirectories = false;
                break;

            case UserRoleType.WarehouseWorker:
                CanOpenSuppliers = true;
                CanOpenEquipment = true;
                CanOpenBalances = true;
                CanOpenRequests = true;
                CanOpenOperations = true;
                CanOpenUsers = false;
                CanOpenReports = false;
                CanOpenDirectories = false;
                break;

            case UserRoleType.Seller:
                CanOpenSuppliers = false;
                CanOpenEquipment = true;
                CanOpenBalances = true;
                CanOpenRequests = true;
                CanOpenOperations = true;
                CanOpenUsers = false;
                CanOpenReports = false;
                CanOpenDirectories = false;
                break;

            case UserRoleType.User:
                CanOpenSuppliers = false;
                CanOpenEquipment = false;
                CanOpenBalances = false;
                CanOpenRequests = true;
                CanOpenOperations = false;
                CanOpenUsers = false;
                CanOpenReports = false;
                CanOpenDirectories = false;
                break;
        }
    }

    private static string GetRoleName(UserRoleType roleType)
    {
        return roleType switch
        {
            UserRoleType.Administrator => "Администратор",
            UserRoleType.Director => "Директор",
            UserRoleType.DeputyDirector => "Заместитель директора",
            UserRoleType.WarehouseWorker => "Работник склада",
            UserRoleType.Seller => "Продавец",
            UserRoleType.User => "Пользователь",
            _ => "Пользователь"
        };
    }

    [RelayCommand]
    private void Navigate(string pageKey)
    {
        NavigationRequested?.Invoke(pageKey);
    }

    [RelayCommand]
    private void Logout()
    {
        _currentUserService.Clear();
        LogoutRequested?.Invoke();
    }
}
