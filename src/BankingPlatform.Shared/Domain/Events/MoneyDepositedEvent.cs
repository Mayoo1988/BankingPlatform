using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingPlatform.Shared.Domain.Events
{
    public class MoneyDepositedEvent: DomainEvent
    {
        public Guid AccountId { get; }

        public decimal Amount { get; }

        public MoneyDepositedEvent(Guid accountId, decimal amount)
        {
            AccountId = accountId;
            Amount = amount;
        }

    }
}
