# LigaFutebol - .NET 7 API (Scaffold)
Este é um scaffold mínimo de um sistema para cadastro de times e geração automática de calendário (round-robin) com TDD e SQL Server.

Projetos dentro da solução:
- LigaFutebol.Api (Web API)
- LigaFutebol.Core (Entidades e serviços)
- LigaFutebol.Infrastructure (EF Core DbContext)
- LigaFutebol.Tests (xUnit)

Instruções rápidas:
1. Abra a pasta no VS/Rider ou use CLI.
2. Execute `dotnet restore` nas pastas de cada projeto.
3. Configure connection string em `src/LigaFutebol.Api/appsettings.Development.json` (ex.: docker-compose).
4. Rode migrations ou use InMemory para testes.
