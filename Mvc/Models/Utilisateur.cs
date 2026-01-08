using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mvc.Models
{
    public class Utilisateur
    {
        [Key]
        [Display(Name = "ID Utilisateur")]
        public int IdUtilisateur { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères")]
        [Display(Name = "Nom")]
        public string NomUtilisateur { get; set; }

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [MaxLength(50, ErrorMessage = "Le prénom ne peut pas dépasser 50 caractères")]
        [Display(Name = "Prénom")]
        public string PrenomUtilisateur { get; set; }

        [Required(ErrorMessage = "L'email est obligatoire")]
        [MaxLength(100, ErrorMessage = "L'email ne peut pas dépasser 100 caractères")]
        [EmailAddress(ErrorMessage = "L'adresse email n'est pas valide")]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        [MaxLength(20, ErrorMessage = "Le numéro de téléphone ne peut pas dépasser 20 caractères")]
        [Phone(ErrorMessage = "Le numéro de téléphone n'est pas valide")]
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Téléphone")]
        public string TelUtilisateur { get; set; }

        [Required(ErrorMessage = "Le matricule est obligatoire")]
        [MaxLength(20, ErrorMessage = "Le matricule ne peut pas dépasser 20 caractères")]
        [Display(Name = "Matricule")]
        public string MatriculeUtilisateur { get; set; }
    }
}
