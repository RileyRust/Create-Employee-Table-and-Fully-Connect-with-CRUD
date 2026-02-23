using Back_EndAPI.Data;
using Back_EndAPI.Services;
using ClassLibrary.DTOs;
using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace Back_EndAPI.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _db;

    public EmployeeService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<EmployeeDTO>> GetAll()
    {
        return await _db.Employees
            .AsNoTracking()
            .OrderBy(e => e.LastName).ThenBy(e => e.FirstName)
            .Select(ToDto)
            .ToListAsync();
    }

    public async Task<EmployeeDTO?> Get(Guid id)
    {
        return await _db.Employees
            .AsNoTracking()
            .Where(e => e.EmployeeId == id)
            .Select(ToDto)
            .FirstOrDefaultAsync();
    }

    public async Task<EmployeeDTO> Create(NewEmployeeDTO dto)
    {
        var entity = new EmployeeEntity
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.Trim().ToLower(),
            Phone = dto.Phone?.Trim(),
            JobTitle = dto.JobTitle?.Trim(),
            Salary = dto.Salary,
            HireDate = dto.HireDate ?? DateTime.UtcNow.Date,
            IsActive = dto.IsActive ?? true
        };

        _db.Employees.Add(entity);
        await _db.SaveChangesAsync();

        // re-fetch to include DB-generated defaults (id/created_at/etc)
        var created = await Get(entity.EmployeeId);
        return created!;
    }

    public async Task<bool> Update(Guid id, UpdateEmployeeDTO dto)
    {
        var entity = await _db.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);
        if (entity is null) return false;

        entity.FirstName = dto.FirstName.Trim();
        entity.LastName = dto.LastName.Trim();
        entity.Email = dto.Email.Trim().ToLower();
        entity.Phone = dto.Phone?.Trim();
        entity.JobTitle = dto.JobTitle?.Trim();
        entity.Salary = dto.Salary;
        entity.HireDate = dto.HireDate.Date;
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        var entity = await _db.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);
        if (entity is null) return false;

        _db.Employees.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }

    private static EmployeeDTO ToDto(EmployeeEntity e) =>
        new(
            e.EmployeeId,
            e.FirstName,
            e.LastName,
            e.Email,
            e.Phone,
            e.JobTitle,
            e.Salary,
            e.HireDate,
            e.IsActive,
            e.CreatedAt,
            e.UpdatedAt
        );
}