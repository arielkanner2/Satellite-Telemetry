namespace WebApplication1.Exceptions
{
    public class CriticalTelemetryException : Exception
    {
        public CriticalTelemetryException(int satelliteId, string reason) : base($"Satellite {satelliteId} has critical exception. Reason: {reason}") { }
    }
}
