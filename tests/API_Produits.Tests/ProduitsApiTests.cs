using System.Net;
using System.Net.Http.Json;
using API_Produits;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;

namespace API_Produits.Tests;

[TestFixture]
public class ProduitsApiTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [SetUp]
    public void AvantChaqueTest()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    [TearDown]
    public void ApresChaqueTest()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task ObtenirTousLesProduits_RetourneTroisProduits()
    {
        var produits = await _client.GetFromJsonAsync<List<Produit>>("/api/produits");

        Assert.That(produits, Is.Not.Null);
        Assert.That(produits, Has.Count.EqualTo(3));
    }

    [Test]
    public async Task ObtenirProduitExistant_RetourneLeProduit()
    {
        var response = await _client.GetAsync("/api/produits/1");
        var produit = await response.Content.ReadFromJsonAsync<Produit>();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(produit, Is.Not.Null);
        Assert.That(produit!.Nom, Is.EqualTo("Clavier"));
        Assert.That(produit.Prix, Is.EqualTo(49.99m));
    }

    [Test]
    public async Task ObtenirProduitInexistant_Retourne404()
    {
        var response = await _client.GetAsync("/api/produits/999");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task AjouterProduitValide_CreeLeProduit()
    {
        var nouveauProduit = new CreerProduitRequest("Webcam", 89.95m);

        var response = await _client.PostAsJsonAsync("/api/produits", nouveauProduit);
        var produitCree = await response.Content.ReadFromJsonAsync<Produit>();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(produitCree, Is.Not.Null);
        Assert.That(produitCree!.Id, Is.EqualTo(4));
        Assert.That(produitCree.Nom, Is.EqualTo("Webcam"));
    }

    [Test]
    public async Task AjouterProduitAvecPrixInvalide_Retourne400()
    {
        var produitInvalide = new CreerProduitRequest("Webcam", 0m);

        var response = await _client.PostAsJsonAsync("/api/produits", produitInvalide);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }
}
