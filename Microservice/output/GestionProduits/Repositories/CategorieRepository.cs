using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;

namespace GestionProduits.Repositories
{
    public interface ICategorieRepository
    {
        public IEnumerable<Categorie> GetAll();

        public Categorie GetById(int id);

        public Categorie Add(Categorie entity);

        public Categorie Update(Categorie entity);

        public bool Delete(int id);

    }

    public class CategorieRepository : ICategorieRepository
    {
        private readonly ApplicationDbContext _context;

        public CategorieRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Categorie> GetAll()
        {
            return _context.Categories.ToList();
        }

        public Categorie GetById(int id)
        {
            return _context.Categories.Find(id);
        }

        public Categorie Add(Categorie entity)
        {
            _context.Categories.Add(entity);
            _context.SaveChanges();
            return entity;
        }

        public Categorie Update(Categorie entity)
        {
            _context.Categories.Update(entity);
            _context.SaveChanges();
            return entity;
        }

        public bool Delete(int id)
        {
            var entity = GetById(id);
            if(entity == null) return false;
            _context.Categories.Remove(entity);
            _context.SaveChanges();
            return true;
        }

    }

}
