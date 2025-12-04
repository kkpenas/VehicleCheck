using VehicleCheck.Server.Models;

namespace VehicleCheck.Server.Interfaces
{
    public interface IVehicleService
    {
        IEnumerable<Vehicle> GetVehicleList(string? make);
    }
}