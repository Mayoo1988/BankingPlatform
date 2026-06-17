using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingPlatform.Shared.Domain.Events
{
    // Abstract base — cannot be instantiated directly
    // Every domain event has an Id and timestamp automatically
    public abstract class DomainEvent
    {
        public Guid Id { get; }=   Guid.NewGuid();

        public DateTime OccuredAt { get; } = DateTime.UtcNow;
    }
}
