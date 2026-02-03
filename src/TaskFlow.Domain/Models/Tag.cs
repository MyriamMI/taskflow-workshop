namespace TaskFlow.Domain.Models
{
    /// <summary>
    /// Tag pour organiser et catégoriser les tâches
    /// </summary>
    public class Tag
    {
        /// <summary>
        /// Identifiant unique du tag
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nom du tag (ex: "urgent", "personnel", "travail")
        /// </summary>
        public string Nom { get; set; }

        /// <summary>
        /// Couleur d'affichage du tag (format hexadécimal, ex: "#FF5733")
        /// </summary>
        public string? Couleur { get; set; }

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public Tag()
        {
            Nom = string.Empty;
        }

        /// <summary>
        /// Constructeur avec nom
        /// </summary>
        /// <param name="nom">Nom du tag</param>
        public Tag(string nom)
        {
            Nom = nom;
        }

        /// <summary>
        /// Retourne le nom du tag en minuscules pour comparaison
        /// </summary>
        public string NomNormalise => Nom.ToLower().Trim();

        /// <summary>
        /// Représentation textuelle du tag
        /// </summary>
        public override string ToString()
        {
            return $"#{Nom}";
        }

        /// <summary>
        /// Comparaison d'égalité basée sur le nom (insensible à la casse)
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (obj is Tag autreTag)
            {
                return NomNormalise == autreTag.NomNormalise;
            }
            return false;
        }

        /// <summary>
        /// Code de hachage basé sur le nom normalisé
        /// </summary>
        public override int GetHashCode()
        {
            return NomNormalise.GetHashCode();
        }
    }
}
