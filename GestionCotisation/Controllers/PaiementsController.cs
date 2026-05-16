using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using GestionCotisation.Data;
using GestionCotisation.Models;
using ClosedXML.Excel;
using System.IO;
using Rotativa.AspNetCore;


namespace GestionCotisation.Controllers
{
    [Authorize(Roles = "Admin,Treasurer")]
    public class PaiementsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PaiementsController> _logger;

        public PaiementsController(ApplicationDbContext context, ILogger<PaiementsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // 🔵 LISTE DES PAIEMENTS
        public async Task<IActionResult> Index()
        {
            try
            {
                var paiements = _context.Paiements
                    .Include(p => p.Member);

                var list = await paiements.ToListAsync();
                return View(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du chargement des paiements.");
                // show friendly message and return empty list to avoid crashing the page
                TempData["ErrorMessage"] = "Impossible de charger les paiements. Vérifiez les logs du serveur.";
                return View(new List<Paiement>());
            }
        }

        // 🔍 DETAILS
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var paiement = await _context.Paiements
                .Include(p => p.Member)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (paiement == null) return NotFound();

            return View(paiement);
        }

        // ➕ CREATE (GET)
        public IActionResult Create()
        {
            ViewBag.MemberId = new SelectList(_context.Members, "Id", "FullName");
            return View();
        }

        // ➕ CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Montant,DatePaiement,MemberId")] Paiement paiement)
        {
            if (ModelState.IsValid)
            {
                _context.Add(paiement);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MemberId = new SelectList(_context.Members, "Id", "FullName", paiement.MemberId);
            return View(paiement);
        }

        // ✏️ EDIT (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var paiement = await _context.Paiements.FindAsync(id);
            if (paiement == null) return NotFound();

            ViewBag.MemberId = new SelectList(_context.Members, "Id", "FullName", paiement.MemberId);

            return View(paiement);
        }

        // ✏️ EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Montant,DatePaiement,MemberId")] Paiement paiement)
        {
            if (id != paiement.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(paiement);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaiementExists(paiement.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MemberId = new SelectList(_context.Members, "Id", "FullName", paiement.MemberId);
            return View(paiement);
        }

        // ❌ DELETE (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var paiement = await _context.Paiements
                .Include(p => p.Member)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (paiement == null) return NotFound();

            return View(paiement);
        }

        // ❌ DELETE (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paiement = await _context.Paiements.FindAsync(id);
            if (paiement != null)
            {
                _context.Paiements.Remove(paiement);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // CALCUL DETTE
        public decimal CalculerDette(int memberId)
        {
            // Cotisation fixe de 5000 FCFA par membre
            decimal cotisationFixe = 5000;

            var totalPaiements = _context.Paiements
                .Where(p => p.MemberId == memberId)
                .Sum(p => (decimal?)p.Montant) ?? 0;

            // Dette : Cotisation fixe - Paiements réels
            return Math.Max(0, cotisationFixe - totalPaiements);
        }

        // AFFICHER DETTE
        public IActionResult Dette(int id)
        {
            var member = _context.Members.Find(id);
            var dette = CalculerDette(id);

            ViewBag.Member = member;
            ViewBag.Dette = dette;

            return View();
        }

        //exprot
        public IActionResult ExportCSV()
{
    var data = _context.Paiements
        .Select(p => new
        {
            p.Id,
            p.Montant,
            p.DatePaiement,
            Member = p.Member.Nom + " " + p.Member.Prenom
        }).ToList();

    var csv = "Id,Montant,Date,Membre\n";

    foreach (var item in data)
    {
        csv += $"{item.Id},{item.Montant},{item.DatePaiement},{item.Member}\n";
    }

    return File(System.Text.Encoding.UTF8.GetBytes(csv),
        "text/csv",
        "paiements.csv");
}


public IActionResult ExportExcel()
{
    var paiements = _context.Paiements
        .Select(p => new
        {
            p.Id,
            p.Montant,
            p.DatePaiement,
            Member = p.Member.Nom + " " + p.Member.Prenom
        }).ToList();

    using (var workbook = new XLWorkbook())
    {
        var worksheet = workbook.Worksheets.Add("Paiements");

        worksheet.Cell(1, 1).Value = "Id";
        worksheet.Cell(1, 2).Value = "Montant";
        worksheet.Cell(1, 3).Value = "Date";
        worksheet.Cell(1, 4).Value = "Membre";

        for (int i = 0; i < paiements.Count; i++)
        {
            worksheet.Cell(i + 2, 1).Value = paiements[i].Id;
            worksheet.Cell(i + 2, 2).Value = paiements[i].Montant;
            worksheet.Cell(i + 2, 3).Value = paiements[i].DatePaiement;
            worksheet.Cell(i + 2, 4).Value = paiements[i].Member;
        }

        using (var stream = new MemoryStream())
        {
            workbook.SaveAs(stream);
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "paiements.xlsx");
        }
    }
}

        // 📄 EXPORT PDF
        public IActionResult ExportPDF()
        {
            var data = _context.Paiements.ToList();
            return new ViewAsPdf("PDFView", data)
            {
                FileName = "paiements.pdf"
            };
        }

        private bool PaiementExists(int id)
        {
            return _context.Paiements.Any(e => e.Id == id);
        }
    }
}