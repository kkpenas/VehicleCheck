
using Microsoft.AspNetCore.SignalR;
using VehicleCheck.Server.Hubs;
using VehicleCheck.Server.Interfaces;

public class RegistrationCheckService(IHubContext<VehicleRegistrationHub> hubContext, IServiceScopeFactory scopeFactory) : BackgroundService
{
    private readonly IHubContext<VehicleRegistrationHub> _hubContext = hubContext;
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        while (!stoppingToken.IsCancellationRequested)
        {

            using (var scope = _scopeFactory.CreateScope())
            {
                var vehicleService = scope.ServiceProvider.GetRequiredService<IVehicleService>();

                var vehicles = vehicleService.GetVehicleList(null);
                var status = vehicles.Select(c => new
                {
                    c.Id,
                    c.Year,
                    c.Make,
                    c.Model,
                    Status = c.LicenseExpiry < DateTime.UtcNow ? "Expired" : "Valid"
                }).ToList();

                await _hubContext.Clients.All.SendAsync("ReceiveRegistrationStatus", status, cancellationToken: stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
