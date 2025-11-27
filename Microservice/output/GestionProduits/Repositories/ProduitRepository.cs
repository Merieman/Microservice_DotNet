using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;

namespace GestionProduits.Repositories
{
    public interface IProduitRepository
    {
        public IEnumerable<Produit> GetAll();

        public Produit GetById(int id);

        public Produit Add(Produit entity);

        public Produit Update(Produit entity);

        public bool Delete(int id);

    }

    public class ProduitRepository : IProduitRepository
    {
        private readonly ApplicationDbContext _context;

        public ProduitRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Produit> GetAll()
        {
            return _context.Produits.ToList();
        }

        public Produit GetById(int id)
        {
            return _context.Produits.Find(id);
        }

        public Produit Add(Produit entity)
        {
            _context.Produits.Add(entity);
            _context.SaveChanges();
            return entity;
        }

        public Produit Update(Produit entity)
        {
            _context.Produits.Update(entity);
            _context.SaveChanges();
            return entity;
        }

        public bool Delete(int id)
        {
            var entity = GetById(id);
            if(entity == null) return false;
            _context.Produits.Remove(entity);
            _context.SaveChanges();
            return true;
        }

    }

}
