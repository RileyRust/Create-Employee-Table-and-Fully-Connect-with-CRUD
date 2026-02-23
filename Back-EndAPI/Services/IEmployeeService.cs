using ClassLibrary.DTOs;

namespace Back_EndAPI.Services;

public interface IEmployeeService
{
    Task<List<EmployeeDTO>> GetAll();
    Task<EmployeeDTO?> Get(Guid id);
    Task<EmployeeDTO> Create(NewEmployeeDTO dto);
    Task<bool> Update(Guid id, UpdateEmployeeDTO dto);
    Task<bool> Delete(Guid id);
}