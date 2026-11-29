# EnterprisePlatform

Plataforma corporativa de comunicação — monorepo (.NET 10 + React/TypeScript).

## Layout

```text
EnterprisePlatform.slnx
docker-compose.yml
src/                            # context do build da API
  Domain/
  Application/
  Infrastructure/
  SourceGenerator/
  Api/EnterprisePlatform.Api/   # host + Dockerfile da API
  orm/
frontend/                       # context + Dockerfile do frontend
```

Regra de fronteira: **somente Infrastructure** referencia o ORM. Application depende de interfaces próprias.

Domínios (placeholders iniciais): Identity · Organization · Access Control · Messaging · Realtime · Media · Cryptography · Audit — entidades, portas de leitura, adaptadores e controllers por módulo (`/api/users`, `/api/organizations`, `/api/conversations`, … + `/swagger`).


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

Dois Dockerfiles (cada um junto do respectivo app):

| Imagem | Dockerfile | Contexto |
|---|---|---|
| API (.NET 10) | `src/Api/EnterprisePlatform.Api/Dockerfile` | `src/` |
| Frontend (React/TS) | `frontend/Dockerfile` | `frontend/` |

O context da API é `src/` para o Dockerfile alcançar Domain/Application/Infrastructure/orm (ProjectReferences). Em Railway/Render: Root Directory = `src`; Dockerfile = `Api/EnterprisePlatform.Api/Dockerfile`.

Segredos **não** entram na imagem — só em runtime.

**Obrigatório na API (Production):** `ENTERPRISEPLATFORM_CONNECTION_STRING` (Npgsql, `Pooling=true`).

```bash
# API — Dockerfile no Api, context = src/
docker build -f src/Api/EnterprisePlatform.Api/Dockerfile -t enterpriseplatform-api src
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
