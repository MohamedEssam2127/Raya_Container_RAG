using Raya_RAG.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Load private secrets from appsettings.Local.json (kept safe from Git)
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// 1. Register Qdrant Client & Service
builder.Services.AddQdrant(builder.Configuration);

// 2. Register SQL Server (EF Core) & Container Service
builder.Services.AddSqlServer(builder.Configuration);

// Register Semantic Kernel, Gemini, and the RAG agent.
builder.Services.AddGeminiAgent(builder.Configuration);

// 3. Register Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 3. Configure HTTP Pipeline & Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// 4. Map Routes
// Open Swagger UI by default at root
app.MapGet("/", () => Results.Redirect("/swagger"));

// Map API Controllers (QdrantController)
app.MapControllers();

app.Run();
