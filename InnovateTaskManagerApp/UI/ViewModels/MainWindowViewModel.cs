using Client.Application.Interfaces;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class MainWindowViewModel : BindableBase
{
    private readonly ISessionService _sessionService;
    private readonly IWindowService _windowService;

    public MainWindowViewModel(
        ISessionService sessionService,
        IWindowService windowService,
        EmployeesViewModel employees,
        TasksViewModel tasks)
    {
        _sessionService = sessionService;
        _windowService = windowService;

        Employees = employees;
        Tasks = tasks;

        LogoutCommand = new DelegateCommand(ExecuteLogout);
    }

    public event Action? RequestClose;

    public EmployeesViewModel Employees { get; }

    public TasksViewModel Tasks { get; }

    public string CurrentUserEmail => _sessionService.Email ?? string.Empty;

    public DelegateCommand LogoutCommand { get; }

    public async Task InitializeAsync()
    {
        await Employees.InitializeAsync();
        await Tasks.InitializeAsync();
        RaisePropertyChanged(nameof(CurrentUserEmail));
    }

    private void ExecuteLogout()
    {
        _sessionService.Clear();
        _windowService.OpenLoginWindow();
        RequestClose?.Invoke();
    }
}