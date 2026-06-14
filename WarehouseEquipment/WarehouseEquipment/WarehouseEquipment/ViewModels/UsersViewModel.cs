using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Departments;
using Domain.Services.Users;
using Domain.Users;
using System.Collections.ObjectModel;
using System.Data;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class UsersViewModel : ObservableObject
{
    private readonly IUsersService _usersService;

    [ObservableProperty]
    private ObservableCollection<AppUserListItem> users = [];

    [ObservableProperty]
    private ObservableCollection<Department> departments = [];

    [ObservableProperty]
    private ObservableCollection<RoleOption> roles = [];

    [ObservableProperty]
    private AppUserListItem? selectedUser;

    [ObservableProperty]
    private Department? selectedDepartment;

    [ObservableProperty]
    private RoleOption? selectedRole;

    [ObservableProperty]
    private string login = string.Empty;

    [ObservableProperty]
    private string fullName = string.Empty;

    [ObservableProperty]
    private string? email;

    [ObservableProperty]
    private string? phone;

    [ObservableProperty]
    private bool isBlocked;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public UsersViewModel(IUsersService usersService)
    {
        _usersService = usersService;

        Roles =
        [
            new RoleOption { Value = UserRoleType.Administrator, Name = "Администратор" },
            new RoleOption { Value = UserRoleType.Director, Name = "Директор" },
            new RoleOption { Value = UserRoleType.DeputyDirector, Name = "Заместитель директора" },
            new RoleOption { Value = UserRoleType.WarehouseWorker, Name = "Работник склада" },
            new RoleOption { Value = UserRoleType.Seller, Name = "Продавец" },
            new RoleOption { Value = UserRoleType.User, Name = "Пользователь" }
        ];

        SelectedRole = Roles.FirstOrDefault(x => x.Value == UserRoleType.User);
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
            Result<List<Department>> departmentsResult = await _usersService.GetDepartmentsAsync();

            if (!departmentsResult.IsSuccess || departmentsResult.Value is null)
            {
                ErrorMessage = departmentsResult.Error;
                return;
            }

            Departments = new ObservableCollection<Department>(departmentsResult.Value);

            Result<List<AppUserListItem>> usersResult = await _usersService.GetAllAsync();

            if (!usersResult.IsSuccess || usersResult.Value is null)
            {
                ErrorMessage = usersResult.Error;
                return;
            }

            Users = new ObservableCollection<AppUserListItem>(usersResult.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task ReloadAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Result<List<Department>> departmentsResult = await _usersService.GetDepartmentsAsync();

            if (!departmentsResult.IsSuccess || departmentsResult.Value is null)
            {
                ErrorMessage = departmentsResult.Error;
                return;
            }

            Departments = new ObservableCollection<Department>(departmentsResult.Value);

            Result<List<AppUserListItem>> usersResult = await _usersService.GetAllAsync();

            if (!usersResult.IsSuccess || usersResult.Value is null)
            {
                ErrorMessage = usersResult.Error;
                return;
            }

            Users = new ObservableCollection<AppUserListItem>(usersResult.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void SelectUser(AppUserListItem user)
    {
        SelectedUser = user;

        Login = user.Login;
        FullName = user.FullName;
        Email = user.Email;
        Phone = user.Phone;
        IsBlocked = user.IsBlocked;

        SelectedRole = Roles.FirstOrDefault(x => x.Value == user.RoleType);
        SelectedDepartment = Departments.FirstOrDefault(x => x.Id == user.DepartmentId);

        ErrorMessage = null;
    }

    [RelayCommand]
    public async Task SaveAsync(string? password)
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        bool saved = false;

        try
        {
            UserBlank blank = new()
            {
                Id = SelectedUser?.Id,
                Login = Login,
                Password = password,
                FullName = FullName,
                Email = Email,
                Phone = Phone,
                RoleType = SelectedRole?.Value ?? UserRoleType.User,
                DepartmentId = SelectedDepartment?.Id,
                IsBlocked = IsBlocked
            };

            Result result = await _usersService.SaveAsync(blank);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error;
                return;
            }

            ClearForm();
            saved = true;
        }
        finally
        {
            IsBusy = false;
        }

        if (saved)
            await ReloadAsync();
    }

    [RelayCommand]
    public async Task DeleteAsync()
    {
        if (IsBusy)
            return;

        if (SelectedUser is null)
        {
            ErrorMessage = "Пользователь не выбран.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        bool deleted = false;

        try
        {
            Result result = await _usersService.DeleteAsync(SelectedUser.Id);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error;
                return;
            }

            ClearForm();
            deleted = true;
        }
        finally
        {
            IsBusy = false;
        }

        if (deleted)
            await ReloadAsync();
    }

    [RelayCommand]
    public void ClearForm()
    {
        SelectedUser = null;

        Login = string.Empty;
        FullName = string.Empty;
        Email = null;
        Phone = null;
        IsBlocked = false;

        SelectedDepartment = null;
        SelectedRole = Roles.FirstOrDefault(x => x.Value == UserRoleType.User);

        ErrorMessage = null;
    }
}
