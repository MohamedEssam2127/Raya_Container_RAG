# Raya RAG

## Qdrant Cloud

1. Create a Qdrant Cloud cluster in the [Qdrant Cloud Console](https://cloud.qdrant.io/) or choose an existing cluster.
2. Copy its hostname (without `https://`) and create or copy a **database API key**. Do not commit the key or paste it into chat.
3. In PowerShell, set the connection values for the current terminal session:

   ```powershell
   $env:Qdrant__Host = "your-cluster-hostname"
   $env:Qdrant__ApiKey = "your-database-api-key"
   ```

   The API uses TLS and gRPC port `6334` by default. If your cluster specifies a different gRPC port, set `$env:Qdrant__Port` accordingly.

4. Start the API:

   ```powershell
   dotnet run --project Raya_RAG
   ```

5. Check the connection at `/api/qdrant/health` (or in Swagger UI at `/swagger`).

The official .NET SDK is used to connect to Qdrant Cloud. The API exits with a configuration error if `Qdrant__Host` or `Qdrant__ApiKey` is missing. The Cloud connection settings can also be supplied through any ASP.NET Core configuration provider.
