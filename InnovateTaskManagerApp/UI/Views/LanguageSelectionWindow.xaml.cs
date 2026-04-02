using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Client.Resources;
using InnovateTaskManagerApp.Application.Interfaces;
using WpfApplication = System.Windows.Application;

namespace InnovateTaskManagerApp.UI.Views
{
    public partial class LanguageSelectionWindow : Window
    {
        private readonly IWindowService _windowService;

        public LanguageSelectionWindow(IWindowService windowService)
        {
            InitializeComponent();
            _windowService = windowService;

            string cultureName = (Strings.Culture ?? CultureInfo.CurrentUICulture).Name;
            LanguageComboBox.SelectedIndex =
                cultureName.StartsWith("ru", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        }

        private void ApplyButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (LanguageComboBox.SelectedItem is not ComboBoxItem selectedItem ||
                selectedItem.Tag is not string cultureName)
            {
                return;
            }

            LocalizationManager.Apply(cultureName);

            LoginWindow loginWindow = _windowService.Show<LoginWindow>();
            WpfApplication.Current.MainWindow = loginWindow;

            _windowService.Close<LanguageSelectionWindow>();
        }

        private void CancelButton_OnClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}