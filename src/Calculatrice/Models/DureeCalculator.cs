using System;

namespace Calculatrice.Models
{
    /// <summary>
    /// Calculateur de durées et de temps
    /// </summary>
    public class DureeCalculator
    {
        /// <summary>
        /// Additionne deux durées
        /// </summary>
        /// <param name="duree1">Première durée</param>
        /// <param name="duree2">Deuxième durée</param>
        /// <returns>Somme des deux durées</returns>
        public TimeSpan Additionner(TimeSpan duree1, TimeSpan duree2)
        {
            return duree1.Add(duree2);
        }

        /// <summary>
        /// Soustrait deux durées
        /// </summary>
        /// <param name="duree1">Durée de base</param>
        /// <param name="duree2">Durée à soustraire</param>
        /// <returns>Différence entre les deux durées</returns>
        public TimeSpan Soustraire(TimeSpan duree1, TimeSpan duree2)
        {
            return duree1.Subtract(duree2);
        }

        /// <summary>
        /// Calcule la durée entre deux dates
        /// </summary>
        /// <param name="dateDebut">Date de début</param>
        /// <param name="dateFin">Date de fin</param>
        /// <returns>Durée entre les deux dates</returns>
        public TimeSpan CalculerDureeEntreDates(DateTime dateDebut, DateTime dateFin)
        {
            return dateFin - dateDebut;
        }

        /// <summary>
        /// Convertit une durée en heures, minutes, secondes
        /// </summary>
        /// <param name="duree">Durée à convertir</param>
        /// <returns>Tuple (heures, minutes, secondes)</returns>
        public (int heures, int minutes, int secondes) ConvertirEnHMS(TimeSpan duree)
        {
            int heures = (int)duree.TotalHours;
            int minutes = duree.Minutes;
            int secondes = duree.Seconds;

            return (heures, minutes, secondes);
        }

        /// <summary>
        /// Convertit des heures, minutes, secondes en TimeSpan
        /// </summary>
        /// <param name="heures">Nombre d'heures</param>
        /// <param name="minutes">Nombre de minutes</param>
        /// <param name="secondes">Nombre de secondes</param>
        /// <returns>Durée totale</returns>
        public TimeSpan CreerDuree(int heures, int minutes, int secondes)
        {
            return new TimeSpan(heures, minutes, secondes);
        }

        /// <summary>
        /// Convertit une durée en format lisible (ex: "2h 30m 15s")
        /// </summary>
        /// <param name="duree">Durée à formater</param>
        /// <returns>Chaîne formatée</returns>
        public string FormaterDuree(TimeSpan duree)
        {
            if (duree.TotalSeconds < 0)
            {
                return $"-{FormaterDuree(duree.Negate())}";
            }

            int jours = duree.Days;
            int heures = duree.Hours;
            int minutes = duree.Minutes;
            int secondes = duree.Seconds;

            string resultat = "";

            if (jours > 0)
                resultat += $"{jours}j ";
            if (heures > 0)
                resultat += $"{heures}h ";
            if (minutes > 0)
                resultat += $"{minutes}m ";
            if (secondes > 0 || resultat == "")
                resultat += $"{secondes}s";

            return resultat.Trim();
        }

        /// <summary>
        /// Calcule le nombre de jours ouvrables entre deux dates
        /// (exclut samedi et dimanche)
        /// </summary>
        /// <param name="dateDebut">Date de début</param>
        /// <param name="dateFin">Date de fin</param>
        /// <returns>Nombre de jours ouvrables</returns>
        public int CalculerJoursOuvrables(DateTime dateDebut, DateTime dateFin)
        {
            int joursOuvrables = 0;
            DateTime dateCourante = dateDebut.Date;

            while (dateCourante <= dateFin.Date)
            {
                // Si ce n'est ni samedi ni dimanche
                if (dateCourante.DayOfWeek != DayOfWeek.Saturday &&
                    dateCourante.DayOfWeek != DayOfWeek.Sunday)
                {
                    joursOuvrables++;
                }

                dateCourante = dateCourante.AddDays(1);
            }

            return joursOuvrables;
        }

        /// <summary>
        /// Convertit une durée en jours, heures, minutes
        /// </summary>
        /// <param name="duree">Durée à convertir</param>
        /// <returns>Tuple (jours, heures, minutes)</returns>
        public (int jours, int heures, int minutes) ConvertirEnDHM(TimeSpan duree)
        {
            int jours = duree.Days;
            int heures = duree.Hours;
            int minutes = duree.Minutes;

            return (jours, heures, minutes);
        }

        /// <summary>
        /// Calcule le temps restant jusqu'à une date cible
        /// </summary>
        /// <param name="dateCible">Date cible</param>
        /// <returns>Durée restante</returns>
        public TimeSpan CalculerTempsRestant(DateTime dateCible)
        {
            return dateCible - DateTime.Now;
        }

        /// <summary>
        /// Ajoute une durée à une date
        /// </summary>
        /// <param name="dateDepart">Date de départ</param>
        /// <param name="duree">Durée à ajouter</param>
        /// <returns>Nouvelle date</returns>
        public DateTime AjouterDuree(DateTime dateDepart, TimeSpan duree)
        {
            return dateDepart.Add(duree);
        }
    }
}
