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
    /// Логика взаимодействия для ReportsPage.xaml
    /// </summary>
    public partial class ReportsPage : Page
    {
        private readonly ReportsViewModel _viewModel;

        public ReportsPage(ReportsViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = _viewModel;

            Loaded += async (_, _) => await _viewModel.LoadAsync();
        }

        private async void ExportButton_OnClick(object sender, System.Windows.RoutedEventArgs e)
        {
            Microsoft.Win32.SaveFileDialog dialog = new()
            {
                Title = "Сохранить отчет",
                Filter = "Excel файл (*.xlsx)|*.xlsx",
                FileName = $"Отчет_склад_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            bool? result = dialog.ShowDialog();

            if (result != true)
                return;

            await _viewModel.ExportCommand.ExecuteAsync(dialog.FileName);
        }
    }
}
