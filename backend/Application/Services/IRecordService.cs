using Application.DTOs.Records;
namespace Application.Services;
public interface IRecordService
{
    IQueryable<RecordDto> Query();
}
