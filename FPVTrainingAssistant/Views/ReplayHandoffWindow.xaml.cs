using System.Windows;
using FPVTrainingAssistant.ViewModels;

namespace FPVTrainingAssistant.Views;

public partial class ReplayHandoffWindow : Window
{
    public ReplayHandoffWindow(ReplayHandoffViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
