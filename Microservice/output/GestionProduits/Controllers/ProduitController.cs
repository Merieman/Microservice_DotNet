using Microsoft.AspNetCore.Mvc;
using GestionProduits.Models;
using GestionProduits.Services;

namespace GestionProduits.Controllers
{
    [ApiController]
    [Route("/produits")]
    public class ProduitController : ControllerBase
    {
        private readonly IProduitService _service;

        public ProduitController(IProduitService service)
        {
            _service = service;
        }

        [HttpGet("/")]
        public IActionResult ObtenirTous()
        {
            // TODO: Implement ObtenirTous
            throw new NotImplementedException();
        }

        [HttpGet("/{id}")]
        public IActionResult ObtenirParId()
        {
            // TODO: Implement ObtenirParId
            throw new NotImplementedException();
        }

        [HttpPost("/")]
        public IActionResult Creer()
        {
            // TODO: Implement Creer
            throw new NotImplementedException();
        }

        [HttpPut("/{id}")]
        public IActionResult Modifier()
        {
            // TODO: Implement Modifier
            throw new NotImplementedException();
        }

        [HttpDelete("/{id}")]
        public IActionResult Supprimer()
        {
            // TODO: Implement Supprimer
            throw new NotImplementedException();
        }

        [HttpGet("/rechercher")]
        public IActionResult RechercherParNom()
        {
            // TODO: Implement RechercherParNom
            throw new NotImplementedException();
        }

        [HttpGet("/categorie/{categorieId}")]
        public IActionResult ObtenirParCategorie()
        {
            // TODO: Implement ObtenirParCategorie
            throw new NotImplementedException();
        }

    }

}
