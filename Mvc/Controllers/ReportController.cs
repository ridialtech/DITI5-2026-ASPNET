using Microsoft.Reporting.WebForms;
using Mvc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Mvc.Controllers
{
    public class ReportController : Controller
    {
        private BdEtablissementContext db = new BdEtablissementContext();

        // GET: Report
        public ActionResult Index()
        {
            return View();
        }

        // GET: Report/ElevesReport
        public ActionResult ElevesReport(string format = "PDF")
        {
            var eleves = db.Eleves.ToList();
            return GenerateReport("RptEleves", "dsEleves", eleves, format);
        }

        // GET: Report/EnseignantsReport
        public ActionResult EnseignantsReport(string format = "PDF")
        {
            var enseignants = db.Enseignants.ToList();
            return GenerateReport("RptEnseignants", "dsEnseignants", enseignants, format);
        }

        // Méthode générique pour générer les rapports
        private ActionResult GenerateReport<T>(string reportName, string dataSetName, IEnumerable<T> data, string format)
        {
            string reportPath = Server.MapPath($"~/Report/{reportName}.rdlc");

            LocalReport localReport = new LocalReport();
            localReport.ReportPath = reportPath;
            localReport.DataSources.Add(new ReportDataSource(dataSetName, data));

            string mimeType;
            string encoding;
            string fileNameExtension;
            string[] streams;
            Warning[] warnings;

            byte[] renderedBytes = localReport.Render(
                format,
                null,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);

            string fileName = $"{reportName}_{DateTime.Now:yyyyMMdd_HHmmss}.{fileNameExtension}";

            return File(renderedBytes, mimeType, fileName);
        }

        // GET: Report/PreviewEleves - Affiche le rapport dans une vue
        public ActionResult PreviewEleves()
        {
            return View();
        }

        // GET: Report/GetElevesReportData - Pour AJAX
        [HttpGet]
        public JsonResult GetElevesReportData()
        {
            var eleves = db.Eleves.Select(e => new
            {
                e.Id,
                e.Matricule,
                e.Nom,
                e.Prenom,
                e.Sexe,
                DateNaiss = e.DateNaiss,
                e.LieuNaiss
            }).ToList();

            return Json(eleves, JsonRequestBehavior.AllowGet);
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
