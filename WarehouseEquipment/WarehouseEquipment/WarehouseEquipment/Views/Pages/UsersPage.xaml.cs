using Domain.Departments;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using WarehouseEquipment.ViewModels;

namespace WarehouseEquipment.Views.Pages
{
    /// <summary>
    /// Логика взаимодействия для UsersPage.xaml
    /// </summary>
    public partial class UsersPage : Page
    {
        private readonly UsersViewModel _viewModel;

        public UsersPage(UsersViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = _viewModel;

            Loaded += async (_, _) => await _viewModel.LoadAsync();
        }

        private void DataGrid_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_viewModel.SelectedUser is AppUserListItem user)
                _viewModel.SelectUserCommand.Execute(user);
        }

        private async void SaveButton_OnClick(object sender, RoutedEventArgs e)
        {
            await _viewModel.SaveCommand.ExecuteAsync(PasswordBox.Password);

            if (string.IsNullOrWhiteSpace(_viewModel.ErrorMessage))
                PasswordBox.Clear();
        }

        private void ClearButton_OnClick(object sender, RoutedEventArgs e)
        {
            _viewModel.ClearFormCommand.Execute(null);
            PasswordBox.Clear();
        }
    }
}
