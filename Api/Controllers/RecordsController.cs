using Application.DTOs.Records;
using Application.Services;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

// Require authorization for this controller
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RecordsController : ControllerBase
{
    private readonly IRecordService service;

    public RecordsController(IRecordService service)
    {
        this.service = service;
    }

    // Endpoint to load records with specified options
    [HttpPost("load")]
    public IActionResult Load([FromBody] LoadRequest request)
    {
        try
        {
            // Create load options for data source
            var loadOptions = new DataSourceLoadOptionsBase
            {
                Skip = request.Skip,
                Take = request.Take,
                RequireTotalCount = true
            };

            // Check if a sort field is provided and valid
            if (!string.IsNullOrWhiteSpace(request.SortField) &&
                typeof(RecordDto).GetProperty(request.SortField) != null)
            {
                // Set sorting options based on the request
                loadOptions.Sort = new[]
                {
                                    new SortingInfo
                                    {
                                        Selector = request.SortField,
                                        Desc = request.Descending
                                    }
                                };
            }

            // Query the records from the service
            var query = service.Query();
            // Load the data source with the specified options and return the result
            return Ok(DataSourceLoader.Load(query, loadOptions));
        }
        catch (Exception ex)
        {
            // Log the exception (logging mechanism not shown here)
            return StatusCode(500, new { message = "An error occurred while loading records.", error = ex.Message });
        }
    }
}
