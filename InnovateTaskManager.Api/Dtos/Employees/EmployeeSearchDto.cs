namespace Api.Dtos.Employees;

public sealed class EmployeeSearchDto
{
    public string? Search { get; set; }

    public int? AgeFrom { get; set; }

    public int? AgeTo { get; set; }

    public DateTime? EmploymentDateFrom { get; set; }

    public DateTime? EmploymentDateTo { get; set; }

    public string? SortBy { get; set; } = "name";

    public bool SortDescending { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}