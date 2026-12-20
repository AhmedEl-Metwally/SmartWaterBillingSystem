
//Used Minimal APIs for test

//namespace SmartWaterBillingSystem.AI.Extensions
//{
//    public static class AIDiagnosticExtensions
//    {
//        public static WebApplication MapAIDiagnostics(this WebApplication app)
//        {
//            if (!app.Environment.IsDevelopment())
//                return app;

//            app.MapGet("/ai/embedding-check", async (IEmbeddingGenerator<string, Embedding<float>> generator, IOptions<AISettings> options) =>
//                {
//                    const string sample = "How is the monthly water bill calculated?";
//                    var fristTimer = Stopwatch.StartNew();
//                    _ = await generator.GenerateAsync(sample);
//                    fristTimer.Stop();

//                    var secondTimer = Stopwatch.StartNew();
//                    var result = await generator.GenerateAsync([sample]);
//                    secondTimer.Stop();

//                    var vector = result[0].Vector;

//                    return Results.Ok(new
//                    {
//                        model = options.Value.Ollama.EmbeddingModel,
//                        dimensions = vector.Length,
//                        firstCallTimeMs = fristTimer.ElapsedMilliseconds,
//                        secondCallTimeMs = secondTimer.ElapsedMilliseconds,
//                        firstFiveValues = vector.Span[..5].ToArray()
//                    });
//                });

//            app.MapGet("/ai/chunks-check", async (KnowLedgeBaseloader loader) =>
//            {
//                var chunks = await loader.LoadAsync();
//                return Results.Ok(new
//                {
//                    count = chunks.Count,
//                    chunks = chunks.Select(C => new { C.Id, C.Language, C.Section, characters = C.Text.Length, C.Text })
//                });
//            });

//            app.MapGet("/ai/cosine-sanity", () => Results.Ok(new
//            {
//                identical = VectorMath.CosineSimilarity([1f, 0f], [1f, 0f]),
//                perpendicular = VectorMath.CosineSimilarity([1f, 0f], [0f, 1f]),
//                opposite = VectorMath.CosineSimilarity([1f, 0f], [-1f, 0f]),
//                sameDirectionDifferentLength = VectorMath.CosineSimilarity([1f, 2f, 3f], [2f, 4f, 6f])
//            }));

//            app.MapGet("/ai/similarity-check", async (string a, string b, IEmbeddingGenerator<string, Embedding<float>> generator) =>
//            {
//                var embeddings = await generator.GenerateAsync([a, b]);
//                return Results.Ok(new
//                {
//                    a,
//                    b,
//                    cosineSimilarity = VectorMath.CosineSimilarity(embeddings[0].Vector.Span, embeddings[1].Vector.Span)
//                });
//            });

//            app.MapGet("/ai/index-check", async (InMemoryVectorStore store) =>
//            {
//                var timer = Stopwatch.StartNew();
//                var count = await store.BuildAsync();
//                timer.Stop();

//                var snapshot = store.Current;

//                return Results.Ok(new
//                {
//                    model = snapshot.EmbeddingModel,
//                    chunks = count,
//                    dimensions = snapshot.Items.Count > 0 ? snapshot.Items[0].Vector.Length : 0,
//                    totalMs = timer.ElapsedMilliseconds,
//                    msPerChunk = count > 0 ? (double)timer.ElapsedMilliseconds / count : 0
//                });
//            });

//            app.MapGet("/ai/search-check", async (string q, int? k, InMemoryVectorStore store, KnowLedgeRetriever retriever, IOptions<AISettings> options) =>
//            {
//                if (store.Current.Items.Count == 0)
//                    await store.BuildAsync();

//                var timer = Stopwatch.StartNew();
//                var results = await retriever.SearchAsync(q, k ?? 3);

//                timer.Stop();
//                return Results.Ok(new
//                {
//                    question = q,
//                    searchMs = timer.ElapsedMilliseconds,
//                    results = results.Select(R => new { R.Score, R.Chunk.Id, R.Chunk.Language, R.Chunk.Section, R.Chunk.Text })
//                });
//            });

//            app.MapGet("/ai/eval-check", async (InMemoryVectorStore store, KnowLedgeRetriever retriever, IOptions<AISettings> options) =>
//            {
//                await store.BuildAsync();

//                var cases = new (string Question, string[] ExpectedIds)[]
//                {
//                    ("What does slab mean?", new[] { "sample-test.en.md#2", "sample-test.ar.md#2" }),
//                    ("ما معنى الشريحة؟", new[] { "sample-test.ar.md#2", "sample-test.en.md#2" }),
//                    ("How is each part of the consumption charged?",new[] { "sample-test.en.md#3", "sample-test.ar.md#3" }),
//                    ("كام غرامة التأخير في السداد؟", Array.Empty<string>())
//                };

//                var rows = new List<object>();
//                var answerableCount = 0;
//                var correctCount = 0;
//                var LowestAnswerable = double.MaxValue;
//                var highestUnanswerable = double.MinValue;

//                foreach (var (question, expectedIds) in cases)
//                {
//                    var results = await retriever.SearchAsync(question,3);
//                    var top = results[0];
//                    if (expectedIds.Length > 0)
//                    {
//                        answerableCount++;
//                        if (expectedIds.Contains(top.Chunk.Id))
//                            correctCount++;
//                        LowestAnswerable = Math.Min(LowestAnswerable, top.Score);
//                    }
//                    else
//                        highestUnanswerable = Math.Max(highestUnanswerable,top.Score);
//                    rows.Add(new {question,top1 = top.Chunk.Id,score = top.Score,answerable = expectedIds.Length > 0, expected = expectedIds, corredt = expectedIds.Contains(top.Chunk.Id) });
//                }

//                return Results.Ok(new
//                {
//                    model = store.Current.EmbeddingModel,
//                    queryPrefix = options.Value.Ollama.QueryPrefix,
//                    documentPrefix = store.Current.DocumentPrefix,
//                    dimensions = store.Current.Items[0].Vector.Length,
//                    answerableTop1Correct = $"{correctCount}/{answerableCount}",
//                    lowestAnswerableScore = LowestAnswerable,
//                    highestUnanswerableScore = highestUnanswerable,
//                    gap = LowestAnswerable - highestUnanswerable,
//                    rows
//                });
//            });

//            app.MapGet("/ai/answer-check", async (string q, int? k, int? maxTokens,InMemoryVectorStore store,RagAnswerService assistant,IOptions<AISettings> options) => 
//            {
//                if (store.Current.Items.Count == 0)
//                    await store.BuildAsync();

//                var topK = k ?? 3;
//                var maxOutPutTokens = maxTokens ?? 200;
//                var answer = await assistant.AnswerAsync(q,topK, maxOutPutTokens);

//                return Results.Ok(new 
//                {
//                    question = q,
//                    chatModel = options.Value.Ollama.ChatModel,
//                    topK,
//                    maxOutPutTokens,
//                    answer
//                });
//            });

//            return app;
//        }
//    }
//}
