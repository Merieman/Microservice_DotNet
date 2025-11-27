using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionProduits.Models
{
    public class Categorie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }

        public string Description { get; set; }

        [ForeignKey("ProduitsId")]
        public ICollection<Produit> Produits { get; set; }

    }

}
