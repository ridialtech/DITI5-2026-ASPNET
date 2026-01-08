using System.ComponentModel.DataAnnotations;

namespace Mvc.Models
{
    public class Employe
    {
        [Key]
        [Display(Name = "ID Employé")]
        public int IdEmployee { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères")]
        [Display(Name = "Nom")]
        public string NomEmployee { get; set; }

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [MaxLength(50, ErrorMessage = "Le prénom ne peut pas dépasser 50 caractères")]
        [Display(Name = "Prénom")]
        public string PrenomEmployee { get; set; }

        [Required(ErrorMessage = "L'âge est obligatoire")]
        [Range(18, 100, ErrorMessage = "L'âge doit être entre 18 et 100 ans")]
        [Display(Name = "Âge")]
        public int AgeEmployee { get; set; }

        [Required(ErrorMessage = "Le pays est obligatoire")]
        [MaxLength(100, ErrorMessage = "Le pays ne peut pas dépasser 100 caractères")]
        [Display(Name = "Pays")]
        public string PaysEmployee { get; set; }

        [Required(ErrorMessage = "L'état de l'employé est obligatoire")]
        [MaxLength(50, ErrorMessage = "L'état ne peut pas dépasser 50 caractères")]
        [Display(Name = "État")]
        public string EtatEmployee { get; set; }
    }
}
