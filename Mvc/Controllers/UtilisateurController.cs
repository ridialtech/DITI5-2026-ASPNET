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
    public class UtilisateurController : Controller
    {
        private BdEtablissementContext db = new BdEtablissementContext();

        // GET: Utilisateur
        public ActionResult Index(string nom, string prenom, int? page)
        {
            // Stocker les valeurs de recherche dans ViewBag pour les conserver dans le formulaire
            ViewBag.Nom = nom;
            ViewBag.Prenom = prenom;

            // Récupérer tous les utilisateurs
            var liste = db.Utilisateurs.AsQueryable();

            // Filtrer par nom si non vide
            if (!string.IsNullOrEmpty(nom))
            {
                liste = liste.Where(u => u.NomUtilisateur.Contains(nom));
            }

            // Filtrer par prénom si non vide
            if (!string.IsNullOrEmpty(prenom))
            {
                liste = liste.Where(u => u.PrenomUtilisateur.Contains(prenom));
            }

            // Pagination
            int pageSize = 1; // Nombre d'éléments par page
            int pageNumber = (page ?? 1); // Numéro de page (1 par défaut)

            return View(liste.OrderBy(u => u.NomUtilisateur).ToPagedList(pageNumber, pageSize));
        }

        // GET: Utilisateur/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Utilisateur utilisateur = db.Utilisateurs.Find(id);
            if (utilisateur == null)
            {
                return HttpNotFound();
            }
            return View(utilisateur);
        }

        // GET: Utilisateur/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Utilisateur/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdUtilisateur,NomUtilisateur,PrenomUtilisateur,Email,TelUtilisateur,MatriculeUtilisateur")] Utilisateur utilisateur)
        {
            if (ModelState.IsValid)
            {
                db.Utilisateurs.Add(utilisateur);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(utilisateur);
        }

        // GET: Utilisateur/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Utilisateur utilisateur = db.Utilisateurs.Find(id);
            if (utilisateur == null)
            {
                return HttpNotFound();
            }
            return View(utilisateur);
        }

        // POST: Utilisateur/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdUtilisateur,NomUtilisateur,PrenomUtilisateur,Email,TelUtilisateur,MatriculeUtilisateur")] Utilisateur utilisateur)
        {
            if (ModelState.IsValid)
            {
                db.Entry(utilisateur).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(utilisateur);
        }

        // GET: Utilisateur/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Utilisateur utilisateur = db.Utilisateurs.Find(id);
            if (utilisateur == null)
            {
                return HttpNotFound();
            }
            return View(utilisateur);
        }

        // POST: Utilisateur/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Utilisateur utilisateur = db.Utilisateurs.Find(id);
            db.Utilisateurs.Remove(utilisateur);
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
