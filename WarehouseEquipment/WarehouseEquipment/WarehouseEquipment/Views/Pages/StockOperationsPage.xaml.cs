using Domain.Stock;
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
    /// Логика взаимодействия для StockOperationsPage.xaml
    /// </summary>
    public partial class StockOperationsPage : Page
    {
        private readonly StockOperationsViewModel _viewModel;

        public StockOperationsPage(StockOperationsViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = _viewModel;

            Loaded += async (_, _) => await _viewModel.LoadAsync();
        }

        private void DataGrid_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_viewModel.SelectedStockOperation is StockOperation operation)
                _viewModel.SelectStockOperationCommand.Execute(operation);
        }
    }
}
