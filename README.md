# Pulse8 — API para gestão de eventos

> Backend REST para centralizar a operação de organizações que produzem eventos: planejamento, pessoas, agenda, fornecedores, marketing e resultado financeiro.

![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-15%2B-4169E1?logo=postgresql&logoColor=white)
![Architecture](https://img.shields.io/badge/architecture-Clean_Architecture-0B7285)
![Pattern](https://img.shields.io/badge/pattern-CQRS%20%2B%20MediatR-0B7285)

## Contexto

O Pulse8 resolve a fragmentação da operação de eventos. A API organiza informações por organização e oferece recursos para gerir o ciclo de vida de um evento — da criação e escala à gestão de convidados, orçamento, receitas, despesas e divulgação.

O frontend é um projeto Next.js separado e se integra a esta API. Veja o [guia de integração](INTEGRATION_GUIDE.md).

## Demonstração técnica

| Área | Capacidades expostas pela API |
| --- | --- |
| Identidade | Cadastro, login JWT, recuperação/troca de senha e OAuth com Google e Instagram |
| Organizações e usuários | Organizações, usuários e vínculos entre ambos |
| Eventos | CRUD de eventos, promotores, convidados, agenda e convites por e-mail |
| Operação | Pessoas, fornecedores e programação |
| Financeiro | Orçamentos, categorias, despesas e receitas |
| Marketing | Campanhas, ativos e posts |
| Observabilidade | Health check, logs estruturados com Serilog e documentação OpenAPI/Swagger |

## Arquitetura

O projeto adota separação de responsabilidades inspirada em Clean Architecture e usa CQRS com MediatR para manter as regras de aplicação independentes da camada HTTP e de persistência.

```text
Cliente Web (Next.js, repositório externo)
                │ HTTP / JSON + JWT
                ▼
┌───────────────────────────────────────────┐
│ Pulse8.API                                │
│ Controllers · Swagger · CORS · Auth · DI   │
└─────────────────────┬─────────────────────┘
                      ▼
┌───────────────────────────────────────────┐
│ Pulse8.Application                        │
│ Commands/Queries · DTOs · Validators       │
│ MediatR · FluentValidation · AutoMapper    │
└─────────────────────┬─────────────────────┘
                      ▼
┌───────────────────────────────────────────┐
│ Pulse8.Domain                             │
│ Entidades · Enums · Regras de domínio      │
└─────────────────────▲─────────────────────┘
                      │
┌─────────────────────┴─────────────────────┐
│ Pulse8.Infrastructure                     │
│ EF Core · PostgreSQL · Repositórios        │
│ JWT · E-mail · Integrações                 │
└───────────────────────────────────────────┘
```

### Organização do repositório

```text
.
├── Pulse8.sln
├── src/
│   ├── Pulse8.API/             # Host ASP.NET Core e controllers
│   ├── Pulse8.Application/     # Casos de uso CQRS e validações
│   ├── Pulse8.Domain/          # Modelo de domínio
│   ├── Pulse8.Infrastructure/  # EF Core, integrações e repositórios
│   ├── init-scripts/           # Inicialização local do PostgreSQL
│   └── Scripts/                # Scripts SQL operacionais
├── docker-compose-alternative.yml
├── docker-compose-offline.yml
└── INTEGRATION_GUIDE.md
```

## Stack

| Categoria | Tecnologias |
| --- | --- |
| Plataforma | .NET 8, C#, ASP.NET Core Web API |
| Arquitetura | Clean Architecture, CQRS, MediatR |
| Validação e mapeamento | FluentValidation, AutoMapper |
| Dados | Entity Framework Core 8, Npgsql, PostgreSQL |
| Segurança | JWT Bearer, ASP.NET Core Authorization, Google OAuth, Instagram OAuth |
| E-mail | SendGrid ou SMTP via MailKit |
| Observabilidade | Serilog (console e arquivos; suporte a sink PostgreSQL) |
| Contrato da API | OpenAPI/Swagger |
| Containers | Docker multi-stage, PostgreSQL 15 Alpine, pgAdmin |

## Início rápido

### Pré-requisitos

- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL 15+ **ou** Docker/Compose
- Uma string de conexão PostgreSQL

### 1. Suba o banco local com Docker (opcional)

```bash
docker compose -f docker-compose-alternative.yml up -d
```

Isso disponibiliza PostgreSQL em `localhost:5432` e pgAdmin em `http://localhost:8080`. Para somente o banco, use:

```bash
docker compose -f docker-compose-offline.yml up -d
```

> O `docker-compose.yml` raiz está vazio neste momento; use explicitamente um dos arquivos acima.

### 2. Configure segredos fora do controle de versão

Não use valores de exemplo ou configurações versionadas como segredos de produção. Prefira variáveis de ambiente ou User Secrets:

```bash
export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=Pulse8Db;Username=postgres;Password=postgres'
export Jwt__Key='gere-uma-chave-aleatoria-com-pelo-menos-32-caracteres'
export Jwt__Issuer='Pulse8'
export Jwt__Audience='Pulse8Users'
export ALLOWED_ORIGINS='http://localhost:3000'
```

Alternativamente, `DATABASE_URL` é aceito quando `ConnectionStrings__DefaultConnection` não estiver definido. As configurações de e-mail aceitam `Email__Provider` (`SMTP` para SMTP; o padrão é SendGrid) e as respectivas credenciais.

### 3. Restaure, compile e execute

```bash
dotnet restore Pulse8.sln
dotnet build Pulse8.sln
dotnet run --project src/Pulse8.API
```

Em desenvolvimento, a API usa `http://localhost:5000` e `https://localhost:5001`.

| Recurso | URL |
| --- | --- |
| Swagger UI | `https://localhost:5001/swagger` |
| OpenAPI JSON | `https://localhost:5001/swagger/v1/swagger.json` |
| Health check | `https://localhost:5001/health` |

> A aplicação executa `EnsureCreatedAsync()` na inicialização. Ainda não há migrations EF Core no repositório; para ambientes controlados, a evolução de schema deve ser planejada antes de produção.

## API

Todos os endpoints ficam sob `/api`. O Swagger é a fonte navegável de contratos e payloads; os principais grupos são:

| Grupo | Prefixo |
| --- | --- |
| Autenticação | `/api/auth` |
| Eventos e convites | `/api/events`, `/api/events/{eventId}/invites` |
| Financeiro e orçamento | `/api/finance`, `/api/budget` |
| Marketing | `/api/marketing` |
| Operação | `/api/people`, `/api/guests`, `/api/promoters`, `/api/schedule`, `/api/suppliers` |
| Administração | `/api/organizations`, `/api/users`, `/api/user-organizations` |

Para endpoints protegidos, envie o token recebido no login:

```http
Authorization: Bearer <token>
```

## Execução em container

O `src/Pulse8.API/Dockerfile` gera uma imagem multi-stage e expõe a porta `8080`:

```bash
docker build -f src/Pulse8.API/Dockerfile -t pulse8-api .
docker run --rm -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection='Host=host.docker.internal;Port=5432;Database=Pulse8Db;Username=postgres;Password=postgres' \
  -e Jwt__Key='gere-uma-chave-aleatoria-com-pelo-menos-32-caracteres' \
  pulse8-api
```

## Segurança e prontidão para produção

Este repositório demonstra decisões importantes de backend, mas uma avaliação honesta identifica itens a concluir antes de produção:

- [ ] Rotacionar imediatamente credenciais que tenham sido versionadas e removê-las do histórico/configuração rastreada; usar secret manager no deploy.
- [ ] Aplicar autorização de forma consistente em todos os controllers e testar isolamento por organização.
- [ ] Substituir `EnsureCreatedAsync()` por migrations versionadas e pipeline de aplicação controlado.
- [ ] Implementar testes unitários, de integração e de contrato — não há projeto de testes no estado atual.
- [ ] Adicionar CI para build, testes, análise estática e varredura de dependências/segredos.
- [ ] Definir rate limiting, política de erros, métricas/tracing e estratégia de backup/restore.
- [ ] Revisar documentação de autenticação: o guia de integração menciona refresh token, mas o endpoint correspondente não está exposto atualmente.

Esses pontos são intencionais para tornar riscos e próximos passos explícitos, em vez de apresentar o projeto como pronto para produção sem a cobertura necessária.

## Desenvolvimento assistido por IA

Este projeto foi desenvolvido com assistência de IA como ferramenta de produtividade: exploração de alternativas, estruturação de documentação, geração de rascunhos e revisão de código. As decisões de arquitetura, validação funcional, revisão de segurança e responsabilidade pelo resultado permanecem humanas.

Para uma avaliação técnica, o README prioriza evidências verificáveis no código, transparência sobre limitações e decisões que um time poderia evoluir com segurança.

## Documentação complementar

- [Integração frontend ↔ API](INTEGRATION_GUIDE.md)
- [Setup do Docker](DOCKER_SETUP.md)
- [Troubleshooting Docker](TROUBLESHOOTING_DOCKER.md)
- [Scripts de categorias de despesa](src/Scripts/README_ExpenseCategories.md)

## Licença

Não há arquivo de licença no repositório. Adicione uma licença explícita antes de distribuir ou reutilizar o código.