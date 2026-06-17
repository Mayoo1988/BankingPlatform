namespace BankingPlatform.Shared.Domain.Exceptions;

public class InsufficientFundsException: Exception
{
    public Guid AccountId { get; }
    public decimal Attempted {  get; }
    public decimal Availaible { get; }

    public InsufficientFundsException(Guid accountId, decimal attempted, decimal availaible):base ($"Cannot Withdraw {attempted}. Availaible balance {availaible}")
    {
        AccountId = accountId;
        Attempted = attempted;
        Availaible = availaible;
    }
}