using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Api.DTOs;
using StudentManagement.Api.Models;
using StudentManagement.Api.Services;

namespace StudentManagement.Api.Controllers;
[ApiController, Route("api/[controller]"), Authorize]
public sealed class StudentsController(IStudentService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Student>>> GetAll(CancellationToken ct) => Ok(await service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Student>> GetById(int id, CancellationToken ct)
    {
        var item = await service.GetByIdAsync(id, ct);
        return item is null ? NotFound(new { message = "Student not found." }) : Ok(item);
    }

    [HttpPost, Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Create(StudentRequest request, CancellationToken ct)
    {
        var id = await service.CreateAsync(ToStudent(request), ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id, message = "Student created." });
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Update(int id, StudentRequest request, CancellationToken ct)
        => await service.UpdateAsync(id, ToStudent(request), ct) ? NoContent() : NotFound(new { message = "Student not found." });

    [HttpDelete("{id:int}"), Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => await service.DeleteAsync(id, ct) ? NoContent() : NotFound(new { message = "Student not found." });

    private static Student ToStudent(StudentRequest r) => new()
    {
        Name = r.Name.Trim(), Email = r.Email.Trim(), DateOfBirth = r.DateOfBirth!.Value
    };
}
