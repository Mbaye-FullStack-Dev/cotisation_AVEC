using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GestionCotisation.Models;
using Microsoft.AspNetCore.Authorization;

namespace GestionCotisation.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity.IsAuthenticated)
        {
            if (User.IsInRole("Member"))
            {
                return RedirectToAction("Index", "MemberDashboard");
            }

            if (User.IsInRole("Admin") || User.IsInRole("Treasurer"))
            {
                return RedirectToAction("Index", "Dashboard");
            }
        }

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
