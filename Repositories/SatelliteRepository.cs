using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class SatelliteRepository : ISatelliteRepository
    {
        private readonly List<Satellite> _satellites;
        private int _nextId;
        public SatelliteRepository()
        {
            _satellites = new List<Satellite>
            {
                new Satellite
                {
                    Id = 1,
                    Name = "Amos-17 Communication",
                    OrbitAltitudeKm = 35786, // בטווח 200-40000
                    Status = StatusEnum.Active
                },

                // 2. לוויין מחקר וצילום שנמצא כרגע במצב המתנה
                new Satellite
                {
                    Id = 2,
                    Name = "Ofek-16 Reconnaissance",
                    OrbitAltitudeKm = 600,
                    Status = StatusEnum.Standby
                },

                // 3. לוויין מזג אוויר ותיק שיצא משימוש והושבת
                new Satellite
                {
                    Id = 3,
                    Name = "MeteoSat-5 Weather",
                    OrbitAltitudeKm = 850,
                    Status = StatusEnum.Decommissioned
                },

                // 4. תחנת מחקר במסלול נמוך מאוד (קרוב למינימום המותר)
                new Satellite
                {
                    Id = 4,
                    Name = "ISS Research Outpost",
                    OrbitAltitudeKm = 420,
                    Status = StatusEnum.Active
                },

                // 5. לוויין ניווט חדש שנמצא בגובה מקסימלי וכעת בהמתנה להפעלה
                new Satellite
                {
                    Id = 5,
                    Name = "GPS-Navi-X9",
                    OrbitAltitudeKm = 20200,
                    Status = StatusEnum.Standby
                }
            };
            _nextId = 6;
        }
        public async Task<IEnumerable<Satellite>> GetAllAsync()
        {
            await Task.Delay(10);

            return _satellites;
        }
        public async Task<Satellite?> GetByIdAsync(int id)
        {
            await Task.Delay(10);

            return _satellites
                .FirstOrDefault(s => s.Id == id);
        }
        public async Task<Satellite> CreateAsync(Satellite satellite)
        {
            await Task.Delay(10);

            satellite.Id = _nextId++;

            _satellites.Add(satellite);

            return satellite;
        }
        public async Task<Satellite?> UpdateAsync(int id, Satellite satellite)
        {
            await Task.Delay(10);

            var existing = _satellites
                .FirstOrDefault(s => s.Id == id);

            if (existing == null)
            {
                return null;
            }

            existing.Name = satellite.Name;
            existing.OrbitAltitudeKm = satellite.OrbitAltitudeKm;
            existing.Status = satellite.Status;

            return existing;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            await Task.Delay(10);

            var existing = _satellites
                .FirstOrDefault(s => s.Id == id);

            if (existing == null)
            {
                return false;
            }
            _satellites.Remove(existing);
            return true;
        }
    }
}
