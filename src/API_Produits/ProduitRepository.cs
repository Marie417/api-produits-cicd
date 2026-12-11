namespace API_Produits;

public class ProduitRepository
{
    private readonly List<Produit> _produits =
    [
        new Produit(1, "Clavier", 49.99m),
        new Produit(2, "Souris", 24.99m),
        new Produit(3, "Écran", 229.99m)
    ];

    private int _prochainId = 4;

    public IReadOnlyList<Produit> ObtenirTous() => _produits.AsReadOnly();

    public Produit? ObtenirParId(int id) =>
        _produits.FirstOrDefault(produit => produit.Id == id);

    public Produit Ajouter(string nom, decimal prix)
    {
        var produit = new Produit(_prochainId++, nom, prix);
        _produits.Add(produit);
        return produit;
    }
}
