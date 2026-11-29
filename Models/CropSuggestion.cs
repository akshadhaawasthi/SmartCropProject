
namespace CA_3.Models
{
    public class CropSuggestion
    {
        public string CropName { get; set; } = string.Empty;

        public string Suitability { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public string WaterRequirement { get; set; } = string.Empty;

        public string GrowingSeason { get; set; } = string.Empty;

        public string FarmingTip { get; set; } = string.Empty;
        public int SuitabilityScore { get; set; }
        public string NitrogenAdvice { get; set; } = string.Empty;
        public string PhosphorusAdvice { get; set; } = string.Empty;
        public string PotassiumAdvice { get; set; } = string.Empty;
    }
}
