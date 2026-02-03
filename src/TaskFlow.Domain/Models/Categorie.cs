namespace TaskFlow.Domain.Models
{
    /// <summary>
    /// Catégorie de tâche (ex: Travail, Personnel, Formation)
    /// </summary>
    public class Categorie
    {
        /// <summary>
        /// Identifiant unique de la catégorie
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nom de la catégorie
        /// </summary>
        public string Nom { get; set; }

        /// <summary>
        /// Description de la catégorie
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Icône ou emoji représentant la catégorie
        /// </summary>
        public string? Icone { get; set; }

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public Categorie()
        {
            Nom = string.Empty;
        }

        /// <summary>
        /// Constructeur avec nom
        /// </summary>
        /// <param name="nom">Nom de la catégorie</param>
        public Categorie(string nom)
        {
            Nom = nom;
        }

        /// <summary>
        /// Constructeur complet
        /// </summary>
        /// <param name="nom">Nom de la catégorie</param>
        /// <param name="description">Description</param>
        /// <param name="icone">Icône</param>
        public Categorie(string nom, string description, string icone)
        {
            Nom = nom;
            Description = description;
            Icone = icone;
        }

        /// <summary>
        /// Représentation textuelle de la catégorie
        /// </summary>
        public override string ToString()
        {
            if (!string.IsNullOrWhiteSpace(Icone))
            {
                return $"{Icone} {Nom}";
            }
            return Nom;
        }
    }
}
