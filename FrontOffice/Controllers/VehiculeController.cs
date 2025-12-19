using Microsoft.AspNetCore.Mvc;
using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.FrontOffice.Services;

namespace location_de_voiture_client_.net.FrontOffice.Controllers;

public class VehiculeController : Controller
{
    //DI
    private readonly VehiculeService _vehiculeService; 

    public VehiculeController(VehiculeService vehiculeService)
    {
        _vehiculeService = vehiculeService;
    }
    [HttpGet]
    public IActionResult Index()
    {
        var vehicules = _vehiculeService.GetAllCars();
        if (vehicules == null || vehicules.Count == 0)
        {
            ModelState.AddModelError("", "Vehicules not found");
            return View("Vehicules");
        }
        
        // return RedirectToActionResult("~/Views/Vehicules/Vehicules.cshtml", vehicules);
        return View("Vehicules", vehicules);
    } 
    

}