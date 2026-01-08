using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Mvc.Models
{
    public class CahierTexte
    {
        [Key]
        [Display(Name = "ID Cahier")]
        public int IdCahier { get; set; }

        [Required(ErrorMessage = "L'année du cahier de texte est obligatoire")]
        [MaxLength(10, ErrorMessage = "L'année ne peut pas dépasser 10 caractères")]
        [Display(Name = "Année Scolaire")]
        public string AnneeCahierTexte { get; set; }

        [Required(ErrorMessage = "Le chef de département est obligatoire")]
        [Display(Name = "ID Chef de Département")]
        public int IdChefDepartement { get; set; }

        [ForeignKey("IdChefDepartement")]
        [Display(Name = "Chef de Département")]
        public virtual Enseignant ChefDepartement { get; set; }
    }
}
