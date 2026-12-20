using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Glossaire.DAL.Entities
{
    public class Terme
    {
        public int Id { get; set; }
        [Required, MaxLength(150)] public string TexteFr { get; set; } = "";
        [Required, MaxLength(150)] public string TexteEn { get; set; } = "";
        [Required, MaxLength(1000)] public string DefinitionFr { get; set; } = "";
        [MaxLength(1000)] public string? DefinitionEn { get; set; }
        public int CategorieId { get; set; }
        public Categorie? Categorie { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        [MaxLength(20)] public string Origine { get; set; } = "Manuel";
    }
}
