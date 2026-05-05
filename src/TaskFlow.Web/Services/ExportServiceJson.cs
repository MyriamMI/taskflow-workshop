using System.Text.Json;
using TaskFlow.Web.Models;

namespace TaskFlow.Web.Services;

public class ExportServiceJson : IExportService
{
    public string ExporterJson(List<TacheModel> taches) =>
        JsonSerializer.Serialize(taches, new JsonSerializerOptions { WriteIndented = true });
}