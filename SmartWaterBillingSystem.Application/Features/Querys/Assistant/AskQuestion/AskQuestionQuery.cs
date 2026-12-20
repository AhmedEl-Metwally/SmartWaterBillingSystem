namespace SmartWaterBillingSystem.Application.Features.Querys.Assistant.AskQuestion
{
    public record AskQuestionQuery(string Question) : IRequest<Result<AssistantAnswerDto>>;


}
