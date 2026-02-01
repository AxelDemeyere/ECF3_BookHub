# Choix de Blazor WebAssembly pour le Frontend

## Contexte

Pour l'interface utilisateur de BookHub, nous avions besoin d'un framework capable de consommer nos microservices de manière performante. Les options principales étaient des frameworks JavaScript (React, Angular) ou une solution intégrée à l'écosystème .NET.

L'objectif est de permettre aux membres de consulter le catalogue et aux administrateurs de gérer les ouvrages et les prêts.
Décision

Nous avons décidé d'utiliser Blazor WebAssembly (WASM) pour le développement du frontend.

Ce choix repose sur plusieurs piliers techniques :

* Unification du langage : Utilisation du C# de bout en bout (frontend et backend), ce qui réduit la courbe d'apprentissage pour l'équipe.

* Partage de code : Utilisation de la bibliothèque BookHub.Shared pour partager les DTOs et la logique de validation entre les microservices et le client.

* Exécution côté client : Le code est exécuté directement dans le navigateur via WebAssembly, offrant une expérience fluide de type Application Monopage (SPA).

*  fort : Réduction des erreurs de développement grâce à la vérification de type à la compilation, contrairement au JavaScript pur.

## Conséquences
### Avantages

* Maintenance facilitée : Une seule stack technologique (.NET 8) à maintenir sur l'ensemble du projet.

* Performance : Exécution rapide pour les tâches calculatoires côté client.

* Productivité : Utilisation d'outils familiers comme Visual Studio et les bibliothèques NuGet (ex: Blazored.LocalStorage).

### Inconvénients / Risques

* Taille du téléchargement initial : Le runtime .NET doit être téléchargé par le navigateur lors de la première visite, ce qui peut ralentir le chargement initial.

* Référencement (SEO) : Moins performant nativement que le rendu côté serveur, bien que ce ne soit pas une priorité critique pour une plateforme de gestion interne.