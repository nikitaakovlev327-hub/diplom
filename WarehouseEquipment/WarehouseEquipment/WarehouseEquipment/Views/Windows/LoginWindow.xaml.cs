using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WarehouseEquipment.ViewModels;
using WarehouseEquipment.Windows;

namespace WarehouseEquipment.Views.Windows;

/// <summary>
/// Логика взаимодействия для LoginWindow.xaml
/// </summary>
public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel;

    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = _viewModel;

        Loaded += LoginWindow_Loaded;
        _viewModel.LoginSucceeded += OnLoginSucceeded;
    }

    private async void LoginWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.InitAsync();
    }

    private async void LoginButton_OnClick(object sender, RoutedEventArgs e)
    {
        string password = PasswordBox.Password;

        await _viewModel.LoginCommand.ExecuteAsync(password);
    }

    private void OnLoginSucceeded()
    {
        try
        {
            MainWindow mainWindow = App.Services.GetRequiredService<MainWindow>();

            Application.Current.MainWindow = mainWindow;
            Application.Current.ShutdownMode = ShutdownMode.OnMainWindowClose;

            mainWindow.Show();

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.ToString(),
                "Ошибка открытия главного окна",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
