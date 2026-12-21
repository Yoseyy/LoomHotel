using System.ComponentModel.DataAnnotations;

namespace Youssef_Hayani_Mounir.Entities;

public class Client
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du client est obligatoire.")]
    [MaxLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom du client est obligatoire.")]
    [MaxLength(100, ErrorMessage = "Le prénom ne peut pas dépasser 100 caractères.")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
    [EmailAddress(ErrorMessage = "Veuillez saisir une adresse e-mail valide.")]
    [MaxLength(254, ErrorMessage = "L'adresse e-mail ne peut pas dépasser 254 caractères.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro de téléphone est obligatoire.")]
    [Phone(ErrorMessage = "Veuillez saisir un numéro de téléphone valide.")]
    [MaxLength(20, ErrorMessage = "Le numéro de téléphone ne peut pas dépasser 20 caractères.")]
    public string Telephone { get; set; } = string.Empty;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
