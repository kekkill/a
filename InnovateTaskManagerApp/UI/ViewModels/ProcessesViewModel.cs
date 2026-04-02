using System.Collections.ObjectModel;
using Client.Resources;
using InnovateTaskManagerApp.Application.Commands;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using InnovateTaskManagerApp.Application.Session;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class ProcessesViewModel : BindableBase
    {
        private readonly IProcessesClient _processesClient;
        private readonly AuthSession _session;

        private ProcessResponse? _selectedProcess;
        private string _newName = string.Empty;
        private string _newDescription = string.Empty;
        private string _editName = string.Empty;
        private string _editDescription = string.Empty;
        private string _statusText = ComfortLocalization.Get("Processes_Status_Ready");
        private bool _isBusy;

        public ProcessesViewModel(IProcessesClient processesClient, AuthSession session)
        {
            _processesClient = processesClient;
            _session = session ?? throw new ArgumentNullException(nameof(session));

            Processes = new ObservableCollection<ProcessResponse>();
            SelectedProcessTasks = new ObservableCollection<ProcessTaskResponse>();

            RefreshCommand = new AsyncDelegateCommand(ExecuteRefreshAsync, CanExecuteCommands);
            CreateCommand = new AsyncDelegateCommand(ExecuteCreateAsync, CanExecuteCommands);
            UpdateCommand = new AsyncDelegateCommand(ExecuteUpdateAsync, CanExecuteCommands);
            DeleteCommand = new AsyncDelegateCommand(ExecuteDeleteAsync, CanExecuteCommands);
            ClearSelectionCommand = new AsyncDelegateCommand(ExecuteClearSelectionAsync, CanExecuteCommands);
        }

        public ObservableCollection<ProcessResponse> Processes { get; }
        public ObservableCollection<ProcessTaskResponse> SelectedProcessTasks { get; }

        public ProcessResponse? SelectedProcess
        {
            get => _selectedProcess;
            set
            {
                bool changed = SetProperty(ref _selectedProcess, value);
                if (changed)
                {
                    FillEditFieldsFromSelectedProcess();
                    RefreshSelectedProcessTasks();
                }
            }
        }

        public string NewName
        {
            get => _newName;
            set => SetProperty(ref _newName, value);
        }

        public string NewDescription
        {
            get => _newDescription;
            set => SetProperty(ref _newDescription, value);
        }

        public string EditName
        {
            get => _editName;
            set => SetProperty(ref _editName, value);
        }

        public string EditDescription
        {
            get => _editDescription;
            set => SetProperty(ref _editDescription, value);
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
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

        public string CurrentRoleText => _session.CurrentRole ?? ComfortLocalization.Get("Common_Unknown");

        public bool HasSelectedProcess => SelectedProcess != null;

        public bool CanManageProcesses =>
            string.Equals(_session.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);

        public bool CanEditSelectedProcess => CanManageProcesses && SelectedProcess != null;

        public AsyncDelegateCommand RefreshCommand { get; }
        public AsyncDelegateCommand CreateCommand { get; }
        public AsyncDelegateCommand UpdateCommand { get; }
        public AsyncDelegateCommand DeleteCommand { get; }
        public AsyncDelegateCommand ClearSelectionCommand { get; }

        private bool CanExecuteCommands()
        {
            return !IsBusy;
        }

        private async Task ExecuteRefreshAsync()
        {
            try
            {
                IsBusy = true;
                StatusText = ComfortLocalization.Get("Processes_Status_Loading");

                await LoadAllDataAsync();

                StatusText = string.Format(
                    ComfortLocalization.Get("Processes_Status_Loaded"),
                    Processes.Count);
            }
            catch (Exception ex)
            {
                StatusText = $"{ComfortLocalization.Get("Common_LoadFailed")} {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ExecuteCreateAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NewName))
                {
                    StatusText = ComfortLocalization.Get("Processes_Status_NameRequired");
                    return;
                }

                IsBusy = true;

                CreateProcessRequest request = new()
                {
                    Name = NewName.Trim(),
                    Description = NormalizeOptionalText(NewDescription)
                };

                ProcessResponse created = await _processesClient.Create(request);

                ResetCreateFields();
                await LoadAllDataAsync(created.Id);

                StatusText = $"{ComfortLocalization.Get("Processes_Status_Created")}{Environment.NewLine}Id = {created.Id}";
            }
            catch (Exception ex)
            {
                StatusText = $"{ComfortLocalization.Get("Common_CreateFailed")} {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ExecuteUpdateAsync()
        {
            try
            {
                if (SelectedProcess == null)
                {
                    StatusText = ComfortLocalization.Get("Processes_Status_SelectFirst");
                    return;
                }

                if (string.IsNullOrWhiteSpace(EditName))
                {
                    StatusText = ComfortLocalization.Get("Processes_Status_NameRequired");
                    return;
                }

                IsBusy = true;

                int processId = SelectedProcess.Id;

                UpdateProcessRequest request = new()
                {
                    Name = EditName.Trim(),
                    Description = NormalizeOptionalText(EditDescription)
                };

                await _processesClient.Update(processId, request);
                await LoadAllDataAsync(processId);

                StatusText = $"{ComfortLocalization.Get("Processes_Status_Updated")}{Environment.NewLine}Id = {processId}";
            }
            catch (Exception ex)
            {
                StatusText = $"{ComfortLocalization.Get("Common_UpdateFailed")} {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ExecuteDeleteAsync()
        {
            try
            {
                if (SelectedProcess == null)
                {
                    StatusText = ComfortLocalization.Get("Processes_Status_SelectFirst");
                    return;
                }

                IsBusy = true;

                int id = SelectedProcess.Id;

                await _processesClient.Delete(id);
                await LoadAllDataAsync();

                StatusText = $"{ComfortLocalization.Get("Processes_Status_Deleted")}{Environment.NewLine}Id = {id}";
            }
            catch (Exception ex)
            {
                StatusText = $"{ComfortLocalization.Get("Common_DeleteFailed")} {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private Task ExecuteClearSelectionAsync()
        {
            SelectedProcess = null;
            StatusText = ComfortLocalization.Get("Common_SelectionCleared");
            return Task.CompletedTask;
        }

        private async Task LoadAllDataAsync(int? processIdToReselect = null)
        {
            int? selectedProcessId = processIdToReselect;

            if (!selectedProcessId.HasValue && SelectedProcess != null)
            {
                selectedProcessId = SelectedProcess.Id;
            }

            List<ProcessResponse> items = await _processesClient.GetMyProcesses();
            ReplaceCollection(Processes, items);

            SelectedProcess = null;

            if (selectedProcessId.HasValue)
            {
                ProcessResponse? processToSelect = Processes.FirstOrDefault(x => x.Id == selectedProcessId.Value);
                if (processToSelect != null)
                {
                    SelectedProcess = processToSelect;
                }
            }
        }

        private void FillEditFieldsFromSelectedProcess()
        {
            if (SelectedProcess == null)
            {
                ResetEditFields();
                RaiseViewStateProperties();
                return;
            }

            EditName = SelectedProcess.Name;
            EditDescription = SelectedProcess.Description ?? string.Empty;
            RaiseViewStateProperties();
        }

        private void RefreshSelectedProcessTasks()
        {
            if (SelectedProcess == null)
            {
                SelectedProcessTasks.Clear();
                return;
            }

            ReplaceCollection(SelectedProcessTasks, SelectedProcess.Tasks);
        }

        private void ResetCreateFields()
        {
            NewName = string.Empty;
            NewDescription = string.Empty;
        }

        private void ResetEditFields()
        {
            EditName = string.Empty;
            EditDescription = string.Empty;
            SelectedProcessTasks.Clear();
        }

        private static string? NormalizeOptionalText(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            return text.Trim();
        }

        private void RaiseCommands()
        {
            RefreshCommand.RaiseCanExecuteChanged();
            CreateCommand.RaiseCanExecuteChanged();
            UpdateCommand.RaiseCanExecuteChanged();
            DeleteCommand.RaiseCanExecuteChanged();
            ClearSelectionCommand.RaiseCanExecuteChanged();

            RaiseViewStateProperties();
        }

        private void RaiseViewStateProperties()
        {
            RaisePropertyChanged(nameof(HasSelectedProcess));
            RaisePropertyChanged(nameof(CanManageProcesses));
            RaisePropertyChanged(nameof(CanEditSelectedProcess));
            RaisePropertyChanged(nameof(CurrentRoleText));
        }

        private static void ReplaceCollection<T>(ObservableCollection<T> collection, IEnumerable<T> items)
        {
            collection.Clear();
            foreach (T item in items)
            {
                collection.Add(item);
            }
        }
    }
}