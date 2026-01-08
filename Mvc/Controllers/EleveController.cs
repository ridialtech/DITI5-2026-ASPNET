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
    public class EleveController : Controller
    {
        private BdEtablissementContext db = new BdEtablissementContext();

        // GET: Eleve
        public ActionResult Index(string nom, string prenom, int? page)
        {
            ViewBag.Nom = nom;
            ViewBag.Prenom = prenom;

            var liste = db.Eleves.AsQueryable();

            if (!string.IsNullOrEmpty(nom))
            {
                liste = liste.Where(e => e.Nom.Contains(nom));
            }

            if (!string.IsNullOrEmpty(prenom))
            {
                liste = liste.Where(e => e.Prenom.Contains(prenom));
            }

            int pageSize = 10;
            int pageNumber = (page ?? 1);

            return View(liste.OrderBy(e => e.Nom).ToPagedList(pageNumber, pageSize));
        }

        // GET: Eleve/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Eleve eleve = db.Eleves.Find(id);
            if (eleve == null)
            {
                return HttpNotFound();
            }
            return View(eleve);
        }

        // GET: Eleve/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Eleve/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Matricule,Nom,Prenom,Sexe,DateNaiss,LieuNaiss")] Eleve eleve)
        {
            if (ModelState.IsValid)
            {
                db.Eleves.Add(eleve);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(eleve);
        }

        // GET: Eleve/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Eleve eleve = db.Eleves.Find(id);
            if (eleve == null)
            {
                return HttpNotFound();
            }
            return View(eleve);
        }

        // POST: Eleve/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Matricule,Nom,Prenom,Sexe,DateNaiss,LieuNaiss")] Eleve eleve)
        {
            if (ModelState.IsValid)
            {
                db.Entry(eleve).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(eleve);
        }

        // GET: Eleve/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Eleve eleve = db.Eleves.Find(id);
            if (eleve == null)
            {
                return HttpNotFound();
            }
            return View(eleve);
        }

        // POST: Eleve/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Eleve eleve = db.Eleves.Find(id);
            db.Eleves.Remove(eleve);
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
