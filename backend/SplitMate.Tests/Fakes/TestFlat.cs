using SplitMate.Api.Dtos;
using SplitMate.Api.Entities;
using SplitMate.Api.Services;

namespace SplitMate.Tests.Fakes;

// A ready-made flat for the service tests: Asha, Ravi and Meera are members, and Zoya is an outsider.
// xUnit creates a new test class for every test, so each test gets its own fresh flat.
public class TestFlat
{
    public const int GroupId = 1;
    public const int Asha = 1;
    public const int Ravi = 2;
    public const int Meera = 3;
    public const int Zoya = 4;

    public FakeCurrentUser CurrentUser { get; } = new() { Id = Asha };
    public FakeUserRepository Users { get; } = new();
    public FakeGroupRepository Groups { get; } = new();
    public FakeInvitationRepository Invitations { get; } = new();
    public FakeExpenseRepository Expenses { get; } = new();
    public FakeSettlementRepository Settlements { get; } = new();

    public GroupAccess GroupAccess { get; }
    public ExpenseService ExpenseService { get; }
    public BalanceService BalanceService { get; }
    public SettlementService SettlementService { get; }
    public InvitationService InvitationService { get; }
    public SummaryService SummaryService { get; }

    public TestFlat()
    {
        foreach (var name in new[] { "Asha", "Ravi", "Meera", "Zoya" })
            Users.Items.Add(new User { Id = Users.Items.Count + 1, Name = name, Email = $"{name.ToLower()}@example.com" });

        Groups.Items.Add(new Group
        {
            Id = GroupId,
            Name = "Flat 12",
            Members = Users.Items.Take(3).Select(u => new GroupMember { UserId = u.Id, User = u }).ToList()
        });

        GroupAccess = new GroupAccess(Groups, CurrentUser);
        ExpenseService = new ExpenseService(Expenses, GroupAccess);
        BalanceService = new BalanceService(Expenses, Settlements, GroupAccess);
        SettlementService = new SettlementService(Settlements, BalanceService, GroupAccess, CurrentUser);
        InvitationService = new InvitationService(Invitations, Users, GroupAccess, CurrentUser);
        SummaryService = new SummaryService(Expenses, GroupAccess);
    }

    public Task AddEqualExpenseAsync(
        decimal amount,
        int paidBy,
        int[] splitBetween,
        ExpenseCategory category = ExpenseCategory.Other,
        string date = "2026-12-01") =>
        ExpenseService.CreateAsync(GroupId, new CreateExpenseRequest
        {
            Title = "Test expense",
            Amount = amount,
            PaidByUserId = paidBy,
            Date = DateOnly.Parse(date),
            Category = category,
            SplitType = SplitType.Equal,
            Splits = splitBetween.Select(id => new SplitRequest { UserId = id }).ToList()
        });
}
