using System.Windows;
using System.Windows.Controls;
using LoginViewModel = InnovateTaskManagerApp.UI.ViewModels.LoginViewModel;

namespace InnovateTaskManagerApp.UI.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public LoginWindow(LoginViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = _viewModel;
        }

        private void PasswordBox_OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordBox? box = sender as PasswordBox;
            if (box == null)
            {
                return;
            }

            _viewModel.Password = box.Password;
        }
    }
}