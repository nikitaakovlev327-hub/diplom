using System.Reflection.Metadata;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WarehouseEquipment.ViewModels;

public class PlaceholderPage : Page
{
    public PlaceholderPage(string title, string description)
    {
        Background = new SolidColorBrush(Color.FromRgb(245, 245, 245));

        Grid grid = new()
        {
            Margin = new Thickness(24)
        };

        Border border = new()
        {
            Background = Brushes.White,
            CornerRadius = new CornerRadius(14),
            Padding = new Thickness(24),
            VerticalAlignment = VerticalAlignment.Top
        };

        StackPanel stackPanel = new();

        TextBlock titleBlock = new()
        {
            Text = title,
            FontSize = 30,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 12)
        };

        TextBlock descriptionBlock = new()
        {
            Text = description,
            FontSize = 16,
            Foreground = new SolidColorBrush(Color.FromRgb(85, 85, 85)),
            TextWrapping = TextWrapping.Wrap
        };

        stackPanel.Children.Add(titleBlock);
        stackPanel.Children.Add(descriptionBlock);

        border.Child = stackPanel;
        grid.Children.Add(border);

        Content = grid;
    }
}
