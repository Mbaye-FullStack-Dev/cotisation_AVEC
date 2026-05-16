using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using GestionCotisation.Data;
using GestionCotisation.Models;
using System.Linq;

[Authorize]
public class MemberDashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public MemberDashboardController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        // Récupérer l'utilisateur connecté
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return RedirectToAction("Login", "Account", new { area = "Identity" });
        }

        // Chercher un membre existant ou créer un membre par défaut
        var member = _context.Members.FirstOrDefault();
        
        if (member == null)
        {
            member = new Member 
            { 
                Nom = "Utilisateur",
                Prenom = "Standard",
                Telephone = "000000000"
            };
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
        }

        if (member == null)
        {
            return Content("Aucun membre trouvé. Veuillez contacter l'administrateur.");
        }

        // Cotisation fixe de 5000 FCFA par membre
        decimal cotisationFixe = 5000;

        // Calcul des paiements du membre
        var paiements = _context.Paiements
            .Where(p => p.MemberId == member.Id)
            .ToList();

        decimal totalPaiements = paiements.Sum(p => p.Montant);

        // Calcul de la dette : Cotisation fixe - Paiements réels
        decimal dette = Math.Max(0, cotisationFixe - totalPaiements);

        ViewBag.Member = member;
        ViewBag.Paiements = paiements;
        ViewBag.Dette = dette;
        ViewBag.UserEmail = currentUser.Email; // Pour afficher l'email dans la vue

        return View();
    }
}
