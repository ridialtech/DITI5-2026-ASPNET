using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Mvc.Models
{
    public class EnseignantCahierTexte
    {
        [Key, Column(Order = 1)]
        [Display(Name = "ID Enseignant")]
        public int IdEnseignant { get; set; }

        [Key, Column(Order = 2)]
        [Display(Name = "ID Cahier de Texte")]
        public int IdCahierTexte { get; set; }

        [ForeignKey("IdEnseignant")]
        [Display(Name = "Enseignant")]
        public virtual Enseignant Enseignant { get; set; }

        [ForeignKey("IdCahierTexte")]
        [Display(Name = "Cahier de Texte")]
        public virtual CahierTexte CahierTexte { get; set; }
    }
}
