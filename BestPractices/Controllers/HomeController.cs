using Best_Practices.Infraestructure.Factories;
using Best_Practices.Models;
using Best_Practices.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;

namespace Best_Practices.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IVehicleRepository _vehicleRepository;

        public HomeController(IVehicleRepository vehicleRepository, ILogger<HomeController> logger)
        {
            _vehicleRepository = vehicleRepository;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var model = new HomeViewModel();
            
            // --- CORRECCIÓN CRÍTICA ---
            // Antes: model.Vehicles = VehicleCollection.Instance.Vehicles; 
            // Ahora: Usamos el repositorio inyectado. Esto permite mockear datos.
            model.Vehicles = _vehicleRepository.GetVehicles(); 
            // --------------------------

            string error = Request.Query.ContainsKey("error") ? Request.Query["error"].ToString() : null;
            ViewBag.ErrorMessage = error;

            return View(model);
        }

        [HttpGet]
        public IActionResult AddMustang()
        {
            return AddVehicleProcess(new FordMustangCreator());
        }

        [HttpGet]
        public IActionResult AddExplorer()
        {
            return AddVehicleProcess(new FordExplorerCreator());
        }

        // REQUERIMIENTO: Nuevo endpoint para Ford Escape
        [HttpGet]
        public IActionResult AddEscape()
        {
            return AddVehicleProcess(new FordEscapeCreator());
        }

        // Refactorización: Método privado para evitar repetir código (DRY)
        private IActionResult AddVehicleProcess(Creator factory)
        {
            var vehicle = factory.Create();
            _vehicleRepository.AddVehicle(vehicle);
            return Redirect("/");
        }

        [HttpGet]
        public IActionResult StartEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                if (vehicle == null) throw new Exception("Vehicle not found");
                vehicle.StartEngine();
                return Redirect("/");
            }
            catch(Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult AddGas(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                if (vehicle == null) throw new Exception("Vehicle not found");
                vehicle.AddGas();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult StopEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                if (vehicle == null) throw new Exception("Vehicle not found");
                vehicle.StopEngine();
                return Redirect("/");
            }
            catch(Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}