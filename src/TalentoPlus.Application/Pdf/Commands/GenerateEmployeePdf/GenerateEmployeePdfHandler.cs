using MediatR;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.Pdf.Commands.GenerateEmployeePdf;

public record GenerateEmployeePdfCommand(int EmployeeId) : IRequest<byte[]>;

public class GenerateEmployeePdfHandler : IRequestHandler<GenerateEmployeePdfCommand, byte[]>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IPdfService _pdfService;

    public GenerateEmployeePdfHandler(IEmployeeRepository employeeRepository, IPdfService pdfService)
    {
        _employeeRepository = employeeRepository;
        _pdfService = pdfService;
    }

    public async Task<byte[]> Handle(GenerateEmployeePdfCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId);
        if (employee == null)
            throw new KeyNotFoundException($"Employee with ID {request.EmployeeId} not found.");

        return await _pdfService.GenerateEmployeeResumeAsync(employee);
    }
}