using Microsoft.AspNetCore.Mvc;
using GestionProduits.Models;
using GestionProduits.Services;

namespace GestionProduits.Controllers
{
    [ApiController]
    [Route("/categories")]
    public class CategorieController : ControllerBase
    {
        private readonly ICategorieService _service;

        public CategorieController(ICategorieService service)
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

    }

}
