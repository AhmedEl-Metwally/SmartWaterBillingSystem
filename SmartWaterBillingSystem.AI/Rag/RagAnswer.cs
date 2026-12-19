namespace SmartWaterBillingSystem.AI.Rag
{
    public record RagAnswer(string Answer, bool Found, string ModelText, IReadOnlyList<SearchResult> Sources, IReadOnlyList<SearchResult> Retrieved, long RetrievalMs, long GenerationMs, long? InputTokens, long? OutputTokens);

}
