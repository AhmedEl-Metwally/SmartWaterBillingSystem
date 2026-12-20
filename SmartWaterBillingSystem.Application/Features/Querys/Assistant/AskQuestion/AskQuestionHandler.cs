namespace SmartWaterBillingSystem.Application.Features.Querys.Assistant.AskQuestion
{
    public class AskQuestionHandler(IKnowLedgeAssistant _assistant) : IRequestHandler<AskQuestionQuery, Result<AssistantAnswerDto>>
    {
        private const int MaxQuestionLength = 500;

        public async Task<Result<AssistantAnswerDto>> Handle(AskQuestionQuery request, CancellationToken cancellationToken)
        {
            var question = request.Question?.Trim();
            if (string.IsNullOrWhiteSpace(question))
                return Result<AssistantAnswerDto>.Failure("QuestionRequired", "Question is required.", ErrorType.ValidationError);
            if (question.Length > MaxQuestionLength)
                return Result<AssistantAnswerDto>.Failure("QuestionTooLong", $"Question must be at most {MaxQuestionLength} characters.", ErrorType.ValidationError);
            var answer = await _assistant.AskAsync(question, cancellationToken);
            return Result<AssistantAnswerDto>.Success(answer);
        }
    }
}
