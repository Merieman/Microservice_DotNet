using System.Collections.Generic;
using GestionProduits.Models;
using GestionProduits.Repositories;

namespace GestionProduits.Services
{
    public interface IProduitService
    {
        public List<Produit> ObtenirTous();

        public Produit ObtenirParId();

        public Produit Creer();

        public Produit Modifier();

        public bool Supprimer();

        public List<Produit> RechercherParNom();

        public List<Produit> ObtenirParCategorie();

    }

    public class ProduitService : IProduitService
    {
        private readonly IProduitRepository _repository;

        public ProduitService(IProduitRepository repository)
        {
            _repository = repository;
        }

        public List<Produit> ObtenirTous()
        {
            // TODO: Implement ObtenirTous
            throw new NotImplementedException();
        }

        public Produit ObtenirParId()
        {
            // TODO: Implement ObtenirParId
            throw new NotImplementedException();
        }

        public Produit Creer()
        {
            // TODO: Implement Creer
            throw new NotImplementedException();
        }

        public Produit Modifier()
        {
            // TODO: Implement Modifier
            throw new NotImplementedException();
        }

        public bool Supprimer()
        {
            // TODO: Implement Supprimer
            throw new NotImplementedException();
        }

        public List<Produit> RechercherParNom()
        {
            // TODO: Implement RechercherParNom
            throw new NotImplementedException();
        }

        public List<Produit> ObtenirParCategorie()
        {
            // TODO: Implement ObtenirParCategorie
            throw new NotImplementedException();
        }

    }

}
