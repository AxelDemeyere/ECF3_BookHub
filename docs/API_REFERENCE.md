# API Reference - BookHub

Cette documentation présente les interfaces de programmation disponibles via l'API Gateway (Port 5000). Toutes les requêtes et réponses utilisent le format JSON.

## 1. Points d'accès et Ports
Chaque service est accessible individuellement pour le développement, mais il est recommandé de passer par la Gateway en production.

| Service | Port Interne | Préfixe Gateway |
| :--- | :--- | :--- |
| API Gateway | 5000 | / |
| CatalogService | 5001 | /api/books |
| UserService | 5002 | /api/users |
| LoanService | 5003 | /api/loans |

## 2. CatalogService (Gestion des ressources)
Gère l'inventaire des livres et la disponibilité des stocks.

| Méthode | Endpoint | Authentification | Description |
| :--- | :--- | :--- | :--- |
| GET | /api/books | Non | Liste tous les livres du catalogue. |
| GET | /api/books/{id} | Non | Détails techniques d'un livre (ISBN, auteur, etc.). |
| GET | /api/books/search | Non | Recherche par titre ou auteur via paramètre `?term=`. |
| POST | /api/books | Admin | Ajoute une nouvelle référence au stock. |
| PUT | /api/books/{id} | Admin | Modifie les informations d'un livre existant. |
| DELETE | /api/books/{id} | Admin | Supprime définitivement un livre du catalogue. |

## 3. UserService (Gestion des identités)
Gère les comptes utilisateurs et la délivrance des jetons de sécurité.

| Méthode | Endpoint | Authentification | Description |
| :--- | :--- | :--- | :--- |
| POST | /api/users/register | Non | Création d'un nouveau compte (Membre par défaut). |
| POST | /api/users/login | Non | Authentification. Retourne un token JWT. |
| GET | /api/users/{id} | Connecté | Récupère les informations du profil. |
| GET | /api/users | Admin | Liste l'ensemble des utilisateurs du système. |

## 4. LoanService (Gestion des emprunts)
Service pivot vérifiant la validité de l'utilisateur et du livre avant transaction.

| Méthode | Endpoint | Authentification | Description |
| :--- | :--- | :--- | :--- |
| POST | /api/loans | Connecté | Enregistre un nouvel emprunt de livre. |
| GET | /api/loans/user/{id} | Connecté | Historique des emprunts pour un utilisateur spécifique. |
| PUT | /api/loans/{id}/return | Librarian | Valide le retour d'un livre et met à jour le stock. |
| GET | /api/loans/overdue | Librarian | Liste les emprunts dont la date de retour est dépassée. |

## 5. Gestion des Erreurs
Le système utilise les codes d'état HTTP standards :
* 200/201 : Succès de la requête.
* 400 : Erreur de validation (corps de requête incorrect).
* 401 : Authentification manquante ou jeton JWT expiré.
* 403 : Droits insuffisants (ex: accès Admin requis).
* 404 : Ressource non trouvée.
* 500 : Erreur interne du serveur.