# EnterprisePlatform

Plataforma corporativa de comunicação — monorepo (.NET 10 + React/TypeScript).

## Layout

```text
EnterprisePlatform.slnx
Dockerfile               # API image (contexto = raiz)
docker-compose.yml       # opcional (api + frontend)
src/
  Domain/                # Entidades (sem ORM)
  Application/           # Portas, regras e modelos
  Infrastructure/        # Adaptadores + ProjectReference ao ORM
  SourceGenerator/       # DI gerada (placeholder)
  Api/                   # Host ASP.NET Core
  orm/                   # NPGSQL.Repository.ADO (projeto separado; pacote futuro)
frontend/                # Shell React + TypeScript (Vite + Dockerfile)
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

HTTP local (launch profile): `http://localhost:5023`.

## Frontend

```bash
cd frontend
npm install
npm run dev
```

O frontend é uma app Vite separada; a API ainda não serve o SPA. Imagens Docker também são **independentes**.

## Docker

Dois Dockerfiles, duas imagens:

| Imagem | Dockerfile | Contexto (self-consistent) |
|---|---|---|
| API (.NET 10) | `Dockerfile` (raiz) | raiz do monorepo |
| Frontend (React/TS) | `frontend/Dockerfile` | `frontend/` |

A API fica na **raiz** para que plataformas que usam “context = pasta do Dockerfile” (Railway/Render etc.) enviem `src/` + `EnterprisePlatform.slnx` — não a pasta Api sozinha.

Segredos **não** entram na imagem — só em runtime.

**Obrigatório na API (Production):** `ENTERPRISEPLATFORM_CONNECTION_STRING` (Npgsql, `Pooling=true`).

```bash
# API (porta 8080 no container) — contexto = raiz (= pasta do Dockerfile)
docker build -t enterpriseplatform-api .
docker run --rm -p 8080:8080 \
  -e ENTERPRISEPLATFORM_CONNECTION_STRING \
  enterpriseplatform-api

# Frontend (imagem aparte; nginx 8080 → host 3000)
docker build -t enterpriseplatform-frontend ./frontend
docker run --rm -p 3000:8080 enterpriseplatform-frontend

# Compose opcional (lê .env local; copie de .env.example — sem commit de segredos)
cp .env.example .env   # edite só na máquina local
docker compose up --build
```

- API: `http://localhost:8080` (`/api/health`)
- Frontend: `http://localhost:3000`

## Licença

BSD 3-Clause — ver `LICENSE`.
