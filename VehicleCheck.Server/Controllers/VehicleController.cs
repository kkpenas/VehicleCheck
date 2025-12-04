using Microsoft.AspNetCore.Mvc;
using VehicleCheck.Server.Interfaces;
using VehicleCheck.Server.Models;

namespace VehicleCheck.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehicleController(IVehicleService vehicleService) : ControllerBase
    {
        private readonly IVehicleService _vehicleService = vehicleService;

        [HttpGet(Name = "GetVehicleList")]
        [ProducesResponseType(typeof(List<Vehicle>), 200)]
        public IActionResult GetVehicleList([FromQuery] string? make)
        {
            var vehicleList = _vehicleService.GetVehicleList(make);

            if(!ModelState.IsValid) return BadRequest(ModelState);

            return Ok(vehicleList);
        }
    }
}
