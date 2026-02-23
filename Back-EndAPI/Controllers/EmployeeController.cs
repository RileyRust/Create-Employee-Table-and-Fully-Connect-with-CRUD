using Back_EndAPI.Services;
using ClassLibrary.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Back_EndAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeeController(IEmployeeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeDTO>>> GetAll()
        => Ok(await _service.GetAll());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EmployeeDTO>> Get(Guid id)
    {
        var employee = await _service.Get(id);
        return employee is null ? NotFound() : Ok(employee);
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeDTO>> Create([FromBody] NewEmployeeDTO dto)
    {
        try
        {
            var created = await _service.Create(dto);
            return CreatedAtAction(nameof(Get), new { id = created.EmployeeId }, created);
        }
        catch (DbUpdateException)
        {
            // likely unique email violation
            return Conflict("An employee with that email already exists.");
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmployeeDTO dto)
    {
        try
        {
            var ok = await _service.Update(id, dto);
            return ok ? NoContent() : NotFound();
        }
        catch (DbUpdateException)
        {
            return Conflict("Update failed (possible duplicate email).");
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ok = await _service.Delete(id);
        return ok ? NoContent() : NotFound();
    }
}