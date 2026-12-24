using SplitMate.Api.Entities;
using SplitMate.Api.Exceptions;
using SplitMate.Api.Repositories;

namespace SplitMate.Api.Services;

// The one place that enforces "users only see their own groups". Every group feature loads its group here.
public class GroupAccess(IGroupRepository groups, ICurrentUser currentUser)
{
    public async Task<Group> GetMyGroupAsync(int groupId)
    {
        var userId = currentUser.Id;
        var group = await groups.GetWithMembersAsync(groupId);

        // Same 404 for "does not exist" and "not yours", so outsiders cannot find out which groups exist.
        if (group is null || group.Members.All(m => m.UserId != userId))
            throw new NotFoundException("Group not found.");

        return group;
    }
}
