using Domain.Entities;
namespace Application.Abstractions.Repositories;
public interface IRecordRepository
{
    IQueryable<Record> Query();
    Task AddRangeAsync(IEnumerable<Record> records, CancellationToken ct = default);
}
