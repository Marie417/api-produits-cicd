namespace API_Produits;

public record Produit(int Id, string Nom, decimal Prix);

public record CreerProduitRequest(string Nom, decimal Prix);
