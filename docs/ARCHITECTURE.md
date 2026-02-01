# Architecture Technique - BookHub

## 1. Vision Globale (Microservices)
Le projet BookHub est conçu selon une architecture microservices. Chaque domaine fonctionnel est isolé dans un service autonome, ce qui permet une maintenance ciblée et une scalabilité indépendante pour chaque composant du système.



L'accès aux ressources est centralisé par une API Gateway (Ocelot) qui assure les fonctions suivantes :
* Routage : Redirection des requêtes du client vers les services internes.
* Sécurité : Point d'entrée unique pour la gestion des politiques CORS.
* Abstraction : Le client ne communique qu'avec un seul port (5000) sans connaître l'adresse réelle des services.

## 2. Architecture Hexagonale (Clean Architecture)
Chaque microservice (Catalog, User, Loan) implémente l'architecture hexagonale. L'objectif principal est d'isoler la logique métier (le cœur) des détails d'implémentation technique (bases de données, APIs externes, interfaces).



### Découpage en couches :

#### A. Couche Domain (Cœur)
C'est le centre de l'hexagone. Elle contient :
* Les Entités : Objets métier (ex: Book, Loan).
* Les Ports : Interfaces définissant les besoins du domaine (ex: IBookRepository).
* Elle ne dépend d'aucune autre couche.

#### B. Couche Application
Elle orchestre les cas d'utilisation (Use Cases) :
* Elle implémente la logique de service (ex: processus d'emprunt).
* Elle utilise les ports définis dans le domaine.

#### C. Couche Infrastructure (Adaptateurs)
Elle contient les implémentations techniques :
* Persistence : Utilisation d'Entity Framework Core et Npgsql pour PostgreSQL.
* Communication : Clients HTTP pour les appels entre services.

#### D. Couche API
C'est l'adaptateur d'entrée :
* Contrôleurs REST : Reçoivent les requêtes et les transmettent à la couche Application.
* Configuration : Gestion de l'injection de dépendances et des middlewares.

## 3. Communication Inter-services
La communication actuelle s'effectue de manière synchrone via HTTP. Une évolution vers une communication asynchrone pilotée par les événements (Event-Driven) avec RabbitMQ est prévue pour découpler davantage les services (ex: notifier le service de prêt d'une mise à jour du catalogue).