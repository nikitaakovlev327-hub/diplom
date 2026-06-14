using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Services.Auth;
using Domain.Users;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthService _authService;

    public event Action? LoginSucceeded;

    [ObservableProperty]
    private string login = string.Empty;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task InitAsync()
    {
        await _authService.EnsureDefaultAdminAsync();
    }

    [RelayCommand]
    private async Task LoginAsync(string? password)
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            LoginBlank blank = new()
            {
                Login = Login,
                Password = password ?? string.Empty
            };

            Result result = await _authService.LoginAsync(blank);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error;
                return;
            }

            LoginSucceeded?.Invoke();
        }
        finally
        {
            IsBusy = false;
        }
    }
}
