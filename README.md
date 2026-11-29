# EnterprisePlatform

Plataforma corporativa de comunicação — monorepo (.NET 10 + React/TypeScript).

## Arquitetura

```text
Controller (API)
  ├─ Validator
  ├─ IUnitOfWork.BeginTransaction / Commit   ← escrita
  └─ IXxxService (Application)
        └─ IXxxRepository (porta na Application)
              └─ XxxRepository (Infrastructure / SQL / ORM)
```

- API **não** chama Repository/SQL.
- Application **não** Commit/Rollback.
- Infrastructure **não** inicia transação.
- DI por convenção (`*Service`, `*Repository`, `*Validator`) via SourceGenerator.
- Domain: entidades herdam `Entity` (Id, CreatedAt/User, UpdatedAt/User, DeletedAt).

## Layout

```text
EnterprisePlatform.slnx
src/Domain | Application | Infrastructure | Api | SourceGenerator | orm
frontend/
```

## Connection string

Somente env `ENTERPRISEPLATFORM_CONNECTION_STRING` (Npgsql, `Pooling=true`). Nunca em appsettings commitados.

## Run

```bash
dotnet build EnterprisePlatform.slnx
dotnet run --project src/Api/EnterprisePlatform.Api
# Swagger: /swagger  |  API: http://localhost:5227

cd frontend && npm install && npm run dev
# http://localhost:5173  (proxy /api → API)
```

### Login inicial (validação)

Usuário seed (Development em memória, ou Postgres quando `ENTERPRISEPLATFORM_CONNECTION_STRING` estiver definida):

- E-mail: `admin@enterprise.local`
- Senha: `ChangeMe!123`

Endpoints: `POST /api/auth/login`, `GET /api/auth/me` (Bearer).

### Docker

```bash
docker build -f src/Api/EnterprisePlatform.Api/Dockerfile -t enterpriseplatform-api src
docker run --rm -p 8080:8080 -e ENTERPRISEPLATFORM_CONNECTION_STRING enterpriseplatform-api

docker build -t enterpriseplatform-frontend ./frontend
```

## Licença

BSD 3-Clause — ver `LICENSE`.
