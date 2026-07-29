namespace WebApplication1.Exceptions
{
    public class SatelliteNotFoundException : Exception
    {
        public SatelliteNotFoundException(int satelliteId) : base($"Satellite {satelliteId} is not found") { }
    }
}
