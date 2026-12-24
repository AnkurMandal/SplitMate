using Microsoft.AspNetCore.Mvc;
using SplitMate.Api.Dtos;
using SplitMate.Api.Services;

namespace SplitMate.Api.Controllers;

[ApiController]
[Route("api/groups/{groupId:int}/expenses")]
public class ExpensesController(ExpenseService expenseService) : ControllerBase
{
    /// <summary>Lists the group's expenses, newest first.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ExpenseResponse>>> GetAll(int groupId) =>
        await expenseService.GetForGroupAsync(groupId);

    /// <summary>Adds an expense, split equally or by custom amounts.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ExpenseResponse>> Create(int groupId, CreateExpenseRequest request)
    {
        var expense = await expenseService.CreateAsync(groupId, request);
        return StatusCode(StatusCodes.Status201Created, expense);
    }
}
