# MS.AccountManager

API de gerenciamento de clientes construída em C# com ASP.NET Core sobre .NET 8, SQL Server/LocalDB e Dapper. A solução também contém testes automatizados para a camada de aplicação.

## Requisitos

- Windows, para executar o SQL Server LocalDB.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- SQL Server Express LocalDB, disponível pelo Visual Studio Installer (componente SQL Server Express LocalDB) ou pelo instalador do SQL Server Express.
- Git, para clonar o repositório.

> O LocalDB é usado para desenvolvimento local. A aplicação cria o banco e a tabela na inicialização; não é necessário iniciar Docker.

## Clonar o repositório

```powershell
git clone https://github.com/VanMachado/MS.AccountManager.git
cd MS.AccountManager
```

A solução fica dentro de `src`.

## Preparar o LocalDB

Confira se a instância está disponível:

```powershell
sqllocaldb info MSSQLLocalDB
```

Se a instância existir, inicie-a:

```powershell
sqllocaldb start MSSQLLocalDB
```

A connection string de desenvolvimento usa a instância padrão `MSSQLLocalDB`, autenticação integrada do Windows e o banco `AccountManager`.

## Configurar a aplicação

O projeto lê as configurações da seção `Database`. Como o repositório não inclui uma configuração local dessa seção, crie o arquivo `src/MS.AccountManager/appsettings.Development.json` com:

```json
{
  "Database": {
    "ConnectionString": "Server=(localdb)\\MSSQLLocalDB;Database=AccountManager;Trusted_Connection=True;Encrypt=False;Pooling=true;Min Pool Size=5;Max Pool Size=100;Connect Timeout=30;Application Name=MS.AccountManager",
    "WarmUpConnections": 5
  }
}
```

Esse arquivo deve ser mantido localmente e não precisa ser versionado. Se sua instância LocalDB tiver outro nome, substitua `MSSQLLocalDB` na connection string.

## Restaurar, compilar e testar

Execute os comandos a partir da raiz do repositório:

```powershell
dotnet restore .\src\MS.AccountManager.slnx
dotnet build .\src\MS.AccountManager.slnx
dotnet test .\src\MS.AccountManager.slnx
```

Os testes automatizados são unitários e não precisam de uma instância SQL Server.

## Executar a API

No PowerShell, a partir da raiz do repositório:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project .\src\MS.AccountManager\MS.AccountManager.API.csproj
```

Na primeira inicialização, o `DatabaseInitializer` cria o banco `AccountManager` e a tabela `dbo.Clients`, caso ainda não existam. Em ambiente `Development`, também insere registros de exemplo quando a tabela está vazia. O aquecimento do pool de conexões ocorre depois da inicialização do banco.

A documentação Swagger é habilitada somente em `Development`. Abra o endereço informado no console com `/swagger` ao final, por exemplo `http://localhost:5191/swagger` — use a porta que aparecer no seu terminal.

## Endpoints de clientes

A base das rotas é `/api/clients`.

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/api/clients` | Cria um cliente; o banco gera o `id`. |
| `GET` | `/api/clients?page=1&pageSize=20` | Lista clientes com paginação. `pageSize` aceita de 1 a 100. |
| `GET` | `/api/clients/{id}` | Busca um cliente por ID. |
| `PUT` | `/api/clients/{id}` | Atualiza o cliente; o ID vem da rota. |
| `DELETE` | `/api/clients/{id}` | Exclui um cliente. |

### Criar cliente

Use `status: 0` para `ACTIVE` e `status: 1` para `INACTIVE`.

```json
{
  "clientName": "Alex Silva",
  "document": "12345678900",
  "status": 0
}
```

Exemplo com PowerShell (substitua a URL pela que a aplicação informou):

```powershell
$baseUrl = "http://localhost:5191"
$body = @{
  clientName = "Alex Silva"
  document = "12345678900"
  status = 0
} | ConvertTo-Json

Invoke-RestMethod `
  -Method Post `
  -Uri "$baseUrl/api/clients" `
  -ContentType "application/json" `
  -Body $body
```

### Consultar a lista paginada

```http
GET /api/clients?page=1&pageSize=20
```

A resposta de sucesso contém a página e os dados dos clientes. No comportamento atual, uma página sem itens é representada como falha `ClientNotFound`; para ver os dados iniciais, execute a aplicação no ambiente `Development` e consulte a primeira página.

## Banco e seed local

O seed só é executado quando `ASPNETCORE_ENVIRONMENT` está definido como `Development`, e só insere dados se `dbo.Clients` estiver vazia. O seed atual usa `Status = 1`, que corresponde a `INACTIVE` no enum `AccountStatus`.

Para inspecionar os dados, conecte o Pesquisador de Objetos do SQL Server do Visual Studio a `(localdb)\\MSSQLLocalDB` e abra `AccountManager` → `dbo.Clients`.

Para apagar apenas o banco de teste, conecte-se à instância e execute:

```sql
ALTER DATABASE AccountManager SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE AccountManager;
```

Na próxima inicialização em `Development`, o inicializador recria banco, tabela e seed. Para parar ou remover a instância LocalDB:

```powershell
sqllocaldb stop MSSQLLocalDB
sqllocaldb delete MSSQLLocalDB
```

> Remover a instância LocalDB é diferente de remover somente o banco e pode afetar outros projetos que usem a mesma instância.

## Solução

A solução contém os projetos:

- `MS.AccountManager` — API ASP.NET Core e controllers.
- `MS.AccountManager.Application` — serviços da aplicação.
- `MS.AccountManager.Domain` — entidades, enums e interfaces de domínio.
- `MS.AccountManager.Infra` — repositórios Dapper, conexão, inicialização e seed do banco.
- `MS.AccountManager.Crosscuting` — DTOs, resultados, configurações e constantes compartilhadas.
- `MS.AccountManager.Test` — testes unitários.
