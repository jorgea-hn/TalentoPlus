using MediatR;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.AI.Commands;

public record ProcessAiQueryCommand(string Query) : IRequest<AiResponseDto>;

public class ProcessAiQueryCommandHandler : IRequestHandler<ProcessAiQueryCommand, AiResponseDto>
{
    private readonly IAiService _aiService;

    public ProcessAiQueryCommandHandler(IAiService aiService)
    {
        _aiService = aiService;
    }

    public async Task<AiResponseDto> Handle(ProcessAiQueryCommand request, CancellationToken cancellationToken)
    {
        var response = await _aiService.ProcessNaturalLanguageQueryAsync(request.Query);
        
        return new AiResponseDto
        {
            Response = response
        };
    }
}
