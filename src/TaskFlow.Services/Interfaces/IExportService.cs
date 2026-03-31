using System.Collections.Generic;
using TaskFlow.Domain.Models;

namespace TaskFlow.Services.Interfaces
{
    /// <summary>
    /// Interface pour le service d'export/import des donnees
    /// </summary>
    public interface IExportService
    {
        void ExporterJSON(List<Tache> taches, string cheminFichier);
        List<Tache> ImporterJSON(string cheminFichier);
        void ExporterCSV(List<Tache> taches, string cheminFichier);
        void GenererRapport(List<Tache> taches, string cheminFichier);
    }
}
