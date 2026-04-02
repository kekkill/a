using System.Collections.ObjectModel;
using Client.Resources;
using InnovateTaskManagerApp.Application.Commands;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class PrioritiesViewModel : BindableBase
    {
        private readonly IPrioritiesClient _prioritiesClient;

        private string _newPriorityName = string.Empty;
        private int _newPriorityLevel = 1;
        private string _statusMessage = string.Empty;
        private PriorityResponse? _selectedPriority;
        private bool _isBusy;

        public PrioritiesViewModel(IPrioritiesClient prioritiesClient)
        {
            _prioritiesClient = prioritiesClient;

            LoadCommand = new AsyncDelegateCommand(LoadAsync, CanExecuteCommands);
            CreateCommand = new AsyncDelegateCommand(CreateAsync, CanExecuteCommands);
        }

        public ObservableCollection<PriorityResponse> Priorities { get; } = new();

        public string NewPriorityName
        {
            get => _newPriorityName;
            set => SetProperty(ref _newPriorityName, value);
        }

        public int NewPriorityLevel
        {
            get => _newPriorityLevel;
            set => SetProperty(ref _newPriorityLevel, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public PriorityResponse? SelectedPriority
        {
            get => _selectedPriority;
            set => SetProperty(ref _selectedPriority, value);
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

        public AsyncDelegateCommand LoadCommand { get; }
        public AsyncDelegateCommand CreateCommand { get; }

        private bool CanExecuteCommands()
        {
            return !IsBusy;
        }

        public async Task LoadAsync()
        {
            try
            {
                IsBusy = true;
                StatusMessage = ComfortLocalization.Get("Priorities_Status_Loading");

                var items = await _prioritiesClient.GetAll();

                Priorities.Clear();
                foreach (PriorityResponse item in items)
                {
                    Priorities.Add(item);
                }

                StatusMessage = ComfortLocalization.Get("Priorities_Status_Loaded");
            }
            catch (Exception ex)
            {
                StatusMessage = $"{ComfortLocalization.Get("Common_LoadFailed")} {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task CreateAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NewPriorityName))
                {
                    StatusMessage = ComfortLocalization.Get("Priorities_Status_NameRequired");
                    return;
                }

                IsBusy = true;
                StatusMessage = string.Empty;

                CreatePriorityRequest request = new()
                {
                    Name = NewPriorityName.Trim(),
                    Level = NewPriorityLevel
                };

                PriorityResponse created = await _prioritiesClient.Create(request);

                Priorities.Add(created);
                NewPriorityName = string.Empty;
                NewPriorityLevel = 1;

                StatusMessage = ComfortLocalization.Get("Priorities_Status_Created");
            }
            catch (Exception ex)
            {
                StatusMessage = $"{ComfortLocalization.Get("Common_CreateFailed")} {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void RaiseCommands()
        {
            LoadCommand.RaiseCanExecuteChanged();
            CreateCommand.RaiseCanExecuteChanged();
        }
    }
}