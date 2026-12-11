# LH-Pets API

Projeto academico - SENAI
Curso: Programador Full Stack
Disciplina: Codificacao para Back-End
Aluno: Samey Rangel Filippin

## Objetivo

API REST para cadastro e consulta de clientes e seus pets.

## Tecnologias

- C#
- ASP.NET Core 10
- Swagger
- Colecoes em memoria
- Git e GitHub

## Arquitetura

- Models: estrutura das entidades.
- Controllers: recebimento das requisicoes HTTP.
- Data: armazenamento compartilhado em memoria.

## Endpoints

| Metodo | Rota | Funcionalidade |
|---|---|---|
| GET | /api/clientes | Listar clientes |
| POST | /api/clientes | Cadastrar cliente |
| GET | /api/pets | Listar pets |
| POST | /api/pets | Cadastrar pet |
| GET | /api/pets/cliente/{clienteId} | Filtrar pets por cliente |

## Regras de negocio

- Identificadores gerados automaticamente.
- Validacao dos campos obrigatorios.
- Vinculo dos pets a clientes existentes.
- Filtragem pelo ClienteId.
- Sincronizacao de acessos simultaneos.

## Respostas HTTP

- 200: Consulta realizada com sucesso.
- 201: Cadastro realizado com sucesso.
- 400: Dados invalidos.
- 404: Cliente nao encontrado.

## Como executar

Requisito: .NET SDK 10.

    dotnet restore
    dotnet build
    dotnet run --urls "http://localhost:5106"

Acessar o Swagger:

http://localhost:5106/swagger

## Armazenamento

Os dados sao armazenados em memoria.
Ao encerrar a aplicacao, os registros sao descartados.
Nao e necessario instalar um banco de dados.

## Testes

Foram realizados testes de cadastro, consulta,
relacionamento, filtragem e rejeicao de dados invalidos.

Projeto academico desenvolvido com apoio do ChatGPT
na implementacao e no aprendizado dos conceitos.
Testes executados localmente pelo estudante.
