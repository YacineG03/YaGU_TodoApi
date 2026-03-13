# YaGU Todo API - Sécurisée avec MongoDB et Docker

Cette API permet de gérer une liste de tâches (Todos) avec une base de données MongoDB, sécurisée par authentification JWT et rôles (Admin/User).

## Fonctionnalités
- **Authentification JWT** : Connexion via `/api/auth/login`.
- **Rôles** :
  - `User` : Peut lire les tâches (GET).
  - `Admin` : Peut lire, créer, modifier et supprimer les tâches (CRUD complet).
- **Base de données** : MongoDB (NoSQL).
- **Déploiement** : Docker et Docker Compose.

## Prérequis
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) installé.

## Instructions d'exécution

1. **Cloner le répertoire** (si applicable).
2. **Lancer l'application avec Docker Compose** :
   Ouvrez un terminal à la racine du projet et exécutez :
   ```bash
   docker-compose up --build
   ```
3. **Accéder à l'API** :
   - L'API sera accessible sur `http://localhost:5000`.
   - Swagger (OpenAPI) est disponible sur `http://localhost:5000/swagger/index.html` (en mode Développement).
![alt text](image.png)
## Tests de Sécurité

### 1. Authentification
Envoyez une requête POST sur `http://localhost:5000/api/auth/login` avec le JSON suivant :

**Pour Admin** :
```json
{
  "username": "admin",
  "password": "password"
}
```
![alt text](image-1.png)
**Pour User** :
```json
{
  "username": "user",
  "password": "password"
}
```

Récupérez le `token` dans la réponse.

### 2. Autorisation
Utilisez le token dans l'en-tête `Authorization: Bearer <votre_token>` pour vos requêtes sur `/api/todos`.

- **GET /api/todos** : Fonctionne pour `Admin` et `User`.
![alt text](image-2.png)
- **POST /api/todos** : Fonctionne **uniquement** pour `Admin`. Retourne `403 Forbidden` pour `User`.
![alt text](image-3.png)

- **GET /WeatherForecast** : 
![alt text](image-5.png)