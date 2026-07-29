using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class TelemetryService : ITelemetryService
    {
        public ISatelliteRepository SatelliteRepository;
        public ITelemetryRepository TelemetryRepository;
        public TelemetryService(ISatelliteRepository satelliteRepository, ITelemetryRepository telemetryRepository)
        {
            SatelliteRepository = satelliteRepository;
            TelemetryRepository = telemetryRepository;
        }
        public async Task<IEnumerable<TelemetryReport>> GetAllReportsAsync()
        {
            return await TelemetryRepository.GetAllAsync();
        }
        public async Task<TelemetryReport?> GetReportByIdAsync(int id)
        {
            return await TelemetryRepository.GetByIdAsync(id);
        }
        public async Task<IEnumerable<TelemetryReport>> GetAllBySatelliteIdAsync(int satelliteId)
        {
            return await TelemetryRepository.GetBySatelliteIdAsync(satelliteId);
        }
        public async Task<TelemetryReport?> SubmitTelemetryAsync(SubmitTelemetryRequest request)
        {
            var existing = await SatelliteRepository.GetByIdAsync(request.SatelliteId);

            if (existing == null)
            {
                return null;
            }

            if (request.BatteryPercent < 10)
            {
                return null;
            }

            if (request.TemperatureCelsius < -50 || request.TemperatureCelsius > 60)
            {
                return null;
            }

            if (request.SignalStrengthDb < -100)
            {
                return null;
            }

            TelemetryReport telemetryReport = new();
            telemetryReport.SatelliteId = request.SatelliteId;
            telemetryReport.BatteryPercent = request.BatteryPercent;
            telemetryReport.TemperatureCelsius = request.TemperatureCelsius;
            telemetryReport.SignalStrengthDb = request.SignalStrengthDb;
            telemetryReport.ReportedAt = DateTime.Now;
            TelemetryRepository.CreateAsync(telemetryReport);

            return telemetryReport;
        }
    }
}
