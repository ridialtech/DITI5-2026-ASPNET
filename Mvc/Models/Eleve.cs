using System;
using System.ComponentModel.DataAnnotations;

namespace Mvc.Models
{
    public class Eleve
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Matricule")]
        public string Matricule { get; set; }

        [Display(Name = "Nom")]
        public string Nom { get; set; }

        [Display(Name = "Prénom")]
        public string Prenom { get; set; }

        [Display(Name = "Sexe")]
        public string Sexe { get; set; }

        [Display(Name = "Date de naissance")]
        [DataType(DataType.Date)]
        public DateTime? DateNaiss { get; set; }

        [Display(Name = "Lieu de naissance")]
        public string LieuNaiss { get; set; }
    }
}
