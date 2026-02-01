# Guide de Déploiement
## 1. Prérequis

Le déploiement nécessite l'installation préalable de Docker Desktop, Docker Compose et du SDK .NET 8 sur la machine hôte.
## 2. Lancement des conteneurs

L'ensemble de l'infrastructure est orchestré par Docker. Pour démarrer le projet, ouvrez un terminal à la racine du dossier BookHub et lancez la commande de démarrage Docker Compose habituelle (up -d --build). Cela lancera les services, la gateway, le client Blazor et la base de données.
## 3. Initialisation des données

Au premier démarrage, un script d'initialisation (init-databases.sh) crée automatiquement les trois bases de données PostgreSQL. Le frontend est ensuite accessible sur le port 8080.