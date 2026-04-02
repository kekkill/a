using Client.Resources;
using InnovateTaskManagerApp.Application.Commands;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using InnovateTaskManagerApp.UI.Views;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class RegisterViewModel : BindableBase
    {
        private readonly IAuthClient _authClient;
        private readonly IWindowService _windowService;

        private string _userName = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _errorText = string.Empty;
        private bool _isBusy;

        public RegisterViewModel(IAuthClient authClient, IWindowService windowService)
        {
            _authClient = authClient;
            _windowService = windowService;

            RegisterCommand = new AsyncDelegateCommand(ExecuteRegisterAsync, CanExecuteCommands);
            BackToLoginCommand = new AsyncDelegateCommand(ExecuteBackToLoginAsync, CanExecuteCommands);
        }

        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public string ErrorText
        {
            get => _errorText;
            set => SetProperty(ref _errorText, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    RaiseCommands();
                }
            }
        }

        public AsyncDelegateCommand RegisterCommand { get; }
        public AsyncDelegateCommand BackToLoginCommand { get; }

        private bool CanExecuteCommands()
        {
            return !IsBusy;
        }

        private async Task ExecuteRegisterAsync()
        {
            try
            {
                ErrorText = string.Empty;

                if (string.IsNullOrWhiteSpace(UserName))
                {
                    ErrorText = ComfortLocalization.Get("Register_Error_UserNameRequired");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Password))
                {
                    ErrorText = ComfortLocalization.Get("Register_Error_PasswordRequired");
                    return;
                }

                if (Password != ConfirmPassword)
                {
                    ErrorText = ComfortLocalization.Get("Register_Error_PasswordMismatch");
                    return;
                }

                IsBusy = true;

                RegisterRequest request = new RegisterRequest
                {
                    UserName = UserName.Trim(),
                    Password = Password
                };

                await _authClient.Register(request);

                _windowService.Show<LoginWindow>();
                _windowService.Close<RegisterWindow>();
            }
            catch (Exception ex)
            {
                ErrorText = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private Task ExecuteBackToLoginAsync()
        {
            _windowService.Show<LoginWindow>();
            _windowService.Close<RegisterWindow>();
            return Task.CompletedTask;
        }

        private void RaiseCommands()
        {
            RegisterCommand.RaiseCanExecuteChanged();
            BackToLoginCommand.RaiseCanExecuteChanged();
        }
    }
}