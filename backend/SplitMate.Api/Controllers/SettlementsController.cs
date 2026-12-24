using Microsoft.AspNetCore.Mvc;
using SplitMate.Api.Dtos;
using SplitMate.Api.Services;

namespace SplitMate.Api.Controllers;

[ApiController]
[Route("api/groups/{groupId:int}/settlements")]
public class SettlementsController(SettlementService settlementService) : ControllerBase
{
    /// <summary>Lists the payments already settled in the group, newest first.</summary>
    [HttpGet]
    public async Task<ActionResult<List<SettlementResponse>>> GetAll(int groupId) =>
        await settlementService.GetForGroupAsync(groupId);

    /// <summary>Marks a payment between two flatmates as settled.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<SettlementResponse>> Create(int groupId, CreateSettlementRequest request)
    {
        var settlement = await settlementService.CreateAsync(groupId, request);
        return StatusCode(StatusCodes.Status201Created, settlement);
    }
}
