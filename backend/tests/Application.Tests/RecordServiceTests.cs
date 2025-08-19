using Application.Abstractions.Repositories;
using Application.Services;
using Domain.Entities;
using Moq;
using Xunit;
using System.Linq;
using RecordEntity = Domain.Entities.Record;

public class RecordServiceTests
{
    [Fact]
    public void Query_ProjectsToDto()
    {
        var data = new[] {
            new RecordEntity { Id = 1, Company = "Alpha", ContactName = "Ann", Country = "ZA", OrderTotal = 100, OrderDate = new System.DateTime(2025,1,1) }
        }.AsQueryable();

        var repo = new Mock<IRecordRepository>();
        repo.Setup(r => r.Query()).Returns(data);

        var sut = new RecordService(repo.Object);
        var row = sut.Query().Single();

        Assert.Equal("Alpha", row.Company);
        Assert.Equal("Ann", row.ContactName);
    }
}
