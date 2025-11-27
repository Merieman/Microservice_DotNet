using Microsoft.EntityFrameworkCore;
using GestionProduits.Models;

namespace GestionProduits.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Produit> Produits { get; set; }

        public DbSet<Categorie> Categories { get; set; }

    }

}
