using Microsoft.AspNetCore.Mvc;
using SplitMate.Api.Dtos;
using SplitMate.Api.Services;

namespace SplitMate.Api.Controllers;

[ApiController]
[Route("api/groups/{groupId:int}/balances")]
public class BalancesController(BalanceService balanceService) : ControllerBase
{
    /// <summary>Shows each member's balance and the fewest payments that settle everything.</summary>
    [HttpGet]
    public async Task<ActionResult<BalancesResponse>> Get(int groupId) =>
        await balanceService.GetAsync(groupId);
}
