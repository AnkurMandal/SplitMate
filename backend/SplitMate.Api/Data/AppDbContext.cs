using Microsoft.EntityFrameworkCore;
using SplitMate.Api.Entities;

namespace SplitMate.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<GroupInvitation> GroupInvitations => Set<GroupInvitation>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<ExpenseSplit> ExpenseSplits => Set<ExpenseSplit>();
    public DbSet<Settlement> Settlements => Set<Settlement>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Money is always decimal(18,2), and enums are saved as readable text ("Rent", not 0).
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<ExpenseCategory>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<SplitType>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<InvitationStatus>().HaveConversion<string>().HaveMaxLength(20);
    }

    // Links to User use Restrict: a user with money history cannot be deleted by accident,
    // and SQL Server does not allow several cascade paths to the same table.
    // Links to Group keep the default Cascade: deleting a group deletes everything inside it.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Name).HasMaxLength(100);
            user.Property(u => u.Email).HasMaxLength(256);
            user.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Group>(group =>
        {
            group.Property(g => g.Name).HasMaxLength(100);
            group.HasOne(g => g.CreatedByUser).WithMany()
                .HasForeignKey(g => g.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GroupMember>(member =>
        {
            // Composite key: the same user cannot join the same group twice.
            member.HasKey(m => new { m.GroupId, m.UserId });
            member.HasOne(m => m.User).WithMany(u => u.GroupMemberships)
                .HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GroupInvitation>(invitation =>
        {
            invitation.Property(i => i.Email).HasMaxLength(256);
            invitation.HasOne(i => i.InvitedByUser).WithMany()
                .HasForeignKey(i => i.InvitedByUserId).OnDelete(DeleteBehavior.Restrict);

            // Only one pending invitation per email in a group. Old declined ones do not block a new invite.
            invitation.HasIndex(i => new { i.GroupId, i.Email }).IsUnique()
                .HasFilter("[Status] = 'Pending'");
        });

        modelBuilder.Entity<Expense>(expense =>
        {
            expense.Property(e => e.Title).HasMaxLength(200);
            expense.HasOne(e => e.PaidByUser).WithMany()
                .HasForeignKey(e => e.PaidByUserId).OnDelete(DeleteBehavior.Restrict);

            // Speeds up the monthly summary, which filters by group and date.
            expense.HasIndex(e => new { e.GroupId, e.Date });
            expense.ToTable(t => t.HasCheckConstraint("CK_Expenses_Amount", "[Amount] > 0"));
        });

        modelBuilder.Entity<ExpenseSplit>(split =>
        {
            split.HasKey(s => new { s.ExpenseId, s.UserId });
            split.HasOne(s => s.User).WithMany()
                .HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
            split.ToTable(t => t.HasCheckConstraint("CK_ExpenseSplits_Amount", "[Amount] >= 0"));
        });

        modelBuilder.Entity<Settlement>(settlement =>
        {
            settlement.HasOne(s => s.FromUser).WithMany()
                .HasForeignKey(s => s.FromUserId).OnDelete(DeleteBehavior.Restrict);
            settlement.HasOne(s => s.ToUser).WithMany()
                .HasForeignKey(s => s.ToUserId).OnDelete(DeleteBehavior.Restrict);
            settlement.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Settlements_Amount", "[Amount] > 0");
                t.HasCheckConstraint("CK_Settlements_DifferentUsers", "[FromUserId] <> [ToUserId]");
            });
        });
    }
}
