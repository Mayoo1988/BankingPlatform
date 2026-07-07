using BankingPlatform.AccountService.Infrastructure;
using BankingPlatform.Shared.Rules;
using Shared.Interfaces;
using BankingPlatform.AccountService.Infrastructure;
using BankingPlatform.Shared.Rules;
using BankingPlatform.Shared.Domain.Interfaces;


var builder = WebApplication.CreateBuilder(args);

// Scoped — new instance per HTTP request (holds request-specific state)
builder.Services.AddScoped<IAccountRepository, InMemoryAccountRepository>();

// Singleton — one instance for the whole app lifetime
builder.Services.AddSingleton<IEventPublisher, InMemoryEventPublisher>();

// Transient — brand new instance every time it's injected (stateless rules)
//builder.Services.AddTransient<TransactionRule, SavingsTransactionRule>();

builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();
