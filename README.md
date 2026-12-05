# API de Todo Items

API REST construída com ASP.NET Core e .NET 10 para criar, consultar, atualizar e remover itens.

## Requisitos

- .NET SDK 10

## Executar localmente

Na raiz do projeto:

```bash
dotnet restore
dotnet run
```

O perfil de desenvolvimento disponibiliza a API em `http://localhost:5216`. A interface Swagger fica em `http://localhost:5216/swagger`, e a especificação OpenAPI em `http://localhost:5216/openapi/v1.json`.

No Swagger, use **Try it out**, preencha o parâmetro `id` com um número e clique em **Execute**. `{id}` representa o valor na rota; não deve ser enviado literalmente.

## Endpoints

| Método | Rota | Resultado |
| --- | --- | --- |
| `GET` | `/TodoItems` | Lista os itens (`200 OK`). |
| `GET` | `/TodoItems/{id}` | Busca um item (`200 OK` ou `404 Not Found`). |
| `POST` | `/TodoItems` | Cria um item (`201 Created`) e retorna a URL do recurso no cabeçalho `Location`. |
| `PUT` | `/TodoItems/{id}` | Atualiza um item (`204 No Content`); o `id` do corpo deve corresponder ao da rota. |
| `DELETE` | `/TodoItems/{id}` | Remove um item (`204 No Content` ou `404 Not Found`). |

### Criar um item

```http
POST /TodoItems
Content-Type: application/json

{
  "name": "Comprar leite",
  "isComplete": false,
  "secret": null
}
```

A resposta inclui o `id` criado. Use esse valor nas rotas de consulta, atualização e remoção, por exemplo `GET /TodoItems/1`.

### Atualizar um item

```http
PUT /TodoItems/1
Content-Type: application/json

{
  "id": 1,
  "name": "Comprar leite",
  "isComplete": true,
  "secret": null
}
```

## Armazenamento

Os dados são mantidos em um banco EF Core em memória. Eles não persistem após o encerramento ou reinício da aplicação.

## Docker

Para criar e executar a imagem localmente:

```bash
docker build -t api-testes .
docker run --rm -p 8080:8080 api-testes
```

A API ficará disponível em `http://localhost:8080`. O container usa o ambiente `Production`, no qual a interface Swagger não é habilitada.

## Testes manuais

O arquivo [`api-teste.http`](api-teste.http) contém exemplos de requisições para os endpoints. Ele pode ser executado por uma extensão de cliente HTTP do VS Code; ajuste o `id` de exemplo para um item existente.
