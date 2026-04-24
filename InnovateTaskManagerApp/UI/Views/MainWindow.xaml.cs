using System.Windows;
using Client.UI.ViewModels;

namespace Client.UI.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        Loaded += async (_, _) => await viewModel.InitializeAsync();
        viewModel.RequestClose += () => Close();
    }
}