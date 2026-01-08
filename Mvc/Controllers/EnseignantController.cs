using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Mvc.Models;
using PagedList;

namespace Mvc.Controllers
{
    public class EnseignantController : Controller
    {
        private BdEtablissementContext db = new BdEtablissementContext();

        // GET: Enseignant
        public ActionResult Index(string nom, string prenom, string specialite, int? page)
        {
            // Stocker les valeurs de recherche dans ViewBag pour les conserver dans le formulaire
            ViewBag.Nom = nom;
            ViewBag.Prenom = prenom;
            ViewBag.Specialite = specialite;

            // Récupérer tous les enseignants
            var liste = db.Enseignants.AsQueryable();

            // Filtrer par nom si non vide
            if (!string.IsNullOrEmpty(nom))
            {
                liste = liste.Where(e => e.NomUtilisateur.Contains(nom));
            }

            // Filtrer par prénom si non vide
            if (!string.IsNullOrEmpty(prenom))
            {
                liste = liste.Where(e => e.PrenomUtilisateur.Contains(prenom));
            }

            // Filtrer par spécialité si non vide
            if (!string.IsNullOrEmpty(specialite))
            {
                liste = liste.Where(e => e.SpecialiteEnseignant.Contains(specialite));
            }

            // Pagination
            int pageSize = 10; // Nombre d'éléments par page
            int pageNumber = (page ?? 1); // Numéro de page (1 par défaut)

            return View(liste.OrderBy(e => e.NomUtilisateur).ToPagedList(pageNumber, pageSize));
        }

        // GET: Enseignant/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Enseignant enseignant = db.Enseignants.Find(id);
            if (enseignant == null)
            {
                return HttpNotFound();
            }
            return View(enseignant);
        }

        // GET: Enseignant/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Enseignant/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdUtilisateur,NomUtilisateur,PrenomUtilisateur,Email,TelUtilisateur,MatriculeUtilisateur,SpecialiteEnseignant")] Enseignant enseignant)
        {
            if (ModelState.IsValid)
            {
                db.Enseignants.Add(enseignant);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(enseignant);
        }

        // GET: Enseignant/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Enseignant enseignant = db.Enseignants.Find(id);
            if (enseignant == null)
            {
                return HttpNotFound();
            }
            return View(enseignant);
        }

        // POST: Enseignant/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdUtilisateur,NomUtilisateur,PrenomUtilisateur,Email,TelUtilisateur,MatriculeUtilisateur,SpecialiteEnseignant")] Enseignant enseignant)
        {
            if (ModelState.IsValid)
            {
                db.Entry(enseignant).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(enseignant);
        }

        // GET: Enseignant/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Enseignant enseignant = db.Enseignants.Find(id);
            if (enseignant == null)
            {
                return HttpNotFound();
            }
            return View(enseignant);
        }

        // POST: Enseignant/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Enseignant enseignant = db.Enseignants.Find(id);
            db.Enseignants.Remove(enseignant);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
