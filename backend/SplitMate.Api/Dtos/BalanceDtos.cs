namespace SplitMate.Api.Dtos;

public record BalancesResponse(List<MemberBalanceResponse> Members, List<PaymentResponse> Payments);

// Balance above zero: gets money back. Below zero: owes money.
public record MemberBalanceResponse(int UserId, string Name, decimal Balance);

// A payment that still has to be made.
public record PaymentResponse(int FromUserId, string FromName, int ToUserId, string ToName, decimal Amount);
