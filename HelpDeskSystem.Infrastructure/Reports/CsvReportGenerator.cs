using System.Text;
using HelpDeskSystem.Application.Reports;

namespace HelpDeskSystem.Infrastructure.Reports;

public class CsvReportGenerator
{
    public byte[] GenerateTicketsReport(IEnumerable<TicketReportRow> rows)
    {
        var builder = new StringBuilder();

        // Заголовки CSV
        builder.AppendLine("Id,UserName,TicketId,Type,Status,Priority,Source,Severity,CreatedAt,Description");

        foreach (var row in rows)
        {
            builder.Append(row.Id).Append(',');
            builder.Append(Escape(row.UserName)).Append(',');
            builder.Append(row.TicketId).Append(',');
            builder.Append(Escape(row.Type)).Append(',');
            builder.Append(Escape(row.Status)).Append(',');
            builder.Append(Escape(row.Priority)).Append(',');
            builder.Append(Escape(row.Source)).Append(',');
            builder.Append(Escape(row.Severity)).Append(',');
            builder.Append(row.CreatedAt.ToString("O")).Append(',');
            builder.AppendLine(Escape(row.Description));
        }

        return Encoding.UTF8.GetBytes(builder.ToString());
    }

    private static string Escape(string value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}