using BankingPlatform.Shared.Domain.Models;

namespace Shared.Interfaces;

public interface IAccountRepository
{
    Task<BankAccount?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task SaveAsync(BankAccount account, CancellationToken ct = default);
    Task<IReadOnlyList<BankAccount>> GetAllAsync(CancellationToken ct = default);
}