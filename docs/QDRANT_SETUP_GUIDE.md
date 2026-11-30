# Qdrant Cloud Setup & Project Structure Guide

This guide explains the separated, clean project structure for `Raya_RAG`.

---

## 1. Project Structure

```
Raya_RAG/
├── Program.cs                         # Clean entry point (~35 lines)
├── appsettings.json                   # General configuration
├── appsettings.Local.json             # Private Qdrant credentials (git-ignored)
├── Controllers/
│   └── QdrantController.cs           # API Controller exposing Qdrant endpoints
├── Services/
│   ├── IQdrantService.cs              # Service interface (CheckHealth, ListCollections)
│   └── QdrantService.cs               # Concrete Qdrant implementation
└── Extensions/
    └── QdrantExtensions.cs            # Reads config & registers QdrantClient + Services
```

---

## 2. API Endpoints (Visible in Swagger)

When you run the app, **Swagger UI** opens automatically at `/swagger`:

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/qdrant/health` | Health check to verify Qdrant Cloud connection |
| `GET` | `/api/qdrant/collections` | Lists all collections in your Qdrant cluster |

---

## 3. How to Run

1. In Visual Studio, restart the application (**Shift + F5** then **F5**).
2. Swagger UI will open automatically in your browser.
3. Test `/api/qdrant/health` and `/api/qdrant/collections` directly from Swagger.
