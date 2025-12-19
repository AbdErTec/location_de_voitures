using DocumentFormat.OpenXml.Office2010.ExcelAc;
using location_de_voiture_.net.Shared.Models;
using location_de_voiture_client_.net.FrontOffice.Services;
using location_de_voitures_client.Models;

namespace location_de_voitures_client.Controllers;
using Microsoft.AspNetCore.Mvc;

using location_de_voiture_.net.FrontOffice.Services;

public class UserController : Controller
{
    private readonly UserService _userService;
    private readonly ReservationService _reservationService;

    public UserController(UserService userService, ReservationService reservationService)
    {
        _userService = userService;
        _reservationService = reservationService;
    }

    public IActionResult Profile()
    {
        var user_id = HttpContext.Session.GetInt32("User_id");
        if (user_id == null) return RedirectToAction("Login", "Auth");

        var data = new ProfileData
        {
            user = _userService.getUserById(user_id.Value),
            reservations = _reservationService.GetReservationsByUserIdLastMonth(user_id)
        };
        return View("Profile", data);
    }
    
    

    [HttpPost]
    public IActionResult UpdateProfile(ProfileData data, string phone, string cin)
    {
        var user_id = HttpContext.Session.GetInt32("User_id");
        if (user_id == null) return RedirectToAction("Index", "Home");

        var ok = _userService.updateUser(user_id.Value, data.user.FirstName, data.user.LastName, data.user.Email, data.user.PasswordHash, phone, cin);

        if (ok)
        {
            TempData["Message"] = "Profil mis à jour !";
            HttpContext.Session.SetString("User_name", data.user.FirstName);
        }
        else
        {
            TempData["Message"] = "Erreur lors de la mise à jour.";
        }

        return RedirectToAction("Profile");
    }

    public IActionResult DeleteUser()
    {
        var user_id = HttpContext.Session.GetInt32("User_id");
        if (user_id != null)
        {
            _userService.deleteUser(user_id.Value);
            HttpContext.Session.Clear();
        }
        return RedirectToAction("Index", "Home");
    }
}