using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class TelemetryReport
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "SatelliteId is required")]
        public int SatelliteId { get; set; }

        [Required(ErrorMessage = "BatteryPercent is required")]
        [Range(0, 100, ErrorMessage = "BatteryPercent must be between 0 and 100")]
        public int BatteryPercent { get; set; }

        [Required(ErrorMessage = "TemperatureCelsius is required")]
        [Range(-100, 100, ErrorMessage = "TemperatureCelsius must be between -100 and 100")]
        public int TemperatureCelsius { get; set; }

        [Required(ErrorMessage = "SignalStrengthDb is required")]
        [Range(-100, 100, ErrorMessage = "SignalStrengthDb must be between -120 and 0")]
        public int SignalStrengthDb { get; set; }

        public DateTime ReportedAt { get; set; }

        public string Status { get; set; } = "Normal";
    }
}
