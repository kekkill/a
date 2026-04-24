using System.Collections.ObjectModel;
using Client.Application.Interfaces;
using Client.Application.Models;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class TasksViewModel : BindableBase
{
    private readonly ITasksClient _tasksClient;
    private readonly IEmployeesClient _employeesClient;
    private readonly IMessageBoxService _messageBoxService;

    private TaskListItemModel? _selectedTask;
    private string _searchText = string.Empty;
    private EmployeeLookupModel? _selectedSearchEmployee;
    private string _selectedSearchStatus = "All";
    private string _selectedSearchPriority = "All";

    private string _editTitle = string.Empty;
    private string _editDescription = string.Empty;
    private DateTime? _editDueDate = DateTime.Today;
    private TaskItemStatus _editStatus = TaskItemStatus.Pending;
    private TaskItemPriority _editPriority = TaskItemPriority.Medium;
    private EmployeeLookupModel? _editEmployee;
    private bool _isBusy;

    public TasksViewModel(
        ITasksClient tasksClient,
        IEmployeesClient employeesClient,
        IMessageBoxService messageBoxService)
    {
        _tasksClient = tasksClient;
        _employeesClient = employeesClient;
        _messageBoxService = messageBoxService;

        SearchCommand = new DelegateCommand(async () => await SearchAsync());
        NewCommand = new DelegateCommand(ClearEditor);
        SaveCommand = new DelegateCommand(async () => await SaveAsync());
        DeleteCommand = new DelegateCommand(async () => await DeleteAsync());

        SearchStatusOptions = new[]
        {
            "All",
            "Pending",
            "InProgress",
            "Completed"
        };

        SearchPriorityOptions = new[]
        {
            "All",
            "Low",
            "Medium",
            "High"
        };

        StatusOptions = Enum.GetValues<TaskItemStatus>().ToArray();
        PriorityOptions = Enum.GetValues<TaskItemPriority>().ToArray();
    }

    public ObservableCollection<TaskListItemModel> Tasks { get; } = new();

    public ObservableCollection<EmployeeLookupModel> EmployeeOptions { get; } = new();

    public ObservableCollection<EmployeeLookupModel> SearchEmployeeOptions { get; } = new();

    public IReadOnlyCollection<string> SearchStatusOptions { get; }

    public IReadOnlyCollection<string> SearchPriorityOptions { get; }

    public IReadOnlyCollection<TaskItemStatus> StatusOptions { get; }

    public IReadOnlyCollection<TaskItemPriority> PriorityOptions { get; }

    public DelegateCommand SearchCommand { get; }

    public DelegateCommand NewCommand { get; }

    public DelegateCommand SaveCommand { get; }

    public DelegateCommand DeleteCommand { get; }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public EmployeeLookupModel? SelectedSearchEmployee
    {
        get => _selectedSearchEmployee;
        set => SetProperty(ref _selectedSearchEmployee, value);
    }

    public string SelectedSearchStatus
    {
        get => _selectedSearchStatus;
        set => SetProperty(ref _selectedSearchStatus, value);
    }

    public string SelectedSearchPriority
    {
        get => _selectedSearchPriority;
        set => SetProperty(ref _selectedSearchPriority, value);
    }

    public TaskListItemModel? SelectedTask
    {
        get => _selectedTask;
        set
        {
            if (SetProperty(ref _selectedTask, value) && value is not null)
            {
                EditTitle = value.Title;
                EditDescription = value.Description ?? string.Empty;
                EditDueDate = value.DueDate;
                EditStatus = value.Status;
                EditPriority = value.Priority;
                EditEmployee = EmployeeOptions.FirstOrDefault(x => x.Id == value.EmployeeId);
            }
        }
    }

    public string EditTitle
    {
        get => _editTitle;
        set => SetProperty(ref _editTitle, value);
    }

    public string EditDescription
    {
        get => _editDescription;
        set => SetProperty(ref _editDescription, value);
    }

    public DateTime? EditDueDate
    {
        get => _editDueDate;
        set => SetProperty(ref _editDueDate, value);
    }

    public TaskItemStatus EditStatus
    {
        get => _editStatus;
        set => SetProperty(ref _editStatus, value);
    }

    public TaskItemPriority EditPriority
    {
        get => _editPriority;
        set => SetProperty(ref _editPriority, value);
    }

    public EmployeeLookupModel? EditEmployee
    {
        get => _editEmployee;
        set => SetProperty(ref _editEmployee, value);
    }

    public async Task InitializeAsync()
    {
        await LoadEmployeesAsync();
        await SearchAsync();
    }

    private async Task LoadEmployeesAsync()
    {
        var employees = await _employeesClient.GetLookupAsync();

        EmployeeOptions.Clear();
        foreach (var employee in employees)
        {
            EmployeeOptions.Add(employee);
        }

        SearchEmployeeOptions.Clear();
        SearchEmployeeOptions.Add(new EmployeeLookupModel
        {
            Id = 0,
            Name = "All employees"
        });

        foreach (var employee in employees)
        {
            SearchEmployeeOptions.Add(employee);
        }

        SelectedSearchEmployee ??= SearchEmployeeOptions.FirstOrDefault();
        EditEmployee ??= EmployeeOptions.FirstOrDefault();
    }

    private async Task SearchAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;

            var result = await _tasksClient.SearchAsync(new TaskSearchModel
            {
                Search = SearchText,
                EmployeeId = SelectedSearchEmployee is { Id: > 0 } ? SelectedSearchEmployee.Id : null,
                Status = ParseStatus(SelectedSearchStatus),
                Priority = ParsePriority(SelectedSearchPriority),
                Page = 1,
                PageSize = 100
            });

            Tasks.Clear();
            foreach (var item in result.Items)
            {
                Tasks.Add(item);
            }
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Tasks");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SaveAsync()
    {
        if (IsBusy)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(EditTitle))
        {
            _messageBoxService.ShowError("Task title is required.", "Tasks");
            return;
        }

        if (EditEmployee is null)
        {
            _messageBoxService.ShowError("Select an employee for the task.", "Tasks");
            return;
        }

        try
        {
            IsBusy = true;

            var request = new SaveTaskModel
            {
                Title = EditTitle.Trim(),
                Description = string.IsNullOrWhiteSpace(EditDescription) ? null : EditDescription.Trim(),
                DueDate = EditDueDate?.Date,
                Status = EditStatus,
                Priority = EditPriority,
                EmployeeId = EditEmployee.Id
            };

            if (SelectedTask is null)
            {
                await _tasksClient.CreateAsync(request);
            }
            else
            {
                await _tasksClient.UpdateAsync(SelectedTask.Id, request);
            }

            await SearchAsync();
            ClearEditor();

            _messageBoxService.ShowInfo("Task saved successfully.", "Tasks");
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Tasks");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteAsync()
    {
        if (SelectedTask is null)
        {
            _messageBoxService.ShowError("Select a task first.", "Tasks");
            return;
        }

        if (!_messageBoxService.Confirm(
                $"Delete task '{SelectedTask.Title}'?",
                "Tasks"))
        {
            return;
        }

        try
        {
            IsBusy = true;

            await _tasksClient.DeleteAsync(SelectedTask.Id);

            await SearchAsync();
            ClearEditor();

            _messageBoxService.ShowInfo("Task deleted successfully.", "Tasks");
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Tasks");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ClearEditor()
    {
        SelectedTask = null;
        EditTitle = string.Empty;
        EditDescription = string.Empty;
        EditDueDate = DateTime.Today;
        EditStatus = TaskItemStatus.Pending;
        EditPriority = TaskItemPriority.Medium;
        EditEmployee = EmployeeOptions.FirstOrDefault();
    }

    private static TaskItemStatus? ParseStatus(string? value)
    {
        return value switch
        {
            "Pending" => TaskItemStatus.Pending,
            "InProgress" => TaskItemStatus.InProgress,
            "Completed" => TaskItemStatus.Completed,
            _ => null
        };
    }

    private static TaskItemPriority? ParsePriority(string? value)
    {
        return value switch
        {
            "Low" => TaskItemPriority.Low,
            "Medium" => TaskItemPriority.Medium,
            "High" => TaskItemPriority.High,
            _ => null
        };
    }
}