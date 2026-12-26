using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ResumeBuilder.Web.Models;

namespace ResumeBuilder.Web.Services;

public class ResumePdfGenerator
{
    public byte[] Generate(Resume resume)
    {
        // Лицензия для некоммерческого использования
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(12).FontFamily("Arial"));

                // Шапка резюме
                page.Header().Element(header =>
                {
                    header.Column(col =>
                    {
                        col.Item().Text(resume.FullName).FontSize(24).Bold();
                        col.Item().Text(resume.Title).FontSize(16).SemiBold().FontColor(Colors.Blue.Darken2);
                        col.Item().PaddingTop(5).Text($"{resume.Email} | {resume.Phone}")
                            .FontSize(10).FontColor(Colors.Grey.Darken1);
                    });
                });

                // Основной контент
                page.Content().PaddingVertical(20).Column(col =>
                {
                    // Блок опыта
                    if (!string.IsNullOrEmpty(resume.ExperienceText))
                    {
                        // PaddingBottom применяем к Item(), а не к Text()
                        col.Item().PaddingBottom(5).Text("Опыт работы")
                            .FontSize(14).Bold().Underline();
                        
                        col.Item().Text(resume.ExperienceText).ParagraphSpacing(5);
                    }

                    // Блок навыков
                    if (resume.Skills != null && resume.Skills.Any())
                    {
                        col.Item().PaddingTop(15).PaddingBottom(5).Text("Навыки")
                            .FontSize(14).Bold().Underline();
                        
                        // Используем Column для списка навыков
                        col.Item().Column(skillCol =>
                        {
                            foreach (var skill in resume.Skills)
                            {
                                skillCol.Item().PaddingBottom(2).Text($"• {skill.Name} (Уровень: {skill.Level}/5)")
                                    .FontSize(11);
                            }
                        });
                    }
                });

                // Подвал
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Сгенерировано в ResumeBuilder.Web ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Medium);
                });
            });
        }).GeneratePdf();
    }
}
