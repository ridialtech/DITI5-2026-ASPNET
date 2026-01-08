using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Mvc.Models
{
    public class BdEtablissementContext : DbContext
    {
        public BdEtablissementContext() : base("connBdEtablissement")
        {
        }

        public DbSet<Eleve> Eleves { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Enseignant> Enseignants { get; set; }
        public DbSet<Departement> Departements { get; set; }
        public DbSet<CahierTexte> CahiersTexte { get; set; }
        public DbSet<EnseignantCahierTexte> EnseignantsCahiersTexte { get; set; }
        public DbSet<Employe> Employes { get; set; }
    }
}