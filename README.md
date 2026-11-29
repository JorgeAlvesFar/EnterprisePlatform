# EnterprisePlatform

Plataforma corporativa de comunicação — monorepo (.NET 10 + React/TypeScript).

## Layout

```text
EnterprisePlatform.slnx
src/
  Domain/            # Entidades (sem ORM)
  Application/       # Portas, regras e modelos
  Infrastructure/    # Adaptadores + ProjectReference ao ORM
  SourceGenerator/   # DI gerada (placeholder)
  Api/               # Host ASP.NET Core (controllers por módulo)
  orm/               # NPGSQL.Repository.ADO (projeto separado; pacote futuro)
frontend/            # Shell React + TypeScript (Vite)
```

Regra de fronteira: **somente Infrastructure** referencia o ORM. Application depende de interfaces próprias.

## Pré-requisitos

- .NET SDK 10
- Node.js 20+ (frontend)

## Connection string

Somente via variável de ambiente (nunca em `appsettings` commitados):

```bash
export ENTERPRISEPLATFORM_CONNECTION_STRING="Host=...;Database=...;Username=...;Password=...;Pooling=true"
```

Formato Npgsql com `Pooling=true`. Veja `.env.example`.

## Backend

```bash
dotnet build EnterprisePlatform.slnx
dotnet run --project src/Api/EnterprisePlatform.Api
```

## Frontend

```bash
cd frontend
npm install
npm run dev
```

## Licença

BSD 3-Clause — ver `LICENSE`.
