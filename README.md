# EnterprisePlatform

Plataforma corporativa de comunicação — monorepo (.NET 10 + React/TypeScript).

## Arquitetura (base Resolutis Hub)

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
# Swagger: /swagger

cd frontend && npm install && npm run dev
```

### Docker

```bash
docker build -f src/Api/EnterprisePlatform.Api/Dockerfile -t enterpriseplatform-api src
docker run --rm -p 8080:8080 -e ENTERPRISEPLATFORM_CONNECTION_STRING enterpriseplatform-api

docker build -t enterpriseplatform-frontend ./frontend
```

## Licença

BSD 3-Clause — ver `LICENSE`.
