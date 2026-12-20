namespace SmartWaterBillingSystem.Application.Contracts.Assistant
{
    public interface IKnowLedgeAssistant
    {
        Task<AssistantAnswerDto> AskAsync(string question, CancellationToken cancellationToken = default);
    }
}
