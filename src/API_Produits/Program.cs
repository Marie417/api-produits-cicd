using API_Produits;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ProduitRepository>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    application = "API Produits",
    message = "L'API est opérationnelle. (v2)",
    version = Environment.GetEnvironmentVariable("APP_VERSION") ?? "dev"
}));

app.MapGet("/api/produits", (ProduitRepository repository) =>
    Results.Ok(repository.ObtenirTous()));

app.MapGet("/api/produits/{id:int}", (int id, ProduitRepository repository) =>
{
    var produit = repository.ObtenirParId(id);
    return produit is null ? Results.NotFound() : Results.Ok(produit);
});

app.MapPost("/api/produits", (CreerProduitRequest request, ProduitRepository repository) =>
{
    if (string.IsNullOrWhiteSpace(request.Nom) || request.Prix <= 0)
    {
        return Results.BadRequest(new
        {
            erreur = "Le nom est obligatoire et le prix doit être supérieur à zéro."
        });
    }

    var produit = repository.Ajouter(request.Nom.Trim(), request.Prix);
    return Results.Created($"/api/produits/{produit.Id}", produit);
});

app.Run();

public partial class Program { }
