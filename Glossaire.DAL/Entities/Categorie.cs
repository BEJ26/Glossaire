using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Glossaire.DAL.Entities
{
    public class Categorie
    {
        public int Id { get; set; }
        [Required, MaxLength(100)] public string Nom { get; set; } = "";
        public List<Terme> Termes { get; set; } = new();
    }
}
