using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class TelemetryRepository : ITelemetryRepository
    {
        private readonly List<TelemetryReport> _telemetryReports = new();
        private int _nextId = 1;
        public async Task<IEnumerable<TelemetryReport>> GetAllAsync()
        {
            await Task.Delay(10);

            return _telemetryReports;
        }
        public async Task<TelemetryReport?> GetByIdAsync(int id)
        {
            await Task.Delay(10);

            var existing = _telemetryReports
                .FirstOrDefault(t => t.Id == id);
            if (existing == null)
            {
                return null;
            }
            return existing;
        }
        public async Task<IEnumerable<TelemetryReport>> GetBySatelliteIdAsync(int satelliteId)
        {
            await Task.Delay(10);

            return _telemetryReports
                .Where(t => t.SatelliteId == satelliteId);
        }
        public async Task<TelemetryReport> CreateAsync(TelemetryReport report)
        {
            await Task.Delay(10);

            report.Id = _nextId++;

            _telemetryReports.Add(report);

            return report;
        }
    }
}
