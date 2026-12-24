using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SplitMate.Api.Dtos;
using SplitMate.Api.Services;

namespace SplitMate.Api.Controllers;

[ApiController]
[Route("api/groups/{groupId:int}/summary")]
public class SummaryController(SummaryService summaryService) : ControllerBase
{
    /// <summary>Shows one month's spending: total, by category and by person.</summary>
    [HttpGet]
    public async Task<ActionResult<MonthlySummaryResponse>> GetMonthly(
        int groupId,
        [FromQuery, BindRequired, Range(2000, 2100)] int year,
        [FromQuery, BindRequired, Range(1, 12)] int month) =>
        await summaryService.GetMonthlyAsync(groupId, year, month);
}
