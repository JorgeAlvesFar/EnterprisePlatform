# RES.Repository.ADO

ORM leve baseado em ADO.NET para aplicações com alta taxa de persistência e integrações.

## Objetivo

O RES.Repository.ADO foi criado para reduzir custo de materialização e persistência repetitiva em aplicações com alto volume de escrita, mantendo baixo acoplamento e evitando interpretação constante do modelo em runtime.

O foco principal é:

- Persistência otimizada
- Materialização automática
- Metadata cacheado em memória
- Baixo overhead estrutural
- Integração simples com DI
- Suporte a relacionamentos
- Suporte a Json/Jsonb
- Baixa dependência de infraestrutura na aplicação consumidora

---

## Recursos

### Metadata cacheado

Estruturas de entidades são interpretadas apenas uma vez por processo.

Evita:

- Reflection repetido
- Descoberta contínua de propriedades
- Reinterpretação de relacionamentos
- Reconstrução de estrutura de persistência

---

### Mapeamento automático

Exemplo:

```csharp
public class Benefit : Entity
{
    [Column("ProductId")]
    public Product Product { get; set; }

    [Column("ModuleId")]
    public Module Module { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }
}
```

Consulta:

```csharp
var benefit =
    repository.First<Benefit>();
```

Materialização:

```text
ProductId → Product.Id
ModuleId → Module.Id
Name → Name
Description → Description
```

---

### Json / Jsonb

```csharp
public class Configuration
{
    [Column(DbType = NpgsqlDbType.Jsonb)]
    public Settings Settings { get; set; }
}
```

`DbType` usa valores de `NpgsqlDbType` diretamente (pacote `npgsqlrepository.abstractions`).

---

### IRepositoryQuery (fachada fluente)

DataAccess/repositórios declaram SQL e filtros; o ORM executa, materializa e pagina:

```csharp
return _query.Read<UserModel>(connection)
    .Query(sqlBase)
    .Filters(query)
    .Paginated(query)
    .ToPaginatedResult(); // extensão na app, ou use PaginatedData<T> do ORM

// parâmetros avulsos (com ou sem @ no nome)
return _query.Read<User>(connection)
    .Query(sql)
    .Parameter("UserId", id)
    .Single();

// escalar: mesmo Read<T> da entidade/modelo; o tipo do retorno vai em Scalar<TScalar>
var total = _query.Read<UserModel>(connection)
    .Query("SELECT COUNT(1) FROM public.\"Users\" WHERE \"DeletedAt\" IS NULL")
    .Scalar<int>();
```

Conversão Json/Jsonb ocorre automaticamente durante:

- leitura
- escrita
- serialização

---

## Registro

Exemplo:

```csharp
builder.Services.AddRepository(options =>
{
    options.ConnectionString =
        configuration.GetConnectionString("Default");
});
```

---

## Operações

Exemplo:

```csharp
var user =
    repository.First<User>();

repository.Insert(entity);

repository.Update(entity);

repository.Delete(entity);
```

---

## Estrutura interna

A implementação permanece isolada do consumidor.

Exposto:

- IRepository
- IUnitOfWork
- Configurações
- Atributos de mapeamento

Interno:

- Metadata
- Cache
- Reflection
- Materializadores
- Conversores
- Implementações ADO

---

## Arquitetura

```text
Application
        ↓
Domain
        ↓
Repository Contract
        ↓
RES.Repository.ADO
        ↓
Database
```

---

## Requisitos

- .NET 10+
- PostgreSQL
- Npgsql

---

## Observações

Este projeto foi construído com foco em:

- integrações
- alto volume de persistência
- baixa repetição estrutural
- simplicidade de consumo
- desacoplamento da aplicação
