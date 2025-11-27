using System.Collections.Generic;
using GestionProduits.Models;
using GestionProduits.Repositories;

namespace GestionProduits.Services
{
    public interface ICategorieService
    {
        public List<Categorie> ObtenirTous();

        public Categorie ObtenirParId();

        public Categorie Creer();

        public Categorie Modifier();

        public bool Supprimer();

    }

    public class CategorieService : ICategorieService
    {
        private readonly ICategorieRepository _repository;

        public CategorieService(ICategorieRepository repository)
        {
            _repository = repository;
        }

        public List<Categorie> ObtenirTous()
        {
            // TODO: Implement ObtenirTous
            throw new NotImplementedException();
        }

        public Categorie ObtenirParId()
        {
            // TODO: Implement ObtenirParId
            throw new NotImplementedException();
        }

        public Categorie Creer()
        {
            // TODO: Implement Creer
            throw new NotImplementedException();
        }

        public Categorie Modifier()
        {
            // TODO: Implement Modifier
            throw new NotImplementedException();
        }

        public bool Supprimer()
        {
            // TODO: Implement Supprimer
            throw new NotImplementedException();
        }

    }

}
