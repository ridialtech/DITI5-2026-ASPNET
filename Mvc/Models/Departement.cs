using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Mvc.Models
{
    public class Departement
    {
        [Key]
        [Display(Name = "ID Département")]
        public int IdDepartement { get; set; }

        [Required(ErrorMessage = "Le libellé du département est obligatoire")]
        [MaxLength(100, ErrorMessage = "Le libellé ne peut pas dépasser 100 caractères")]
        [Display(Name = "Libellé Département")]
        public string LibelleDepartement { get; set; }

        [Display(Name = "ID Chef de Département")]
        public int? IdChefDepartement { get; set; }

        [ForeignKey("IdChefDepartement")]
        [Display(Name = "Chef de Département")]
        public virtual Enseignant ChefDepartement { get; set; }
    }
}
