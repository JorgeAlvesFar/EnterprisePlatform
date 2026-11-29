# EnterprisePlatform

Plataforma corporativa de comunicação — monorepo (.NET 10 + React/TypeScript).

## Layout

```text
EnterprisePlatform.slnx
docker-compose.yml       # opcional (api + frontend)
src/
  Domain/
  Application/
  Infrastructure/
  SourceGenerator/
  Api/EnterprisePlatform.Api/   # host + Dockerfile da API
  orm/
frontend/                       # shell React/TS + Dockerfile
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

Dois Dockerfiles (cada um junto do respectivo app, como o frontend):

| Imagem | Dockerfile | Contexto de build |
|---|---|---|
| API (.NET 10) | `src/Api/EnterprisePlatform.Api/Dockerfile` | **raiz do monorepo** (ProjectReferences) |
| Frontend (React/TS) | `frontend/Dockerfile` | `frontend/` |

Na API o Dockerfile fica no projeto Api (mesmo padrão do frontend), mas o **context** precisa ser a raiz — Domain/Application/Infrastructure/orm não cabem só na pasta Api. Em Railway/Render: Root Directory = raiz do repo; path do Dockerfile = `src/Api/EnterprisePlatform.Api/Dockerfile`.

Segredos **não** entram na imagem — só em runtime.

**Obrigatório na API (Production):** `ENTERPRISEPLATFORM_CONNECTION_STRING` (Npgsql, `Pooling=true`).

```bash
# API — Dockerfile no Api, context = raiz
docker build -f src/Api/EnterprisePlatform.Api/Dockerfile -t enterpriseplatform-api .
docker run --rm -p 8080:8080 \
  -e ENTERPRISEPLATFORM_CONNECTION_STRING \
  enterpriseplatform-api

# Frontend — Dockerfile e context em frontend/
docker build -t enterpriseplatform-frontend ./frontend
docker run --rm -p 3000:8080 enterpriseplatform-frontend

cp .env.example .env   # só na máquina local
docker compose up --build
```

- API: `http://localhost:8080` (`/api/health`)
- Frontend: `http://localhost:3000`

## Licença

BSD 3-Clause — ver `LICENSE`.
