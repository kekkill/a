using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.Employees;

public sealed class CreateEmployeeDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(18, 100)]
    public int Age { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Speciality { get; set; } = string.Empty;

    [Required]
    public DateTime EmploymentDate { get; set; }
}