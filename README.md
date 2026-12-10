ExoApi

API REST desenvolvida em C# com ASP.NET Core para gerenciamento de projetos.

Tecnologias utilizadas

C#

ASP.NET Core 11

Entity Framework Core

SQL Server

Swagger

Funcionalidades

Cadastro e autenticação de usuários.

Gerenciamento de projetos.

Consulta, criação, atualização e exclusão de projetos (CRUD).

Autenticação e autorização com JWT.

Tratamento de exceções.

Documentação da API com Swagger.

Como executar

Clone este repositório.

Configure a conexão com o SQL Server no arquivo appsettings.json.

Abra o terminal na pasta do projeto e execute:

dotnet restore
dotnet build
dotnet run

Acesse /swagger no endereço indicado pelo terminal para visualizar e testar os endpoints.
