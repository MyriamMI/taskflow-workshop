using TaskFlow.Web.Models;

namespace TaskFlow.Web.Services;

public interface IExportService
{
    string ExporterJson(List<TacheModel> taches);
}