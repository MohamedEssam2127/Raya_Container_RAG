# Raya RAG Project

Welcome to the Raya RAG repository.

## Documentation

All project documentation is organized in the [`docs/`](./docs) folder:

- **[docs/Overview.md](./docs/Overview.md)**: High-level architecture, container database schema, status lookup (1–11), and bot response logic for yard workers.
- **[docs/QDRANT_SETUP_GUIDE.md](./docs/QDRANT_SETUP_GUIDE.md)**: Qdrant Cloud connection, secret management (`appsettings.Local.json`), and Swagger endpoints.

---

## Quick Run

```powershell
dotnet run --project Raya_RAG
```
Navigate to `https://localhost:7107/swagger` to inspect and test the API.
