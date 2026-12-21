using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Youssef_Hayani_Mounir.Entities;

public class Paiement
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Le montant du paiement est obligatoire.")]
    [Range(typeof(decimal), "0.01", "10000000", ErrorMessage = "Le montant doit être compris entre 0,01 et 10 000 000.")]
    [Column(TypeName = "decimal(18,2)")]
    [DataType(DataType.Currency)]
    public decimal Montant { get; set; }

    [Required(ErrorMessage = "La date du paiement est obligatoire.")]
    [DataType(DataType.DateTime)]
    public DateTime DatePaiement { get; set; }

    [Required(ErrorMessage = "Le mode de paiement est obligatoire.")]
    [MaxLength(30, ErrorMessage = "Le mode de paiement ne peut pas dépasser 30 caractères.")]
    public string ModePaiement { get; set; } = string.Empty;

    [MaxLength(100, ErrorMessage = "La référence de transaction ne peut pas dépasser 100 caractères.")]
    public string? ReferenceTransaction { get; set; }

    [Required(ErrorMessage = "La réservation associée est obligatoire.")]
    public int ReservationId { get; set; }

    public Reservation Reservation { get; set; } = null!;
}
