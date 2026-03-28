# Demo.OrderProcessing

API REST para gerenciamento e cálculo de impostos de pedidos, utilizando arquitetura hexagonal com .NET 8.

## Tecnologias

- .NET 8
- PostgreSQL 16
- Entity Framework Core 8
- FluentValidation
- Serilog + Grafana Loki
- Prometheus + Grafana
- Docker / Docker Compose
- XUnit, FluentAssertions, Bogus, NSubstitute

## Arquitetura

Projeto organizado em arquitetura hexagonal (Ports & Adapters):

![Arquitetura do Projeto](docs/images/ArquiteturaProjeto.png)

```
src/
├── Demo.OrderProcessing.Domain          # Entidades, Enums, Ports (interfaces), Strategy
├── Demo.OrderProcessing.Application     # Use Cases, DTOs, Ports de aplicação
├── Demo.OrderProcessing.Infrastructure  # EF Core, Repositórios, DI
└── Demo.OrderProcessing.Api             # Controllers, Filters, Program.cs
tests/
└── Demo.OrderProcessing.UnitTests       # Testes unitários (Domain + Application)
```

## Como Executar

### Com Docker (recomendado)

```bash
docker compose up --build
```

Serviços disponíveis:

| Serviço    | URL                          |
|------------|------------------------------|
| API        | http://localhost:8080         |
| Swagger    | http://localhost:8080/swagger |
| Grafana    | http://localhost:3000         |
| Prometheus | http://localhost:9090         |
| Loki       | http://localhost:3100         |

Credenciais do Grafana: `admin` / `admin`

### Sem Docker

Pré-requisitos: .NET 8 SDK, PostgreSQL rodando localmente.

```bash
# Ajuste a connection string em appsettings.Development.json se necessário
dotnet run --project src/Demo.OrderProcessing.Api
```

## Como Executar os Testes

```bash
dotnet test
```

35 testes unitários cobrindo as camadas Domain, Application e Validators.

## Endpoints

Todos os endpoints utilizam versionamento via URL (`/api/v1/`).

### POST /api/v1/pedidos — Criar pedido

```json
{
  "pedidoId": 1,
  "clienteId": 1,
  "itens": [
    {
      "produtoId": 1001,
      "quantidade": 2,
      "valor": 52.70
    }
  ]
}
```

Resposta `201 Created`:
```json
{
  "id": 1,
  "status": "Criado"
}
```

### GET /api/v1/pedidos/{id} — Consultar pedido por ID

Resposta `200 OK`:
```json
{
  "id": 1,
  "pedidoId": 1,
  "clienteId": 1,
  "totalPedido": 105.40,
  "imposto": 31.62,
  "itens": [
    {
      "produtoId": 1001,
      "quantidade": 2,
      "valor": 52.70
    }
  ],
  "status": "Criado"
}
```

### GET /api/v1/pedidos?status=Criado&page=1&pageSize=20 — Listar pedidos por status (paginado)

Resposta `200 OK`:
```json
{
  "items": [ ... ],
  "page": 1,
  "pageSize": 20,
  "totalCount": 150,
  "totalPages": 8,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

### GET /health — Health Check

## Feature Flag — Cálculo de Imposto

O cálculo de imposto utiliza o padrão Strategy:

- **Cálculo atual**: `totalItens * 0.3`
- **Reforma tributária**: `totalItens * 0.2`

Para ativar o novo cálculo, altere no `appsettings.json` ou via variável de ambiente:

```json
"FeatureFlags": {
  "UseReformTaxCalculation": true
}
```

Ou via Docker Compose:
```yaml
environment:
  - FeatureFlags__UseReformTaxCalculation=true
```

## Observabilidade

O projeto inclui stack completa de observabilidade, provisionada automaticamente via Docker Compose:

- **Prometheus** — Coleta métricas da API via endpoint `/metrics` (request rate, latência, status codes)
- **Loki** — Agrega logs estruturados enviados pelo Serilog
- **Grafana** — Dashboard pré-configurado com 8 painéis: request rate, latência P95, distribuição de status codes, taxa de erros, requests ativas, P50 vs P99, logs da aplicação e logs de erro

### Dashboard Grafana

![Grafana Dashboard](docs/images/DashBoardGrafana.png)

## Estrutura de Branches (Git Flow)

- `main` — produção
- `develop` — desenvolvimento
- `feature/*` — novas funcionalidades
- `release/*` — preparação de release
- `hotfix/*` — correções urgentes
