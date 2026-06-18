using BankingPlatform.Shared.Domain.Exceptions;
using BankingPlatform.Shared.Domain.Models;
using Xunit;
namespace BankingPlatform.Tests;

public class BankAccountTests
{
    // ── TEST 1: Happy path deposit ───────────────────────────────
    // RED: fails because BankAccount doesn't exist yet
    // GREEN: passes once you create BankAccount.cs
    [Fact]
    public void Deposit_ValidAmount_IncreasesBalance()
    {

        // Arrange — create a fresh account

        var account = BankAccount.Create("owner-1", "Savings");

        // Act — deposit 500

        account.Deposit(500m);

        // Assert — balance must be exactly 500

        Assert.Equal(500m, account.Balance);
    }

    //------------Test2 Happy path Withdraw------------------
    [Theory]
    [InlineData(1000, 500, 500)]   // deposit 1000, withdraw 500, expect 500
    [InlineData(2000, 200, 1800)]  // deposit 2000, withdraw 200, expect 1800
    [InlineData(500, 500, 0)]     // deposit 500,  withdraw 500, expect 0

    public void Deposit_ValidAmount_WithdrawBalance(decimal deposit, decimal withdraw, decimal expected)
    {
        var account = BankAccount.Create("owner-2", "Savings");

        account.Deposit(deposit);

        account.Withdraw(withdraw);

        Assert.Equal(expected, account.Balance);
    }

    [Fact]

    public void InsufficientFundException_Validate()
    {
        var account = BankAccount.Create("owner-3", "Savings");

        account.Deposit(100m);

        // Assert.Throws verifies the exception IS thrown

       var ex= Assert.Throws<InsufficientFundsException>(() => account.Withdraw(500m));

        Assert.Equal(500m, ex.Attempted);

        Assert.Equal(500m, ex.Availaible);
    }
    // ── TEST 4: Guard — deposit zero throws ─────────────────────
    [Fact]

    public void Deposit_ZeroAmount_ThrowException()
    {
        var account = BankAccount.Create("owner-4", "Savings");

        Assert.Throws<ArgumentException>(() => account.Deposit(0m));
    }

    // ── TEST 5: Domain events are queued ────────────────────────
    [Fact]
    public void Deposit_RaisesMoneyDepositedEvent_InQueue()
    {
        var account = BankAccount.Create("owner-5", "Savings");

        account.Deposit(250m);

        // DrainEvents returns what was in the Queue
        var events = account.DrainEvents();
        Assert.Single(events);   // exactly 1 event
        Assert.IsType<BankingPlatform.Shared.Domain.Events.MoneyDepositedEvent>(events[0]);
    }
}
