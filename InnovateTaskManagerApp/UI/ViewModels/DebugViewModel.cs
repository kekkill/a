using Client.Resources;
using InnovateTaskManagerApp.Application.Commands;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Services;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class DebugViewModel : BindableBase
    {
        private readonly SystemClient _systemClient;
        private readonly IAuthClient _authClient;

        private string _outputText = string.Empty;
        private bool _isBusy;

        public DebugViewModel(SystemClient systemClient, IAuthClient authClient)
        {
            _systemClient = systemClient;
            _authClient = authClient;

            PingCommand = new AsyncDelegateCommand(ExecutePingAsync, CanExecuteCommands);
            MeCommand = new AsyncDelegateCommand(ExecuteMeAsync, CanExecuteCommands);
        }

        public string OutputText
        {
            get => _outputText;
            set => SetProperty(ref _outputText, value);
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

        public AsyncDelegateCommand PingCommand { get; }
        public AsyncDelegateCommand MeCommand { get; }

        private bool CanExecuteCommands()
        {
            return !IsBusy;
        }

        private async Task ExecutePingAsync()
        {
            try
            {
                IsBusy = true;

                OutputText = ComfortLocalization.Get("Debug_Output_PingCalling");

                var ping = await _systemClient.Ping();

                OutputText =
                    $"{ComfortLocalization.Get("Debug_Output_Message")}: {ping.Message}{Environment.NewLine}" +
                    $"{ComfortLocalization.Get("Debug_Output_ServerTimeUtc")}: {ping.ServerTimeUtc:O}";
            }
            catch (Exception ex)
            {
                OutputText = $"{ComfortLocalization.Get("Common_ErrorPrefix")} {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ExecuteMeAsync()
        {
            try
            {
                IsBusy = true;

                OutputText = ComfortLocalization.Get("Debug_Output_MeCalling");

                var me = await _authClient.GetMe();

                OutputText =
                    $"{ComfortLocalization.Get("Debug_Output_UserId")}: {me.UserId}{Environment.NewLine}" +
                    $"{ComfortLocalization.Get("Debug_Output_UserName")}: {me.UserName}{Environment.NewLine}" +
                    $"{ComfortLocalization.Get("Debug_Output_Role")}: {me.Role}";
            }
            catch (Exception ex)
            {
                OutputText = $"{ComfortLocalization.Get("Common_ErrorPrefix")} {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void RaiseCommands()
        {
            PingCommand.RaiseCanExecuteChanged();
            MeCommand.RaiseCanExecuteChanged();
        }
    }
}