using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Infrastructure.Services;

public class PdfService : IPdfService
{
    public Task<byte[]> GenerateEmployeeResumeAsync(Employee employee)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                page.Header()
                    .Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("HOJA DE VIDA").FontSize(24).Bold().FontColor(Colors.Blue.Darken3);
                            col.Item().Text("TalentoPlus S.A.S.").FontSize(10).FontColor(Colors.Grey.Medium);
                        });
                        
                        row.ConstantItem(100).AlignRight().Text(DateTime.Now.ToString("dd/MM/yyyy")).FontSize(10);
                    });

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(column =>
                    {
                        column.Spacing(20);

                        // Header Section with Name and Role
                        column.Item().Background(Colors.Grey.Lighten4).Padding(15).Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text($"{employee.FirstName} {employee.LastName}").FontSize(20).Bold().FontColor(Colors.Black);
                                col.Item().Text(employee.Position).FontSize(14).FontColor(Colors.Blue.Medium);
                            });
                        });

                        // Personal Information
                        column.Item().Element(container => SectionTitle(container, "DATOS PERSONALES"));
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(120);
                                columns.RelativeColumn();
                                columns.ConstantColumn(120);
                                columns.RelativeColumn();
                            });

                            table.Cell().Text("Documento:").Bold();
                            table.Cell().Text(employee.DocumentNumber.Value);
                            table.Cell().Text("Nacimiento:").Bold();
                            table.Cell().Text(employee.BirthDate.ToString("dd/MM/yyyy"));

                            table.Cell().Text("Email:").Bold();
                            table.Cell().Text(employee.Email.Value);
                            table.Cell().Text("Teléfono:").Bold();
                            table.Cell().Text(employee.Phone.Value);

                            table.Cell().Text("Dirección:").Bold();
                            table.Cell().ColumnSpan(3).Text(employee.Address);
                        });

                        // Employment Information
                        column.Item().Element(container => SectionTitle(container, "INFORMACIÓN LABORAL"));
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(120);
                                columns.RelativeColumn();
                            });

                            table.Cell().PaddingBottom(5).Text("Departamento:").Bold();
                            table.Cell().PaddingBottom(5).Text(employee.Department?.Name ?? "N/A");

                            table.Cell().PaddingBottom(5).Text("Salario:").Bold();
                            table.Cell().PaddingBottom(5).Text($"$ {employee.Salary.Amount:N2}");

                            table.Cell().PaddingBottom(5).Text("Fecha Ingreso:").Bold();
                            table.Cell().PaddingBottom(5).Text(employee.HiringDate.ToString("dd/MM/yyyy"));

                            table.Cell().PaddingBottom(5).Text("Estado:").Bold();
                            table.Cell().PaddingBottom(5).Text(GetStatusText(employee.Status));
                        });

                        // Education & Profile
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Element(container => SectionTitle(container, "NIVEL EDUCATIVO"));
                                col.Item().Text(GetEducationLevelText(employee.EducationLevel));
                            });

                            row.ConstantItem(20); // Spacer

                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Element(container => SectionTitle(container, "PERFIL PROFESIONAL"));
                                col.Item().Text(employee.ProfessionalProfile).Justify();
                            });
                        });
                    });

                page.Footer()
                    .AlignCenter()
                    .Row(row =>
                    {
                        row.RelativeItem().Text(x =>
                        {
                            x.Span("Generado automáticamente por ").FontColor(Colors.Grey.Medium);
                            x.Span("TalentoPlus").Bold().FontColor(Colors.Blue.Darken2);
                        });
                        row.RelativeItem().AlignRight().Text(x =>
                        {
                            x.CurrentPageNumber();
                            x.Span(" / ");
                            x.TotalPages();
                        });
                    });
            });
        });

        var pdfBytes = document.GeneratePdf();
        return Task.FromResult(pdfBytes);
    }

    private void SectionTitle(IContainer container, string title)
    {
        container
            .PaddingBottom(10)
            .BorderBottom(1.5f)
            .BorderColor(Colors.Blue.Darken2)
            .Text(title.ToUpper())
            .FontSize(12)
            .Bold()
            .FontColor(Colors.Blue.Darken2);
    }

    private string GetStatusText(Domain.Enums.EmployeeStatus status)
    {
        return status switch
        {
            Domain.Enums.EmployeeStatus.Active => "Activo",
            Domain.Enums.EmployeeStatus.Inactive => "Inactivo",
            Domain.Enums.EmployeeStatus.Vacation => "En Vacaciones",
            _ => "Desconocido"
        };
    }

    private string GetEducationLevelText(Domain.Enums.EducationLevel level)
    {
        return level switch
        {
            Domain.Enums.EducationLevel.Bachiller => "Bachiller",
            Domain.Enums.EducationLevel.Tecnico => "Técnico",
            Domain.Enums.EducationLevel.Tecnologo => "Tecnólogo",
            Domain.Enums.EducationLevel.Profesional => "Profesional",
            Domain.Enums.EducationLevel.Especializacion => "Especialización",
            Domain.Enums.EducationLevel.Maestria => "Maestría",
            _ => "No especificado"
        };
    }
}
