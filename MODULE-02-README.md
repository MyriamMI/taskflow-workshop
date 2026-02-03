# Module 2 — POO Avancée et Collections

## Objectifs du Module

À la fin de ce module, vous serez capable de :

- Créer des class libraries (bibliothèques de classes) .NET
- Maîtriser les concepts avancés de POO (héritage, propriétés, constructeurs)
- Utiliser les collections génériques (List<T>, Dictionary<K,V>, HashSet<T>)
- Gérer les énumérations (enum)
- Implémenter des services métier avec séparation des couches
- Manipuler LINQ pour interroger les collections
- Sérialiser et désérialiser des données (JSON, CSV)

## Prérequis

- Avoir terminé le Module 1 (bases C#, console apps)
- Comprendre les classes et méthodes
- Connaître les types de base et structures de contrôle

## Rappels du Module 1

Dans le Module 1, nous avons créé 3 projets console :
- **HelloWorld** : Variables, affichage, calculs
- **CarteVisite** : Classes, Models, Services
- **Calculatrice** : TimeSpan, DateTime, validation

Le Module 2 s'appuie sur ces acquis pour construire une vraie application de gestion de tâches.

## Nouveaux Concepts

### 1. Class Libraries

Les class libraries sont des projets qui ne s'exécutent pas seuls, mais fournissent des classes réutilisables à d'autres projets.

**Commande de création :**
```bash
dotnet new classlib -n TaskFlow.Domain
```

### 2. Références entre Projets

Pour qu'un projet utilise un autre projet :
```bash
dotnet add reference ../TaskFlow.Domain/TaskFlow.Domain.csproj
```

### 3. Collections Génériques

#### List<T>
Collection dynamique de taille variable :
```csharp
List<Tache> taches = new List<Tache>();
taches.Add(nouvelleTache);
taches.Remove(tache);
```

#### Dictionary<TKey, TValue>
Stockage clé-valeur :
```csharp
Dictionary<int, Tache> tachesParId = new Dictionary<int, Tache>();
tachesParId.Add(1, tache);
Tache t = tachesParId[1];
```

#### HashSet<T>
Collection sans doublons :
```csharp
HashSet<string> tags = new HashSet<string>();
tags.Add("urgent"); // OK
tags.Add("urgent"); // Ignoré, déjà présent
```

### 4. Énumérations

Les enums définissent un ensemble de constantes nommées :
```csharp
public enum PrioriteEnum
{
    Basse = 1,
    Moyenne = 2,
    Haute = 3,
    Critique = 4
}
```

### 5. LINQ (Language Integrated Query)

Requêtes sur les collections :
```csharp
// Filtrer
var tachesUrgentes = taches.Where(t => t.Priorite == PrioriteEnum.Haute).ToList();

// Trier
var tachesTriees = taches.OrderBy(t => t.DateEcheance).ToList();

// Compter
int nbTachesTerminees = taches.Count(t => t.EstTerminee);
```

### 6. Propriétés Calculées

Propriétés qui calculent leur valeur dynamiquement :
```csharp
public class Tache
{
    public DateTime DateEcheance { get; set; }

    // Propriété calculée
    public bool EstEnRetard => DateTime.Now > DateEcheance && !EstTerminee;
}
```

## Structure du Module 2

Nous allons créer 3 nouveaux projets :

### 1️⃣ TaskFlow.Domain (Class Library)
**Contenu** : Modèles de données métier

- `Models/Tache.cs` : Classe représentant une tâche
- `Models/Categorie.cs` : Catégorie de tâche
- `Models/Utilisateur.cs` : Utilisateur du système
- `Models/Tag.cs` : Tags pour organiser les tâches
- `Enums/PrioriteEnum.cs` : Niveaux de priorité

### 2️⃣ TaskFlow.Services (Class Library)
**Contenu** : Logique métier et services

- `GestionnaireTaches.cs` : CRUD (Create, Read, Update, Delete) des tâches
  - Ajouter/Modifier/Supprimer une tâche
  - Recherche et filtrage
  - Statistiques

- `ExportService.cs` : Export des données
  - Export JSON
  - Export CSV
  - Import JSON

**Dépendances** : Référence TaskFlow.Domain

### 3️⃣ TaskFlow.Console (Application Console)
**Contenu** : Interface utilisateur en console

- Menu interactif complet
- CRUD des tâches
- Recherche multi-critères
- Affichage de statistiques
- Export/Import de données

**Dépendances** : Référence TaskFlow.Services + TaskFlow.Domain

## Schéma d'Architecture

```
TaskFlow.Console (app console)
       ↓ référence
TaskFlow.Services (class library)
       ↓ référence
TaskFlow.Domain (class library)
```

## Commandes Utiles

### Créer une class library
```bash
dotnet new classlib -n NomDuProjet
```

### Ajouter une référence
```bash
cd TaskFlow.Services
dotnet add reference ../TaskFlow.Domain/TaskFlow.Domain.csproj
```

### Compiler toute la solution
```bash
dotnet build
```

### Exécuter l'application console
```bash
cd src/TaskFlow.Console
dotnet run
```

## Fonctionnalités de l'Application

### Menu Principal
1. Lister toutes les tâches
2. Ajouter une nouvelle tâche
3. Modifier une tâche existante
4. Supprimer une tâche
5. Marquer une tâche comme terminée
6. Rechercher des tâches (par titre, catégorie, priorité, tags)
7. Afficher les statistiques
8. Exporter les données (JSON/CSV)
9. Importer des données (JSON)
0. Quitter

### Statistiques Disponibles
- Nombre total de tâches
- Tâches terminées / en cours
- Répartition par priorité
- Répartition par catégorie
- Tâches en retard
- Tâches à venir dans les 7 jours

## Exemple de Données

Voici un exemple de tâche créée :

```csharp
var tache = new Tache
{
    Id = 1,
    Titre = "Apprendre Blazor",
    Description = "Suivre le workshop Blazor Full Stack",
    DateCreation = DateTime.Now,
    DateEcheance = new DateTime(2026, 03, 15),
    Priorite = PrioriteEnum.Haute,
    Categorie = new Categorie { Nom = "Formation" },
    Tags = new List<Tag>
    {
        new Tag { Nom = "développement" },
        new Tag { Nom = "web" }
    },
    EstTerminee = false
};
```

## Concepts POO Utilisés

### Encapsulation
- Propriétés publiques avec get/set
- Champs privés si nécessaire

### Composition
- Tache contient une Categorie
- Tache contient une liste de Tags

### Séparation des Responsabilités
- **Domain** : Modèles de données (quoi)
- **Services** : Logique métier (comment)
- **Console** : Interface utilisateur (présentation)

## Export JSON - Exemple

```json
{
  "taches": [
    {
      "id": 1,
      "titre": "Apprendre Blazor",
      "description": "Suivre le workshop",
      "priorite": 3,
      "categorie": "Formation",
      "tags": ["développement", "web"],
      "estTerminee": false
    }
  ]
}
```

## Ressources

- 📘 [Collections C#](https://learn.microsoft.com/fr-fr/dotnet/csharp/programming-guide/concepts/collections)
- 📘 [LINQ](https://learn.microsoft.com/fr-fr/dotnet/csharp/programming-guide/concepts/linq/)
- 📘 [System.Text.Json](https://learn.microsoft.com/fr-fr/dotnet/standard/serialization/system-text-json-overview)

## Prochaines Étapes

Une fois ce module terminé, passez au **Module 3 : Introduction à Blazor** pour créer une interface web interactive !

---

**Bon courage ! 🚀**
