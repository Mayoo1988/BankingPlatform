using BankingPlatform.Shared.Domain.Interfaces;

namespace BankingPlatform.AccountService.Infrastructure
{
    public class InMemoryEventPublisher : IEventPublisher
    {
        public Task PublishAsync<T>(T domainEvent, CancellationToken ct = default) where T : class
        {
            Console.WriteLine($"[Event] {typeof(T).Name}: " +
                System.Text.Json.JsonSerializer.Serialize(domainEvent));
            return Task.CompletedTask;
        }

    }
}
