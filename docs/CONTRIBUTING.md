# Guide de Contribution
## 1. Processus de modification

Toute modification du modèle de données doit impérativement commencer par une mise à jour de l'entité dans la couche Domain. Une migration Entity Framework Core doit ensuite être générée depuis le terminal pour mettre à jour la couche Infrastructure.

## 2. Standards de qualité

   * Communication : 
Utilisez les DTOs définis dans le projet BookHub.Shared pour garantir la cohérence entre le frontend et le backend.

   * Documentation : Chaque nouvel endpoint doit être documenté via Swagger pour rester explorable sur l'interface de test.

   * Sécurité : Les mots de passe ne doivent jamais être stockés en clair, utilisez systématiquement le hachage BCrypt implémenté dans le UserService.