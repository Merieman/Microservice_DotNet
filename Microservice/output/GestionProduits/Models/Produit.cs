using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionProduits.Models
{
    public class Produit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }

        public string Description { get; set; }

        [Required]
        public decimal Prix { get; set; }

        [Required]
        public int Stock { get; set; }

        [Required]
        public DateTime DateCreation { get; set; }

        [Required]
        public bool EstActif { get; set; }

        [Required]
        public int CategorieId { get; set; }

        [ForeignKey("CategorieId")]
        public Categorie Categorie { get; set; }

    }

}
