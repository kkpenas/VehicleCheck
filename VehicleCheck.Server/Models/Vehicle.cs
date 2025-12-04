namespace VehicleCheck.Server.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public int? Year { get; set; }
        public required string Make { get; set; }
        public required string Model { get; set; }
        public required DateTime LicenseExpiry { get; set; }
        public string? RegistrationNo { get; set; }
        public string? Status { get; set; }
    }
}
