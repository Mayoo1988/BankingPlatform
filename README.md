# Banking Intelligence Platform

A microservices banking system built with C# .NET 8, React TypeScript,
Kafka, Redis, PostgreSQL, and a Python RAG/agent AI layer.

## Services
- AccountService - CQRS, MediatR, EF Core, Redis cache
- TransactionService - Outbox pattern, Saga, Polly resilience
- NotificationService - Kafka consumer, bulkhead isolation
- AIGateway - Proxy to Python FastAPI AI layer
- Shared - Domain models, interfaces, events

## Tech stack
C# .NET 8 | React TypeScript | Kafka | Redis | PostgreSQL
LangChain | Qdrant | Anthropic SDK | OpenAI SDK | Google ADK

## Run locally
docker-compose up -d

## Status
In progress - 40-day build
