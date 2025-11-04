# 📘 Agenda API (ASP.NET Core 9 + EF Core + SQLite)

API do desafio Agenda com CRUD de contatos, autenticação JWT, filtros de busca e documentação via Swagger.

🚀 Stack

.NET 9 – ASP.NET Core Web API

Entity Framework Core – ORM

SQLite – banco simples em arquivo

JWT Bearer – autenticação

Swagger – documentação interativa

### 📁 Estrutura (resumo)

```
AgendaApi/
├── Controllers/
│   ├── ContactsController.cs   # CRUD e filtros
│   └── AuthController.cs       # /api/Auth/login (JWT)
├── Data/
│   └── AppDbContext.cs
├── Migrations/                 # EF Core migrations
├── Models/
│   └── Contact.cs
├── Program.cs                  # DI, CORS, Swagger, JWT, DbContext
├── appsettings.json            # ConnectionStrings
└── Dockerfile
```

### Compose

```
version: "3.8"

services:
  api:
    image: agenda-back
    container_name: agenda-api
    ports:
      - "5293:8080"
    volumes:
      - agenda_data:/app  # persistência do banco SQLite
    restart: always

volumes:
  agenda_data:
```
