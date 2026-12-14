# SistematizeiApi

API REST em ASP.NET Core (C#) com CRUD completo de clientes, criada como parte do meu plano de estudos para a primeira vaga como desenvolvedor júnior .NET.

Os clientes de exemplo são os mesmos do meu projeto de banco de dados [SISTEMATIZEI](https://github.com/Diego8730/SISTEMATIZEI), em SQL Server. Nesta primeira versão os dados ficam em memória; a próxima etapa é ligar a API ao banco de dados.

## Endpoints

| Método | Endereço | O que faz |
| --- | --- | --- |
| GET | `/clientes` | Lista todos os clientes |
| POST | `/clientes` | Cadastra um cliente novo, com Id automático |
| PUT | `/clientes/{id}` | Edita o cliente do Id informado |
| DELETE | `/clientes/{id}` | Apaga o cliente do Id informado |

## Como rodar

Pré-requisito: .NET SDK instalado.

```powershell
dotnet run --project SistematizeiApi
```

A API sobe em `http://localhost:5132`. Para testar a listagem, abra `http://localhost:5132/clientes` no navegador.

Para cadastrar um cliente pelo terminal:

```powershell
Invoke-RestMethod -Method Post -Uri "http://localhost:5132/clientes" -ContentType "application/json" -Body '{"nome":"Diego Farias","email":"diego@email.com"}'
```

## O que pratiquei neste projeto

- Criação de API em ASP.NET Core com Minimal APIs
- Endpoints GET, POST, PUT e DELETE
- Classe `Cliente` com propriedades e lista em memória
- Geração automática de Id, no mesmo espírito do `IDENTITY` do SQL Server
- Respostas HTTP adequadas: 201 Created, 200 OK, 204 No Content e 404 Not Found
