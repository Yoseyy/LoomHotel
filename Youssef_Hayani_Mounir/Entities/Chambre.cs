using System.ComponentModel.DataAnnotations;

namespace Youssef_Hayani_Mounir.Entities;

public class Chambre
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Le numéro de la chambre est obligatoire.")]
    [MaxLength(10, ErrorMessage = "Le numéro ne peut pas dépasser 10 caractères.")]
    public string Numero { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'étage est obligatoire.")]
    [Range(-5, 200, ErrorMessage = "L'étage doit être compris entre -5 et 200.")]
    public int Etage { get; set; }

    public bool EstEnMaintenance { get; set; }

    [Required(ErrorMessage = "Le type de chambre est obligatoire.")]
    public int TypeChambreId { get; set; }

    public TypeChambre TypeChambre { get; set; } = null!;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
