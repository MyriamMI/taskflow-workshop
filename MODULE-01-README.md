# Module 1 — Introduction à C# et .NET 8

## Objectifs du Module

À la fin de ce module, vous serez capable de :

- Installer et configurer l'environnement de développement .NET 8
- Créer et exécuter des projets console C#
- Comprendre les types de base C# (int, string, bool, DateTime)
- Utiliser les structures de contrôle (if/else, switch, boucles)
- Créer et utiliser des méthodes
- Organiser le code en classes et namespaces
- Gérer les entrées utilisateur et affichages console

## Prérequis

- Aucune expérience en programmation requise
- Windows 10/11 ou macOS ou Linux
- 5 Go d'espace disque disponible

## Installation de l'Environnement

### 1. .NET 8 SDK

Téléchargez et installez le SDK .NET 8 depuis :
👉 https://dotnet.microsoft.com/download/dotnet/8.0

Vérifiez l'installation :
```bash
dotnet --version
# Devrait afficher : 8.0.x
```

### 2. Éditeur de Code

**Option A : Visual Studio Code (Recommandé pour débuter)**
- Léger et multiplateforme
- Téléchargement : https://code.visualstudio.com
- Extensions requises :
  - C# Dev Kit (Microsoft)
  - .NET Install Tool

**Option B : Visual Studio 2022 Community**
- IDE complet pour Windows
- Téléchargement : https://visualstudio.microsoft.com/fr/vs/community/
- Sélectionnez la charge de travail "Développement .NET Desktop"

### 3. Git (Gestion de Version)

Téléchargez Git : https://git-scm.com/downloads

Configurez votre identité :
```bash
git config --global user.name "Votre Nom"
git config --global user.email "votre@email.com"
```

## Structure du Module 1

Nous allons créer 3 projets console progressivement :

### 1️⃣ HelloWorld
**Objectif** : Découvrir la structure d'un programme C#

- Affichage console avec couleurs
- Variables et types de base
- Interpolation de chaînes
- Interaction utilisateur (Console.ReadLine)

### 2️⃣ CarteVisite
**Objectif** : Créer des classes et organiser le code

- Classe `Personne` avec propriétés
- Services (AffichageService, ValidationService)
- Validation des entrées
- Formatage d'affichage

### 3️⃣ Calculatrice de Temps
**Objectif** : Manipuler des types complexes

- Classe `DureeCalculator`
- Calculs avec TimeSpan et DateTime
- Menu interactif
- Gestion des erreurs

## Commandes Utiles

### Créer un nouveau projet console
```bash
dotnet new console -n NomDuProjet
cd NomDuProjet
```

### Compiler et exécuter
```bash
dotnet build    # Compile le projet
dotnet run      # Compile et exécute
```

### Ajouter un projet à la solution
```bash
dotnet sln add chemin/vers/MonProjet.csproj
```

## Ressources

- 📘 [Documentation C# Microsoft](https://learn.microsoft.com/fr-fr/dotnet/csharp/)
- 🎥 [Tutoriels vidéo .NET](https://dotnet.microsoft.com/learn/videos)
- 💬 [Discord IFAPME](https://discord.gg/ifapme) (support communautaire)

## Prochaines Étapes

Une fois ce module terminé, passez à la branche `module/01-csharp-dotnet` pour voir le code complet, puis au **Module 2 : POO et Collections** pour approfondir.

---

**Bon courage ! 🚀**
