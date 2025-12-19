using System.Text.RegularExpressions;
using location_de_voiture_.net.FrontOffice.Services;
using Microsoft.AspNetCore.Mvc;
using location_de_voiture_client_.net.FrontOffice.Services;
using location_de_voiture_.net.Shared.Models;
using location_de_voitures_client.Models;
using location_de_voiture_.net.FrontOffice.Services;



namespace location_de_voiture_client_.net.FrontOffice.Controllers;

public class AuthController : Controller
{
    private readonly AuthService _authService;
    public AuthController(AuthService authService) => _authService = authService;

    public IActionResult Login() => View();
    public IActionResult Register() => View();

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public IActionResult HandleLogin(LoginFormData data)
    {
        var user = _authService.LoginUser(data.email, data.mdp);
        if (user == null)
        {
            ModelState.AddModelError("", "Email ou mot de passe invalide");
            return View("Login", data);
        }

        HttpContext.Session.SetInt32("User_id", user.UserId);
        HttpContext.Session.SetString("User_email", user.Email);
        HttpContext.Session.SetString("User_name", user.FirstName);
        
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public IActionResult HandleRegistration(RegisterFormData data)
    {
        if (!ModelState.IsValid) return View("Register", data);
        
        if (data.mdp != data.mdp_conf)
        {
            ModelState.AddModelError("", "Les mots de passe ne correspondent pas");
            return View("Register", data);
        }
        
        if (!Regex.IsMatch(data.phone ?? "", @"^0\d{9}$"))
        {
            ModelState.AddModelError("", "Telephone incorrect");
            return View("Register", data);
        }

        // SIMPLE CIN REGEX: 1 or 2 letters followed by digits
        if (!Regex.IsMatch(data.cin ?? "", @"^[A-Z]{1,2}\d+"))
        {
            ModelState.AddModelError("", "CIN invalide");
            return View("Register", data);
        }
        var new_user = _authService.RegisterUser(data.prenom, data.nom, data.email, data.mdp, data.phone, data.cin);
        if (new_user == null)
        {
            ModelState.AddModelError("", "Email déjà utilisé");
            return View("Register", data);
        }

        HttpContext.Session.SetInt32("User_id", new_user.UserId);
        HttpContext.Session.SetString("User_email", new_user.Email);
        HttpContext.Session.SetString("User_name", new_user.FirstName);

        return RedirectToAction("Index", "Home");
    }
}