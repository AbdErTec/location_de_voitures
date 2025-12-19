    // public IActionResult createReservation(){}
    // public IActionResult deleteReservation(){}
    // public IActionResult GetReservationById(){}
    // public IActionResult GetReservationByUserId(){}
    // public IActionResult createBonDeReservation(){}
    using Microsoft.AspNetCore.Mvc;
    using location_de_voiture_.net.Shared.Models;
    using System.Collections.Generic;
    using location_de_voiture_.net.FrontOffice.Services;
    using location_de_voiture_client_.net.FrontOffice.Services;
    using location_de_voitures_client.Models;

    namespace location_de_voiture_client_.net.FrontOffice.Controllers
    {
      public class ReservationController : Controller
{
    private readonly VehiculeService _vehiculeService;
    private readonly ReservationService _reservationService;
    private readonly UserService _userService;

    public ReservationController(VehiculeService vehiculeService, ReservationService reservationService, UserService userService)
    {
        _reservationService = reservationService;
        _vehiculeService = vehiculeService;
        _userService = userService;
    }

    public IActionResult Index(int? id)
    {
        if (HttpContext.Session.GetInt32("User_id") == null) return RedirectToAction("Login", "Auth");
        
        ViewBag.Vehicules = _vehiculeService.GetAllCars();
        ViewBag.SelectedVehiculeId = id;
        return View("Create", new ReservationFormData());
    }

    [HttpPost]
    public IActionResult CreateReservation(int vehicule_id, DateTime date_start, DateTime date_finish)
    {
        var user_id = HttpContext.Session.GetInt32("User_id");
        if (user_id == null) return RedirectToAction("Login", "Auth");
        
        var client = _userService.getClientByUserId(user_id.Value);
        if (client == null)  return RedirectToAction("Login", "Auth");
        
        var car = _vehiculeService.GetCarById(vehicule_id);
        if (car == null) return RedirectToAction("Index", "Vehicule");

        // Simple price calculation: (Days * DailyPrice)
        decimal price = (decimal)(date_finish - date_start).TotalDays * car.DailyPrice;
        if (price <= 0) price = car.DailyPrice; 

        var ok = _reservationService.CreateReservation(vehicule_id, client.ClientId, date_start, date_finish, price);
        
        TempData["Message"] = ok ? "Demande de réservation envoyée !" : "Erreur lors de la réservation.";
        return RedirectToAction("Index", "Vehicule");
    }

    public IActionResult MesReservations()
    {
        var user_id = HttpContext.Session.GetInt32("User_id");
        
        var client = _userService.getClientByUserId(user_id.Value);
        if (client == null)  return RedirectToAction("Login", "Auth");

        if (user_id == null) return RedirectToAction("Login", "Auth");

        var reservations = _reservationService.GetReservationsByClientId(client.ClientId);
        return View("Reservations", reservations);
    }

    public IActionResult DeleteReservation(int id)
    {
        var user_id = HttpContext.Session.GetInt32("User_id");
        if (user_id == null) return RedirectToAction("Login", "Auth");

        var res = _reservationService.GetReservationsById(id);
        if (res == null || res.ClientId != user_id) return RedirectToAction("MesReservations");

        if (res.Status != "Pending")
        {
            TempData["Message"] = "Impossible d'annuler une réservation déjà traitée.";
            return RedirectToAction("MesReservations");
        }

        _reservationService.DeleteReservation(id);
        TempData["Message"] = "Réservation annulée !";
        return RedirectToAction("MesReservations");
    }
}  
        
        
    }
