using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Satellite
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed more then 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "OrbitAltitudeKm is required")]
        [Range(200, 40000, ErrorMessage = "OrbitAltitudeKm must be between 200 and 40000")]
        public int OrbitAltitudeKm { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public StatusEnum Status { get; set; }
    }
}
