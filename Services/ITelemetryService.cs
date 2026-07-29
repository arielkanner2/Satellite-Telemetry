using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface ITelemetryService
    {
        Task<IEnumerable<TelemetryReport>> GetAllReportsAsync();
        Task<TelemetryReport?> GetReportByIdAsync(int id);
        Task<IEnumerable<TelemetryReport>> GetAllBySatelliteIdAsync(int satelliteId);
        Task<TelemetryReport?> SubmitTelemetryAsync(SubmitTelemetryRequest request);
    }
}
