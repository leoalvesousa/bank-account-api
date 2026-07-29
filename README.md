# Bank Account API

API REST em ASP.NET Core 8 para cadastro de usuários, autenticação JWT e gestão de contas bancárias (criação, consulta, depósito, saque e exclusão). Os dados persistem em **SQL Server** via **Entity Framework Core**.

## Funcionalidades

- Registro e login de usuários com senha hasheada (`PasswordHasher`)
- Emissão de token **JWT** para rotas protegidas
- CRUD de contas bancárias com regras de domínio (saldo, depósito, saque)
- Documentação interativa com **Swagger** (ambiente Development)
- Banco SQL Server via **Docker Compose**

## Stack

| Tecnologia | Uso |
|------------|-----|
| .NET 8 | Web API |
| Entity Framework Core 8 | ORM e migrations |
| SQL Server | Persistência |
| JWT Bearer | Autenticação |
| Swashbuckle | OpenAPI / Swagger |
| DotNetEnv | Variáveis de ambiente (`.env`) |

## Arquitetura

```
Controllers  →  Services  →  Repositories  →  AppDbContext
     ↓              ↓
   DTOs         Models (domínio)
```

- **Models**: entidades `Account` e `User` com validações e regras de negócio.
- **DTOs**: contratos de entrada/saída da API.
- **Interfaces / Repositories / Services**: separação de responsabilidades e testabilidade.

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para o SQL Server local)
- [EF Core CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) (para aplicar migrations):

  ```bash
  dotnet tool install --global dotnet-ef
  ```

## Configuração

### 1. Variáveis de ambiente

Copie o template e defina senhas **locais** (não commite o `.env`):

```bash
copy .env.example .env
```

Edite `.env` com senha forte para o SQL Server (maiúscula, minúscula, número e símbolo). Em dev com usuário `sa`, use a **mesma** senha em `MSSQL_SA_PASSWORD` e `DB_PASSWORD`.

Segredos (banco e JWT) ficam **somente** no `.env`. O repositório traz apenas `.env.example` com placeholders.

### 2. Subir o SQL Server

Com o `.env` criado, na raiz do projeto:

```bash
docker compose up -d
```

O SQL Server fica em **127.0.0.1:1433** (somente localhost). O Compose falha se `MSSQL_SA_PASSWORD` não estiver definida no `.env`.

### 3. Criar o banco (migrations)

```bash
dotnet ef database update
```

## Executar a API

```bash
dotnet run
```

Perfis em `Properties/launchSettings.json`:

| Perfil | URL |
|--------|-----|
| HTTP | http://localhost:5049 |
| HTTPS | https://localhost:7031 |

Em **Development**, o Swagger abre em:

- http://localhost:5049/swagger

## Autenticação

1. **Registrar** — `POST /api/auth/register` (público)
2. **Login** — `POST /api/auth/login` (público) → retorna `{ "token": "..." }`
3. Nas rotas de contas, envie o header:

   ```http
   Authorization: Bearer {seu_token_jwt}
   ```

No Swagger, use **Authorize** e informe `Bearer {token}`.

## Endpoints

### Auth (sem JWT)

| Método | Rota | Descrição |
|--------|------|-----------|
| `POST` | `/api/auth/register` | Cria usuário |
| `POST` | `/api/auth/login` | Retorna JWT |

**Register — corpo (JSON):**

```json
{
  "name": "Maria Silva",
  "email": "maria@email.com",
  "password": "SenhaForte123"
}
```

**Login — corpo (JSON):**

```json
{
  "email": "maria@email.com",
  "password": "SenhaForte123"
}
```

**Resposta do login:**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

### Contas (requer JWT)

Base: `/api/Accounts`

| Método | Rota | Descrição |
|--------|------|-----------|
| `POST` | `/api/Accounts` | Cria conta (número gerado, saldo inicial 0) |
| `GET` | `/api/Accounts` | Lista todas |
| `GET` | `/api/Accounts/{id}` | Busca por ID |
| `PUT` | `/api/Accounts/{id}` | Atualiza nome do titular |
| `DELETE` | `/api/Accounts/{id}` | Remove conta |
| `POST` | `/api/Accounts/{id}/deposit` | Depósito (corpo: valor decimal JSON) |
| `POST` | `/api/Accounts/{id}/withdraw` | Saque (corpo: valor decimal JSON) |

**Criar conta:**

```json
{
  "holderName": "João Souza"
}
```

**Resposta de conta:**

```json
{
  "id": 1,
  "holderName": "João Souza",
  "accountNumber": "4821",
  "balance": 100.50
}
```

**Depósito / saque** — corpo JSON com número decimal, por exemplo:

```json
50.00
```

### Regras de negócio (conta)

- Nome do titular obrigatório (máx. 100 caracteres).
- Depósito e saque exigem valor **maior que zero**.
- Saque falha se não houver saldo suficiente (`Insufficient funds`).

## Estrutura do projeto

```
BankAccountApi/
├── Controllers/       # AuthController, AccountsController
├── Services/          # UserService, TokenService, AccountService
├── Repositories/      # Acesso a dados
├── Interfaces/        # Contratos dos serviços e repositórios
├── Models/            # Account, User
├── DTOs/              # Request/response
├── Data/              # AppDbContext
├── Migrations/        # Schema SQL Server
├── Program.cs         # DI, JWT, Swagger, EF
├── docker-compose.yml # SQL Server (senha via .env)
├── .env.example       # Template de variáveis
└── appsettings.json   # Logging (sem segredos)
```

## Exemplo rápido (curl)

```bash
# Login
curl -X POST http://localhost:5049/api/auth/login ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"maria@email.com\",\"password\":\"SenhaForte123\"}"

# Listar contas (substitua TOKEN)
curl http://localhost:5049/api/Accounts ^
  -H "Authorization: Bearer TOKEN"
```

## Licença

Projeto de exemplo/educacional — ajuste licença conforme necessário.
