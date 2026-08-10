# BookstoreManager

API REST em .NET 8 para gerenciar livros de uma livraria (CRUD completo, validações e documentação via Swagger).

Observação: "Esse foi um projeto desafio proposto pelo curso de formação de C# com .NET da Rocketseat onde o objetivo era: Construir uma API REST em .NET para gerenciar livros de uma livraria, com CRUD completo, validações, documentação via Swagger e herança entre classes para organizar o domínio. E foi com grande prazer que finalizei este desafio e deixo público para as demais pessoas possam vê-lo"

Pré-requisitos
- .NET 8 SDK instalado (dotnet --version deve retornar 8.x)
- Visual Studio 2022/2026 ou VS Code / qualquer editor + dotnet CLI

Como executar
1. Pelo terminal (na raiz do repositório):

   dotnet build
   dotnet run --project BookstoreManager.csproj

   A aplicação por padrão é exposta em http://localhost:5003 e https://localhost:7082 (definido em Properties/launchSettings.json).

2. Pelo Visual Studio: abra `BookstoreManager.slnx` e execute (F5) o projeto BookstoreManager.

Documentação (Swagger)
- Em ambiente de Development o Swagger está habilitado. Após executar a API, acesse: http://localhost:5003/swagger

Endpoints principais
- GET    /api/book               — lista livros (retorna dados mínimos)
- GET    /api/book/{id}          — obtém livro por id (retorna dados completos)
- POST   /api/book               — cria um livro (body JSON)
- PUT    /api/book/{id}          — atualiza um livro (body JSON)
- DELETE /api/book/{id}          — remove um livro

Modelos (JSON)
- Request (POST/PUT):

  {
	"title": "Título do livro",
	"author": "Nome do autor",
	"genres": "Ficcao", // valores válidos: Ficcao, Romance, Misterio, Terror, Comedia, Suspense
	"price": 49.90,
	"stock": 10
  }

- Response (mínimo):

  {
	"id": "guid",
	"title": "Título do livro",
	"author": "Nome do autor",
	"price": 49.90
  }

Observações importantes
- O repositório utiliza armazenamento em memória (ServiceBook). Todos os dados são perdidos ao reiniciar a aplicação.
- Validações implementadas: gênero válido, price/stock >= 0, tamanho mínimo/máximo para título e autor, e unicidade por título+autor.
- Há um arquivo de exemplo HTTP: BookstoreManager.http (usa http://localhost:5003 como base).

Testes rápidos com curl
- Criar:

  curl -X POST http://localhost:5003/api/book \
	-H "Content-Type: application/json" \
	-d '{"title":"Meu Livro","author":"Autor","genres":"Ficcao","price":39.9,"stock":5}'

- Listar:

  curl http://localhost:5003/api/book

Contribuições
- Pull requests são bem-vindos. Abra uma issue para discutir mudanças maiores.

