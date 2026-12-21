using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Youssef_Hayani_Mounir.Entities;

public class TypeChambre
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du type de chambre est obligatoire.")]
    [MaxLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "La description ne peut pas dépasser 500 caractères.")]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Le prix de base est obligatoire.")]
    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Le prix doit être compris entre 0,01 et 1 000 000.")]
    [Column(TypeName = "decimal(18,2)")]
    [DataType(DataType.Currency)]
    public decimal PrixBase { get; set; }

    [Required(ErrorMessage = "La capacité est obligatoire.")]
    [Range(1, 20, ErrorMessage = "La capacité doit être comprise entre 1 et 20 personnes.")]
    public int Capacite { get; set; }

    public ICollection<Chambre> Chambres { get; set; } = new List<Chambre>();
}
