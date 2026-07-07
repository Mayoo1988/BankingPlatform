using BankingPlatform.Shared.Domain.Models;
using Shared.Interfaces;

namespace BankingPlatform.AccountService.Infrastructure
{
    public class InMemoryAccountRepository: IAccountRepository
    {
        private readonly Dictionary<Guid, BankAccount> _store = new();

        public Task<IReadOnlyList<BankAccount>> GetAllAsync(CancellationToken ct = default)
                => Task.FromResult<IReadOnlyList<BankAccount>>(_store.Values.ToList());


        public Task<BankAccount?> GetByIdAsync(Guid id, CancellationToken ct = default)
                => Task.FromResult(_store.TryGetValue(id, out var acc) ? acc : null);


        public Task SaveAsync(BankAccount account, CancellationToken ct = default)
        {
            _store[account.Id] = account;
            return Task.CompletedTask;
        }
    }
}
