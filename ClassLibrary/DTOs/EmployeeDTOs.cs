namespace ClassLibrary.DTOs;

public record EmployeeDTO(
    Guid EmployeeId,
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? JobTitle,
    decimal? Salary,
    DateTime HireDate,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record NewEmployeeDTO(
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? JobTitle,
    decimal? Salary,
    DateTime? HireDate,
    bool? IsActive
);

public record UpdateEmployeeDTO(
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? JobTitle,
    decimal? Salary,
    DateTime HireDate,
    bool IsActive
);