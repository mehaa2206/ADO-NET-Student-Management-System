using System.ComponentModel.DataAnnotations;
namespace StudentManagement.Api.DTOs;

public sealed class StudentRequest
{
    [Required, StringLength(100, MinimumLength = 2)] public string Name { get; set; } = "";
    [Required] public DateTime? DateOfBirth { get; set; }
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = "";
}
public sealed class RegisterRequest
{
    [Required, StringLength(100, MinimumLength = 2)] public string Name { get; set; } = "";
    [Required] public DateTime? DateOfBirth { get; set; }
    [Required, RegularExpression("^(Student|Teacher)$")] public string Designation { get; set; } = "Student";
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = "";
    [Required, MinLength(8)] public string Password { get; set; } = "";
}
public sealed class LoginRequest
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
