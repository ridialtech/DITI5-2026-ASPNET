using System;

namespace Mvc.Models
{
    public class rptEleve
    {
        public string Matricule { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Sexe { get; set; }
        public DateTime? DateNaiss { get; set; }
        public string LieuNaiss { get; set; }
    }
}
