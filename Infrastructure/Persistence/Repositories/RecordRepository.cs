using Application.Abstractions.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;
// RecordRepository class implements the IRecordRepository interface
public class RecordRepository(AppDbContext ctx) : IRecordRepository
{
    // Method to query records without tracking changes
    public IQueryable<Record> Query() => ctx.Records.AsNoTracking();

    // Asynchronous method to add a range of records to the database
    public Task AddRangeAsync(IEnumerable<Record> records, CancellationToken ct = default) =>
        ctx.Records.AddRangeAsync(records, ct);
}
