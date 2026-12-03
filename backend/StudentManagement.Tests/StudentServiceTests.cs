using Moq;
using StudentManagement.Api.Data;
using StudentManagement.Api.Models;
using StudentManagement.Api.Services;
using Xunit;

namespace StudentManagement.Tests;
public sealed class StudentServiceTests
{
    private readonly Mock<IStudentRepository> repo = new();
    private StudentService Service() => new(repo.Object);
    private static Student Valid() => new() { Name="Anu", Email="anu@example.com", DateOfBirth=new DateTime(2004,5,10) };

    [Fact] public async Task Create_ValidStudent_ReturnsId()
    {
        repo.Setup(x=>x.CreateAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>())).ReturnsAsync(10);
        Assert.Equal(10, await Service().CreateAsync(Valid()));
    }
    [Fact] public async Task Create_Null_Throws()
        => await Assert.ThrowsAsync<ArgumentNullException>(()=>Service().CreateAsync(null));
    [Fact] public async Task Create_InvalidEmail_Throws()
    {
        var s=Valid(); s.Email="bad";
        await Assert.ThrowsAsync<ArgumentException>(()=>Service().CreateAsync(s));
    }
    [Fact] public async Task Read_Existing_ReturnsRecord()
    {
        var s=Valid(); s.Id=2;
        repo.Setup(x=>x.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(s);
        Assert.Equal("Anu", (await Service().GetByIdAsync(2))!.Name);
    }
    [Fact] public async Task Read_InvalidId_Throws()
        => await Assert.ThrowsAsync<ArgumentOutOfRangeException>(()=>Service().GetByIdAsync(0));
    [Fact] public async Task Update_UsesRouteId()
    {
        repo.Setup(x=>x.UpdateAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.True(await Service().UpdateAsync(8, Valid()));
        repo.Verify(x=>x.UpdateAsync(It.Is<Student>(s=>s.Id==8), It.IsAny<CancellationToken>()), Times.Once);
    }
    [Fact] public async Task Delete_RepositoryException_Propagates()
    {
        repo.Setup(x=>x.DeleteAsync(3, It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("DB unavailable"));
        await Assert.ThrowsAsync<InvalidOperationException>(()=>Service().DeleteAsync(3));
    }
}
