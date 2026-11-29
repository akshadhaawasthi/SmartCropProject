
using System.ComponentModel.DataAnnotations;

namespace CA_3.Models
{
    public class FarmDetails
    {
        [Required(ErrorMessage = "Please enter your location.")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your land area.")]
        [Range(0.1, 10000, ErrorMessage = "Enter a valid land area.")]
        public double LandArea { get; set; }

        [Required(ErrorMessage = "Please enter nitrogen value.")]
        [Range(0, 200, ErrorMessage = "Nitrogen must be between 0 and 200.")]
        public double Nitrogen { get; set; }

        [Required(ErrorMessage = "Please enter phosphorus value.")]
        [Range(0, 200, ErrorMessage = "Phosphorus must be between 0 and 200.")]
        public double Phosphorus { get; set; }

        [Required(ErrorMessage = "Please enter potassium value.")]
        [Range(0, 300, ErrorMessage = "Potassium must be between 0 and 300.")]
        public double Potassium { get; set; }

        [Required(ErrorMessage = "Please enter soil pH.")]
        [Range(0, 14, ErrorMessage = "Soil pH must be between 0 and 14.")]
        public double PH { get; set; }

        [Required(ErrorMessage = "Please select your soil type.")]
        public string SoilType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select your irrigation source.")]
        public string IrrigationSource { get; set; } = string.Empty;

        [Range(-10, 60, ErrorMessage = "Temperature must be between -10 and 60°C.")]
        public double Temperature { get; set; }

        [Range(0, 100, ErrorMessage = "Humidity must be between 0 and 100%.")]
        public double Humidity { get; set; }

        [Range(0, 5000, ErrorMessage = "Rainfall must be between 0 and 5000 mm.")]
        public double Rainfall { get; set; }
    }
}
