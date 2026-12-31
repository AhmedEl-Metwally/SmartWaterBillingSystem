namespace SmartWaterBillingSystem.AI.Rag
{
    public class KnowLedgeIngestionService(KnowLedgeBaseloader loader, IEmbeddingGenerator<string, Embedding<float>> generator, VectorStoreCollection<Guid, KnowLedgeChunkRecord> collection, IOptions<AISettings> options, ILogger<KnowLedgeIngestionService> logger)
    {
        private const int BatchSize = 16;
        private const int MaxStoredCunks = 10_000;

        public async Task<IngestionReport> IngestAsync(CancellationToken cancellationToken = default)
        {
            var timer = Stopwatch.StartNew();
            var ollamo = options.Value.Ollama;

            var chunk = await loader.LoadAsync(cancellationToken);
            if (chunk.Count == 0)
                throw new InvalidOperationException("No chunks were loaded. Nothing was changed.");

            var records = chunk.Select(C => new KnowLedgeChunkRecord
            {
                Id = KnowLedgeChunkRecord.CreateKey(C.Source, C.Section),
                ChunkId = $"{C.Source}#{C.Section}",
                Source = C.Source,
                Title = C.Title,
                Section = C.Section,
                Language = C.Language,
                Text = C.Text,
                ContentHash = KnowLedgeChunkRecord.CreateContentHash(ollamo.EmbeddingModel, ollamo.DocumentPrefix, C.Text)
            }).ToList();

            var duplicate = records.GroupBy(R => R.Id).FirstOrDefault(G => G.Count() > 1);
            if (duplicate is not null)
                throw new InvalidOperationException($"Two sections have the same title:{duplicate.First().ChunkId}");

            await collection.EnsureCollectionExistsAsync(cancellationToken);

            var stored = new Dictionary<Guid, string>();
            await foreach (var record in collection.GetAsync(R => R.Language == "ar" || R.Language == "en" || R.Language == "unknown", top: MaxStoredCunks, cancellationToken: cancellationToken))
                stored[record.Id] = record.ContentHash;

            var changed = records.Where(R => !stored.TryGetValue(R.Id, out var hash) || hash != R.ContentHash).ToList();
            var added = changed.Count(R => !stored.ContainsKey(R.Id));

            foreach (var batch in changed.Chunk(BatchSize))
            {
                var text = batch.Select(R => ollamo.DocumentPrefix + R.Text).ToList();
                var embeddings = await generator.GenerateAsync(text, cancellationToken: cancellationToken);

                if (embeddings.Count != batch.Length)
                    throw new InvalidOperationException($"Expected {batch.Length} embeddings but received {embeddings.Count}");

                for (int i = 0; i < batch.Length; i++)
                {
                    if (embeddings[i].Vector.Length != KnowLedgeChunkRecord.Dimensions)
                        throw new InvalidOperationException($"The model returned {embeddings[i].Vector.Length} dimensions, the collection expects {KnowLedgeChunkRecord.Dimensions}");
                    batch[i].Vector = embeddings[i].Vector;
                }
                await collection.UpsertAsync(batch, cancellationToken);
            }

            var currentIds = records.Select(R => R.Id).ToHashSet();
            var obsolete = stored.Keys.Where(Id => !currentIds.Contains(Id)).ToList();

            if (obsolete.Count > 0)
                await collection.DeleteAsync(obsolete, cancellationToken);

            var report = new IngestionReport(records.Count, added, changed.Count - added, records.Count - changed.Count, obsolete.Count, timer.ElapsedMilliseconds);
            logger.LogInformation("Ingestion finished. {Report}", report);

            return report;
        }
    }
}
