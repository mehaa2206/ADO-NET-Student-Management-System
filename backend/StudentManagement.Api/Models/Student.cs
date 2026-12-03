namespace StudentManagement.Api.Models;
public sealed class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; } = "";
}
