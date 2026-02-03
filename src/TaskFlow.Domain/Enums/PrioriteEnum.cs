namespace TaskFlow.Domain.Enums
{
    /// <summary>
    /// Niveaux de priorité pour les tâches
    /// </summary>
    public enum PrioriteEnum
    {
        /// <summary>
        /// Priorité basse - peut attendre
        /// </summary>
        Basse = 1,

        /// <summary>
        /// Priorité moyenne - à faire bientôt
        /// </summary>
        Moyenne = 2,

        /// <summary>
        /// Priorité haute - important
        /// </summary>
        Haute = 3,

        /// <summary>
        /// Priorité critique - urgent
        /// </summary>
        Critique = 4
    }
}
