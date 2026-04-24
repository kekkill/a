using System.Collections.ObjectModel;
using System.IO;
using Client.Application.Interfaces;
using Client.Application.Models;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class EmployeesViewModel : BindableBase
{
    private readonly IEmployeesClient _employeesClient;
    private readonly IMessageBoxService _messageBoxService;
    private readonly IFileDialogService _fileDialogService;

    private EmployeeListItemModel? _selectedEmployee;
    private string _searchText = string.Empty;
    private string _editName = string.Empty;
    private string _editAge = string.Empty;
    private string _editSpeciality = string.Empty;
    private DateTime? _editEmploymentDate = DateTime.Today;
    private string? _selectedAvatarPath;
    private bool _isBusy;

    public EmployeesViewModel(
        IEmployeesClient employeesClient,
        IMessageBoxService messageBoxService,
        IFileDialogService fileDialogService)
    {
        _employeesClient = employeesClient;
        _messageBoxService = messageBoxService;
        _fileDialogService = fileDialogService;

        SearchCommand = new DelegateCommand(async () => await SearchAsync());
        NewCommand = new DelegateCommand(ClearEditor);
        SaveCommand = new DelegateCommand(async () => await SaveAsync());
        DeleteCommand = new DelegateCommand(async () => await DeleteAsync());
        SelectAvatarCommand = new DelegateCommand(SelectAvatar);
    }

    public ObservableCollection<EmployeeListItemModel> Employees { get; } = new();

    public DelegateCommand SearchCommand { get; }

    public DelegateCommand NewCommand { get; }

    public DelegateCommand SaveCommand { get; }

    public DelegateCommand DeleteCommand { get; }

    public DelegateCommand SelectAvatarCommand { get; }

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

    public EmployeeListItemModel? SelectedEmployee
    {
        get => _selectedEmployee;
        set
        {
            if (SetProperty(ref _selectedEmployee, value) && value is not null)
            {
                EditName = value.Name;
                EditAge = value.Age.ToString();
                EditSpeciality = value.Speciality;
                EditEmploymentDate = value.EmploymentDate;
                SelectedAvatarPath = null;
            }
        }
    }

    public string EditName
    {
        get => _editName;
        set => SetProperty(ref _editName, value);
    }

    public string EditAge
    {
        get => _editAge;
        set => SetProperty(ref _editAge, value);
    }

    public string EditSpeciality
    {
        get => _editSpeciality;
        set => SetProperty(ref _editSpeciality, value);
    }

    public DateTime? EditEmploymentDate
    {
        get => _editEmploymentDate;
        set => SetProperty(ref _editEmploymentDate, value);
    }

    public string? SelectedAvatarPath
    {
        get => _selectedAvatarPath;
        set
        {
            if (SetProperty(ref _selectedAvatarPath, value))
            {
                RaisePropertyChanged(nameof(SelectedAvatarFileName));
            }
        }
    }

    public string SelectedAvatarFileName =>
        string.IsNullOrWhiteSpace(SelectedAvatarPath)
            ? "No file selected"
            : Path.GetFileName(SelectedAvatarPath);

    public Task InitializeAsync()
    {
        return SearchAsync();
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

            var result = await _employeesClient.SearchAsync(new EmployeeSearchModel
            {
                Search = SearchText,
                Page = 1,
                PageSize = 100
            });

            Employees.Clear();
            foreach (var item in result.Items)
            {
                Employees.Add(item);
            }
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Employees");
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

        if (string.IsNullOrWhiteSpace(EditName))
        {
            _messageBoxService.ShowError("Employee name is required.", "Employees");
            return;
        }

        if (!int.TryParse(EditAge, out var age))
        {
            _messageBoxService.ShowError("Employee age must be a number.", "Employees");
            return;
        }

        if (string.IsNullOrWhiteSpace(EditSpeciality))
        {
            _messageBoxService.ShowError("Employee speciality is required.", "Employees");
            return;
        }

        if (!EditEmploymentDate.HasValue)
        {
            _messageBoxService.ShowError("Employment date is required.", "Employees");
            return;
        }

        try
        {
            IsBusy = true;

            var request = new SaveEmployeeModel
            {
                Name = EditName.Trim(),
                Age = age,
                Speciality = EditSpeciality.Trim(),
                EmploymentDate = EditEmploymentDate.Value.Date
            };

            EmployeeDetailsModel employee;

            if (SelectedEmployee is null)
            {
                employee = await _employeesClient.CreateAsync(request);
            }
            else
            {
                employee = await _employeesClient.UpdateAsync(SelectedEmployee.Id, request);
            }

            if (!string.IsNullOrWhiteSpace(SelectedAvatarPath))
            {
                await _employeesClient.UploadAvatarAsync(employee.Id, SelectedAvatarPath);
            }

            await SearchAsync();
            ClearEditor();

            _messageBoxService.ShowInfo("Employee saved successfully.", "Employees");
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Employees");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteAsync()
    {
        if (SelectedEmployee is null)
        {
            _messageBoxService.ShowError("Select an employee first.", "Employees");
            return;
        }

        if (!_messageBoxService.Confirm(
                $"Delete employee '{SelectedEmployee.Name}'?",
                "Employees"))
        {
            return;
        }

        try
        {
            IsBusy = true;

            await _employeesClient.DeleteAsync(SelectedEmployee.Id);

            await SearchAsync();
            ClearEditor();

            _messageBoxService.ShowInfo("Employee deleted successfully.", "Employees");
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Employees");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void SelectAvatar()
    {
        var filePath = _fileDialogService.SelectImageFile();
        if (!string.IsNullOrWhiteSpace(filePath))
        {
            SelectedAvatarPath = filePath;
        }
    }

    private void ClearEditor()
    {
        SelectedEmployee = null;
        EditName = string.Empty;
        EditAge = string.Empty;
        EditSpeciality = string.Empty;
        EditEmploymentDate = DateTime.Today;
        SelectedAvatarPath = null;
    }
}