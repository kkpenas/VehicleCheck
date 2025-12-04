using System.Text.Json;
using VehicleCheck.Server.Interfaces;
using VehicleCheck.Server.Models;

namespace VehicleCheck.Server.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly List<Vehicle> _vehicles;

        public VehicleService(IWebHostEnvironment env)
        {
            var filePath = Path.Combine(env.ContentRootPath, "VehicleData.json");
            var json = File.ReadAllText(filePath);
            _vehicles = JsonSerializer.Deserialize<List<Vehicle>>(json) ?? [];
        }

        public IEnumerable<Vehicle> GetVehicleList(string? make)
        {

            return string.IsNullOrEmpty(make)
                        ? _vehicles
                        : _vehicles.Where(c => c.Make.Equals(make, StringComparison.OrdinalIgnoreCase));

        }
    }
}
