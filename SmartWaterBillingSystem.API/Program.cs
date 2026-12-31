var builder = WebApplication.CreateBuilder(args);
builder.ConfigureApiServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationRegistration();
builder.Services.AddOpenApiConfiguration();
builder.Services.AddAIServices(builder.Configuration);
var app = builder.Build();
app.ConfigureApiPipeline();
//app.MapAIDiagnostics();
if (app.Environment.IsDevelopment())
{
    //app.MapGet("/ai/qdrant-check", async (VectorStoreCollection<Guid, KnowLedgeChunkRecord> collection) =>
    //{
    //    await collection.EnsureCollectionExistsAsync();
    //    return Results.Ok(new { collection = collection.Name, exists = await collection.CollectionExistsAsync() });
    //});

    app.MapGet("/ai/ingest-check", async (KnowLedgeIngestionService ingestion, CancellationToken CancellationToken) =>
    {
        Results.Ok(await ingestion.IngestAsync(CancellationToken));
    });
}

app.Run();
