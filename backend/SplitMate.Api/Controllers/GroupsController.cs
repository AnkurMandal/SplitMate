using Microsoft.AspNetCore.Mvc;
using SplitMate.Api.Dtos;
using SplitMate.Api.Services;

namespace SplitMate.Api.Controllers;

[ApiController]
[Route("api/groups")]
public class GroupsController(GroupService groupService) : ControllerBase
{
    /// <summary>Lists the groups you belong to.</summary>
    [HttpGet]
    public async Task<ActionResult<List<GroupSummaryResponse>>> GetMine() =>
        await groupService.GetMyGroupsAsync();

    /// <summary>Shows one group with its members and pending invitations.</summary>
    [HttpGet("{groupId:int}")]
    public async Task<ActionResult<GroupDetailsResponse>> Get(int groupId) =>
        await groupService.GetAsync(groupId);

    /// <summary>Creates a group. You become its first member.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<GroupDetailsResponse>> Create(CreateGroupRequest request)
    {
        var group = await groupService.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { groupId = group.Id }, group);
    }
}
