namespace SmartWaterBillingSystem.AI.Rag
{
    public class KnowLedgeAssistant(InMemoryVectorStore store, RagAnswerService answerService, IOptions<AISettings> options, ILogger<KnowLedgeAssistant> logger) : IKnowLedgeAssistant
    {
        private readonly SemaphoreSlim _buildLock = new(1,1);

        public async Task<AssistantAnswerDto> AskAsync(string question, CancellationToken cancellationToken = default)
        {
            await EnsureIndexAsync(cancellationToken);

            var rag = options.Value.Rag;
            var answer = await answerService.AnswerAsync(question,rag.TopK,rag.MaxOutPutTokens,cancellationToken);
            logger.LogInformation(
                "Assistant answered. QuestionLength={QuestionLength} Found={Found} Sources={Sources} RetrievalMs={RetrievalMs} GenerationMs={GenerationMs} InputTokens={InputTokens} OutputTokens={OutputTokens}",
                question.Length,answer.Found,answer.Sources.Count,answer.RetrievalMs,answer.GenerationMs,answer.InputTokens,answer.OutputTokens);

            var sources = answer.Sources.Select(S => new AssistantSourceDto(S.Chunk.Id, S.Chunk.Source, S.Chunk.Section, S.Score)).ToList();
            return new AssistantAnswerDto(answer.Answer,answer.Found,sources);
        }


        private async Task EnsureIndexAsync(CancellationToken cancellationToken)
        {
            if (store.Current.Items.Count > 0)
                return;
            await _buildLock.WaitAsync(cancellationToken);
            try
            {
                if (store.Current.Items.Count > 0)
                    return;
                var timer = Stopwatch.StartNew();
                var count = await store.BuildAsync(cancellationToken);
                timer.Stop();
                logger.LogInformation("Vector index built. Chunks={Chunks} BuildMs={BuildMs}",count,timer.ElapsedMilliseconds);

            }
            finally
            {
                _buildLock.Release();
            }
        }
    }
}
