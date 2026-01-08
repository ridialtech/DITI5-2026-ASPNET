using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mvc.Models
{
    public class Enseignant : Utilisateur
    {
        [Required(ErrorMessage = "La spécialité est obligatoire")]
        [MaxLength(100, ErrorMessage = "La spécialité ne peut pas dépasser 100 caractères")]
        [Display(Name = "Spécialité")]
        public string SpecialiteEnseignant { get; set; }
    }
}
