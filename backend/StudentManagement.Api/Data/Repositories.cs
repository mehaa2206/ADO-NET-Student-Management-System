using Microsoft.Data.SqlClient;
using System.Data;
using StudentManagement.Api.Models;

namespace StudentManagement.Api.Data;

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct = default);
    Task<Student?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<int> CreateAsync(Student student, CancellationToken ct = default);
    Task<bool> UpdateAsync(Student student, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
public interface IUserRepository
{
    Task<AppUser?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<int> CreateAsync(AppUser user, CancellationToken ct = default);
}

public sealed class StudentRepository(string cs) : IStudentRepository
{
    public async Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT Id,Name,DateOfBirth,Email FROM dbo.Students ORDER BY Id;";
        var list = new List<Student>();
        await using var con = new SqlConnection(cs);
        await using var cmd = new SqlCommand(sql, con);
        await con.OpenAsync(ct);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct)) list.Add(Map(reader));
        return list;
    }
    public async Task<Student?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT Id,Name,DateOfBirth,Email FROM dbo.Students WHERE Id=@Id;";
        await using var con = new SqlConnection(cs);
        await using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await con.OpenAsync(ct);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? Map(reader) : null;
    }
    public async Task<int> CreateAsync(Student s, CancellationToken ct = default)
    {
        const string sql = "INSERT INTO dbo.Students(Name,DateOfBirth,Email) OUTPUT INSERTED.Id VALUES(@Name,@Dob,@Email);";
        await using var con = new SqlConnection(cs);
        await using var cmd = new SqlCommand(sql, con);
        AddParameters(cmd, s);
        await con.OpenAsync(ct);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
    }
    public async Task<bool> UpdateAsync(Student s, CancellationToken ct = default)
    {
        const string sql = "UPDATE dbo.Students SET Name=@Name,DateOfBirth=@Dob,Email=@Email,UpdatedAtUtc=SYSUTCDATETIME() WHERE Id=@Id;";
        await using var con = new SqlConnection(cs);
        await using var cmd = new SqlCommand(sql, con);
        AddParameters(cmd, s);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = s.Id;
        await con.OpenAsync(ct);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var con = new SqlConnection(cs);
        await using var cmd = new SqlCommand("DELETE FROM dbo.Students WHERE Id=@Id;", con);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await con.OpenAsync(ct);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }
    private static void AddParameters(SqlCommand cmd, Student s)
    {
        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = s.Name;
        cmd.Parameters.Add("@Dob", SqlDbType.Date).Value = s.DateOfBirth.Date;
        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = s.Email;
    }
    private static Student Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        Name = r.GetString(r.GetOrdinal("Name")),
        DateOfBirth = r.GetDateTime(r.GetOrdinal("DateOfBirth")),
        Email = r.GetString(r.GetOrdinal("Email"))
    };
}

public sealed class UserRepository(string cs) : IUserRepository
{
    public async Task<AppUser?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        const string sql = "SELECT Id,Name,DateOfBirth,Designation,Email,PasswordHash FROM dbo.Users WHERE Email=@Email;";
        await using var con = new SqlConnection(cs);
        await using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;
        await con.OpenAsync(ct);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        return new AppUser { Id=r.GetInt32(0), Name=r.GetString(1), DateOfBirth=r.GetDateTime(2),
            Designation=r.GetString(3), Email=r.GetString(4), PasswordHash=r.GetString(5) };
    }
    public async Task<int> CreateAsync(AppUser u, CancellationToken ct = default)
    {
        const string sql = "INSERT INTO dbo.Users(Name,DateOfBirth,Designation,Email,PasswordHash) OUTPUT INSERTED.Id VALUES(@Name,@Dob,@Role,@Email,@Hash);";
        await using var con = new SqlConnection(cs);
        await using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.Add("@Name", SqlDbType.NVarChar,100).Value=u.Name;
        cmd.Parameters.Add("@Dob", SqlDbType.Date).Value=u.DateOfBirth.Date;
        cmd.Parameters.Add("@Role", SqlDbType.NVarChar,20).Value=u.Designation;
        cmd.Parameters.Add("@Email", SqlDbType.NVarChar,256).Value=u.Email;
        cmd.Parameters.Add("@Hash", SqlDbType.NVarChar,255).Value=u.PasswordHash;
        await con.OpenAsync(ct);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
    }
}
