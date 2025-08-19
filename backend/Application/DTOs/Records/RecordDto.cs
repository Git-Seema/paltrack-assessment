namespace Application.DTOs.Records;
public class RecordDto
{
    public int Id { get; set; }
    public string Company { get; set; } = default!;
    public string ContactName { get; set; } = default!;
    public string Country { get; set; } = default!;
    public decimal OrderTotal { get; set; }
    public DateTime OrderDate { get; set; }
}
