namespace SmartWaterBillingSystem.API.Controllers
{

    public class AssistantController(IMediator _mediator) : BaseController
    {
        [HttpPost("ask")]
        public async Task<IActionResult> AckAsync([FromBody] AskQuestionDto askQuestionDto, CancellationToken cancellationToken)
            => HandleResult(await _mediator.Send(new AskQuestionQuery(askQuestionDto.Question), cancellationToken));
    }
}
