# ExoApi — Gerenciamento de Projetos

API REST desenvolvida em C# com ASP.NET Core 11, Entity Framework Core e SQL Server para a atividade avaliativa do SENAI.

## Funcionalidades

- Cadastro e login de usuários.
- Senhas armazenadas com hash BCrypt (não são gravadas em texto puro).
- Autenticação JWT (Bearer).
- CRUD de projetos: GET, POST, PUT, PATCH e DELETE.
- Usuários comuns consultam e alteram somente os próprios projetos.
- Exclusão restrita ao perfil `Admin`.
- Validação de dados e datas.
- Tratamento global de exceções e respostas HTTP.
- Documentação interativa via Swagger.

## Estrutura em camadas

- `Controllers`: endpoints HTTP (`AuthController` e `ProjetosController`).
- `Models`: entidades `Usuario` e `Projeto`.
- `DTOs`: contratos de entrada e saída.
- `Data`: contexto e mapeamento do Entity Framework.
- `Services`: regras de negócio dos projetos.
- `Security`: geração e validação de tokens.
- `Middleware`: tratamento centralizado de exceções.
- `database/db.sql`: criação do banco e das tabelas.

## Requisitos

- .NET 11 SDK
- SQL Server (Express ou Developer) e SSMS
- Visual Studio 2022 ou Visual Studio Code com extensão C#
- Postman ou Insomnia (opcional; o Swagger também permite testar)

## 1. Criar o banco

Abra o SSMS, conecte ao seu SQL Server e execute o arquivo `database/db.sql`.

A connection string em `appsettings.json` está configurada para a instância SQL Server Express identificada no computador (`SQLEXPRESS`):

`Server=localhost\SQLEXPRESS;Database=ExoApiDb;Trusted_Connection=True;TrustServerCertificate=True;`

Se a instância do SQL Server tiver outro nome, ajuste o trecho após `localhost\`.

## 2. Configurar a chave JWT

Em `appsettings.json`, substitua `Jwt:Key` por uma chave aleatória longa (mínimo recomendado: 32 caracteres). Não publique uma chave real no GitHub. Em ambiente de produção, use variável de ambiente/secret manager.

## 3. Criar o administrador

No PowerShell, antes de iniciar a API, configure as variáveis (exemplo de desenvolvimento):

```powershell
$env:EXOAPI_ADMIN_EMAIL="admin@exoapi.local"
$env:EXOAPI_ADMIN_PASSWORD="TroqueEstaSenha!2026"
```

Na inicialização, a API cria essa conta como `Admin` se ela ainda não existir. Não use essa senha de exemplo em produção. O cadastro público cria somente usuários `User`.

## 4. Executar

No terminal, dentro da pasta que contém `ExoApi.csproj`:

```bash
dotnet restore
dotnet run
```

A API cria as tabelas automaticamente com base nas entidades caso ainda não existam. O script SQL é fornecido para criação prévia e inspeção do banco.

Com o ambiente Development, abra a URL HTTPS informada no terminal e acrescente `/swagger`, por exemplo:

`https://localhost:7xxx/swagger`

A porta exata será informada pelo `dotnet run`.

## 5. Testar no Swagger ou Postman

### Registrar usuário

`POST /api/auth/registrar`

```json
{
  "nome": "Usuário Teste",
  "email": "usuario@teste.com",
  "senha": "SenhaForte123!"
}
```

Resposta esperada: `201 Created`.

### Login

`POST /api/auth/login`

```json
{
  "email": "usuario@teste.com",
  "senha": "SenhaForte123!"
}
```

Copie o valor de `token` retornado. No Swagger, clique em **Authorize** e informe `Bearer SEU_TOKEN`. No Postman, selecione Bearer Token e cole o token.

### Criar projeto

`POST /api/projetos`

```json
{
  "nome": "Projeto ExoApi",
  "descricao": "Projeto de demonstração para gerenciamento de projetos.",
  "dataInicio": "2026-12-09T00:00:00",
  "dataFim": "2027-03-30T00:00:00",
  "status": "Planejado"
}
```

Resposta esperada: `201 Created`.

### Consultar projetos

- `GET /api/projetos` — lista os projetos do usuário; Admin lista todos.
- `GET /api/projetos/{id}` — consulta um projeto acessível.

Resposta esperada: `200 OK`; se não existir ou não pertencer ao usuário, `404 Not Found`.

### Atualizar projeto

`PUT /api/projetos/{id}` — substitui os campos do projeto:

```json
{
  "nome": "Projeto ExoApi Atualizado",
  "descricao": "Descrição atualizada.",
  "dataInicio": "2026-12-09T00:00:00",
  "dataFim": "2027-04-30T00:00:00",
  "status": "Em andamento"
}
```

`PATCH /api/projetos/{id}` — altera somente os campos enviados:

```json
{
  "status": "Concluído"
}
```

Resposta esperada: `200 OK`.

### Excluir projeto

`DELETE /api/projetos/{id}` — exige token de usuário com perfil `Admin`.

Resposta esperada: `204 No Content`. Sem token: `401 Unauthorized`. Com token de usuário comum: `403 Forbidden`.

## Principais códigos HTTP

| Código | Significado / uso |
|---|---|
| 200 | Consulta ou atualização realizada |
| 201 | Cadastro realizado |
| 204 | Exclusão realizada |
| 400 | Dados inválidos ou regra de negócio violada |
| 401 | Usuário não autenticado ou token inválido |
| 403 | Usuário autenticado sem permissão |
| 404 | Recurso não encontrado ou sem acesso |
| 409 | E-mail já cadastrado |
| 500 | Erro interno tratado pelo middleware |

## Observações de segurança

- Senhas são protegidas com BCrypt.
- O token JWT possui validade configurável.
- A API não retorna hash de senha.
- Usuários comuns não podem consultar/alterar projetos de outras pessoas.
- A exclusão exige o perfil `Admin`.
- Configure segredo JWT e senha administrativa por variáveis seguras antes de publicar/usar fora do ambiente local.

## Publicação no GitHub

1. Crie um repositório público chamado `ExoApi`.
2. Envie o conteúdo desta pasta, incluindo `README.md` e `database/db.sql`.
3. Não envie senhas reais, tokens ou chaves secretas.
4. Copie a URL do repositório público e cole no campo de entrega do AVA.
