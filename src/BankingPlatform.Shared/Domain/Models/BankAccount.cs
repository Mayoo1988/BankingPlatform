using BankingPlatform.Shared.Domain.Events;
using BankingPlatform.Shared.Domain.Exceptions;

namespace BankingPlatform.Shared.Domain.Models;

public class BankAccount
{

    // -- ENCAPSULATION -------------------------------------------
    // private = nobody outside this class can read or write _balance
    // The ONLY way to change balance is through Deposit() or Withdraw()

    private decimal _balance;

    // Queue = FIFO data structure (your DSA in production code)
    // Collects domain events raised during this operation
    // Drained by the service layer after saving to DB

    private readonly Queue<DomainEvent> _domainEvents = new();

    // -- PUBLIC PROPERTIES (read-only from outside) --------------

    public Guid Id { get; private set; }
    public string AccountNumber { get; private set; } = string.Empty;

    public string OwnerId { get; private set; } = string.Empty;
    public string AccountType { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    // Balance exposed as read-only — cannot be set from outside

    public decimal Balance => _balance;

    // -- PRIVATE CONSTRUCTOR (use factory method Create()) -------
    // Forces all creation through Create() so rules are always applied
    private BankAccount() { }

    // -- FACTORY METHOD ------------------------------------------
    // Static method that creates a valid BankAccount
    // Validates inputs before the object is created

    public static BankAccount Create(string ownerId, string accountType)
    {
        if (string.IsNullOrWhiteSpace(ownerId)) { throw new ArgumentNullException("OwnerId cannot be empty.", nameof(ownerId)); }

        if (string.IsNullOrEmpty(accountType)) { throw new ArgumentNullException("AccountType cannot be empty.", nameof(accountType)); }

        return new BankAccount
        {
            Id = Guid.NewGuid(),
            AccountNumber = GenerateAccountNumber(),
            AccountType = accountType,
            CreatedAt = DateTime.UtcNow,
            _balance = 0m,
            OwnerId = ownerId
        };
    }

    // ── DEPOSIT ─────────────────────────────────────────────────
    // Only valid way to add money — validates, updates, raises event

    public void Deposit(decimal amount)
    {
        if (amount < 0) 
        { throw new ArgumentOutOfRangeException("Deposit amount must be Greater than zero",nameof(amount)); }

        _balance += amount;

        // Record the fact that this happened — event goes into Queue
        _domainEvents.Enqueue(new MoneyDepositedEvent(Id, amount));

    }

    // ── WITHDRAW ────────────────────────────────────────────────
    // Validates business rule: cannot go below zero

    public void Withdraw(decimal amount)
    { 
      if(amount < 0) {
            throw new ArgumentException("Withdrawal amount must be greater than zero.");
        }
        if (amount > _balance) {
            throw new InsufficientFundsException(Id, amount, _balance);
        }

        _balance -= amount;

        _domainEvents.Enqueue(new MoneyWithdrawnEvent(Id, amount));
    }

    // ── DRAIN EVENTS ────────────────────────────────────────────
    // Called by AccountService after saving to DB
    // Returns all queued events and clears the queue

    public IReadOnlyList<DomainEvent> DrainEvents()
    {
        var events = _domainEvents.ToList();

        _domainEvents.Clear();

        return events;
    }

    // -- PRIVATE HELPER ------------------------------------------
    private static string GenerateAccountNumber()
        => $"ACC{DateTime.UtcNow:yyyyMMdd}{new Random().Next(1000, 9999)}";
}