using Application.Abstractions.Repositories;
using Application.DTOs.Records;

namespace Application.Services;
public class RecordService(IRecordRepository repo) : IRecordService
{
    public IQueryable<RecordDto> Query() =>
        repo.Query().Select(r => new RecordDto
        {
            Id = r.Id,
            Company = r.Company,
            ContactName = r.ContactName,
            Country = r.Country,
            OrderTotal = r.OrderTotal,
            OrderDate = r.OrderDate
        });
}
