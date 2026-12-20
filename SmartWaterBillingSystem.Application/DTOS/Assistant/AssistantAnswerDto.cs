namespace SmartWaterBillingSystem.Application.DTOS.Assistant
{
    public record AssistantAnswerDto(string Answer, bool Found, IReadOnlyList<AssistantSourceDto> Sources);

}
