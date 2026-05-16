using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GestionCotisation.Data;
using System.Linq;

namespace GestionCotisation.Controllers
{
    [Authorize(Roles = "Admin,Treasurer")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
{
    decimal cotisationFixe = 5000;

    var totalMembers = _context.Members.Count();

    var totalPaiements = _context.Paiements
        .Sum(p => (decimal?)p.Montant) ?? 0;

    var totalDettes = _context.Members
        .ToList()
        .Sum(m =>
        {
            var paiement = _context.Paiements
                .Where(p => p.MemberId == m.Id)
                .Sum(p => (decimal?)p.Montant) ?? 0;

            return Math.Max(0, cotisationFixe - paiement);
        });

    ViewBag.TotalMembers = totalMembers;
    ViewBag.TotalPaiements = totalPaiements;
    ViewBag.TotalDettes = totalDettes;

    return View();
}
    }
}