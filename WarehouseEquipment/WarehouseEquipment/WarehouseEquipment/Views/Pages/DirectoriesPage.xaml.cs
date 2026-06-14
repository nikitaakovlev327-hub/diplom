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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WarehouseEquipment.Views.Pages
{
    /// <summary>
    /// Логика взаимодействия для DirectoriesPage.xaml
    /// </summary>
    public partial class DirectoriesPage : Page
    {
            public DirectoriesPage()
            {
                InitializeComponent();
            }

            private void DepartmentsButton_OnClick(object sender, System.Windows.RoutedEventArgs e)
            {
                NavigationService?.Navigate(App.Services.GetRequiredService<DepartmentsPage>());
            }

            private void WarehousesButton_OnClick(object sender, System.Windows.RoutedEventArgs e)
            {
                NavigationService?.Navigate(App.Services.GetRequiredService<WarehousesPage>());
            }

            private void CategoriesButton_OnClick(object sender, System.Windows.RoutedEventArgs e)
            {
                NavigationService?.Navigate(App.Services.GetRequiredService<CategoriesPage>());
            }

            private void ManufacturersButton_OnClick(object sender, System.Windows.RoutedEventArgs e)
            {
                NavigationService?.Navigate(App.Services.GetRequiredService<ManufacturersPage>());
            }

            private void SuppliersButton_OnClick(object sender, System.Windows.RoutedEventArgs e)
            {
                NavigationService?.Navigate(App.Services.GetRequiredService<SuppliersPage>());
            }

            private void UsersButton_OnClick(object sender, System.Windows.RoutedEventArgs e)
            {
                NavigationService?.Navigate(App.Services.GetRequiredService<UsersPage>());
            }
     }
}
