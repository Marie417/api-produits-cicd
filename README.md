# API Produits – Projet de départ CI/CD

Petite API REST ASP.NET Core .NET 10 utilisée dans le laboratoire CI/CD.

## Structure

- `src/API_Produits` : API REST
- `tests/API_Produits.Tests` : tests d'intégration NUnit

## Routes disponibles

| Méthode | Route | Description |
|---|---|---|
| GET | `/` | Vérifier que l'API fonctionne |
| GET | `/api/produits` | Obtenir tous les produits |
| GET | `/api/produits/{id}` | Obtenir un produit |
| POST | `/api/produits` | Ajouter un produit |

### Exemple de corps pour POST `/api/produits`

```json
{
  "nom": "Webcam",
  "prix": 89.95
}
```

Le nom doit être fourni et le prix doit être supérieur à zéro.

## Exécuter localement

À la racine de la solution :

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/API_Produits
```

L'API affiche l'adresse locale dans la console. Pour tester les routes, utilisez cette adresse avec `/api/produits`.

## Notes

- Les données sont conservées en mémoire : elles sont réinitialisées au redémarrage de l'API.
- Le projet de tests utilise `WebApplicationFactory` et démarre l'API en mémoire.
- Les tests sont des tests d'intégration : ils vérifient les réponses HTTP réelles des routes.
