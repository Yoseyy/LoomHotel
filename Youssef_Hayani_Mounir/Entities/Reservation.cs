using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Youssef_Hayani_Mounir.Entities;

public enum StatutReservation
{
    EnAttente,
    Confirmee,
    Annulee
}

public class Reservation : IValidatableObject
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "La date d'arrivée est obligatoire.")]
    [DataType(DataType.Date)]
    public DateTime DateArrivee { get; set; }

    [Required(ErrorMessage = "La date de départ est obligatoire.")]
    [DataType(DataType.Date)]
    public DateTime DateDepart { get; set; }

    [Required(ErrorMessage = "Le nombre de personnes est obligatoire.")]
    [Range(1, 20, ErrorMessage = "Le nombre de personnes doit être compris entre 1 et 20.")]
    public int NombrePersonnes { get; set; }

    [Required(ErrorMessage = "Le prix total est obligatoire.")]
    [Range(typeof(decimal), "0", "10000000", ErrorMessage = "Le prix total doit être compris entre 0 et 10 000 000.")]
    [Column(TypeName = "decimal(18,2)")]
    [DataType(DataType.Currency)]
    public decimal PrixTotal { get; set; }

    [Required(ErrorMessage = "Le statut de la réservation est obligatoire.")]
    [EnumDataType(typeof(StatutReservation), ErrorMessage = "Le statut de la réservation n'est pas valide.")]
    public StatutReservation Statut { get; set; } = StatutReservation.EnAttente;

    [Required(ErrorMessage = "La date de création est obligatoire.")]
    [DataType(DataType.DateTime)]
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "La chambre est obligatoire.")]
    public int ChambreId { get; set; }

    [Required(ErrorMessage = "Le client est obligatoire.")]
    public int ClientId { get; set; }

    public Chambre Chambre { get; set; } = null!;

    public Client Client { get; set; } = null!;

    public Paiement? Paiement { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateDepart <= DateArrivee)
        {
            yield return new ValidationResult(
                "La date de départ doit être postérieure à la date d'arrivée.",
                new[] { nameof(DateDepart) });
        }
    }
}
