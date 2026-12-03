using StudentManagement.Api.Data;
using StudentManagement.Api.Models;
namespace StudentManagement.Api.Services;

public interface IStudentService
{
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct = default);
    Task<Student?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<int> CreateAsync(Student? student, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, Student? student, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
public sealed class StudentService(IStudentRepository repo) : IStudentService
{
    public Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct = default) => repo.GetAllAsync(ct);
    public Task<Student?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        return repo.GetByIdAsync(id, ct);
    }
    public Task<int> CreateAsync(Student? s, CancellationToken ct = default)
    {
        Validate(s); return repo.CreateAsync(s!, ct);
    }
    public Task<bool> UpdateAsync(int id, Student? s, CancellationToken ct = default)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        Validate(s); s!.Id = id; return repo.UpdateAsync(s, ct);
    }
    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        return repo.DeleteAsync(id, ct);
    }
    private static void Validate(Student? s)
    {
        if (s is null) throw new ArgumentNullException(nameof(s));
        if (string.IsNullOrWhiteSpace(s.Name) || s.Name.Trim().Length < 2) throw new ArgumentException("Name must contain at least two characters.");
        if (string.IsNullOrWhiteSpace(s.Email) || !s.Email.Contains('@')) throw new ArgumentException("A valid email is required.");
        if (s.DateOfBirth == default || s.DateOfBirth.Date > DateTime.UtcNow.Date) throw new ArgumentException("A valid date of birth is required.");
    }
}
