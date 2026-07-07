using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingPlatform.Shared.Rules
{
    public abstract class TransactionRule
    {
        public abstract bool IsSatisfiedBy(decimal amount, decimal currentBalance);

        public abstract string RuleName {  get; }

        //Template method - subclass override IsSatisfiedBy

        public ValidationResult Validate(decimal amount, decimal currentBalance)
        {
            bool passed =IsSatisfiedBy(amount, currentBalance);
            return new ValidationResult(passed, passed ? null : $"{RuleName} rule failed.");
        }

        public record ValidationResult(bool IsValid, string? ErrorMessage);
    }
}
