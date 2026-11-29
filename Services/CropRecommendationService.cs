
using CA_3.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace CA_3.Services
{
    public class CropRecommendationService
    {
        public List<CropSuggestion> GetRecommendations(FarmDetails farm)
        {
            string csvPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Data",
                "Crop_recommendation.csv"
            );

            if (!File.Exists(csvPath))
            {
                throw new FileNotFoundException(
                    "Crop dataset not found: " + csvPath);
            }

            var cropDistances =
                new Dictionary<string, List<double>>(
                    StringComparer.OrdinalIgnoreCase);

            // These divisors help balance different units.
            // They are approximate feature scales.
            double[] scales =
            {
                140.0, 145.0, 205.0,
                40.0, 100.0, 14.0, 300.0
            };

            using (var reader = new StreamReader(csvPath))
            {
                string header = reader.ReadLine() ?? "";

                string expected =
                    "N,P,K,temperature,humidity,ph,rainfall,label";

                if (!string.Equals(
                    header.Trim().Trim('\uFEFF'),
                    expected,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception(
                        "Unexpected CSV columns: " + header);
                }

                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] parts = line.Split(',');

                    if (parts.Length != 8)
                        continue;

                    double[] values = new double[7];
                    bool valid = true;

                    for (int i = 0; i < 7; i++)
                    {
                        if (!double.TryParse(
                            parts[i].Trim(),
                            NumberStyles.Float,
                            CultureInfo.InvariantCulture,
                            out values[i]))
                        {
                            valid = false;
                            break;
                        }
                    }

                    if (!valid)
                        continue;

                    string cropName =
                        parts[7].Trim().Trim('"');

                    if (string.IsNullOrWhiteSpace(cropName))
                        continue;

                    double[] input =
                    {
                        farm.Nitrogen,
                        farm.Phosphorus,
                        farm.Potassium,
                        farm.Temperature,
                        farm.Humidity,
                        farm.PH,
                        farm.Rainfall
                    };

                    double sum = 0;

                    for (int i = 0; i < 7; i++)
                    {
                        double difference =
                            (input[i] - values[i]) / scales[i];

                        sum += difference * difference;
                    }

                    double distance = Math.Sqrt(sum / 7.0);

                    if (!cropDistances.ContainsKey(cropName))
                    {
                        cropDistances[cropName] =
                            new List<double>();
                    }

                    cropDistances[cropName].Add(distance);
                }
            }

            if (cropDistances.Count == 0)
            {
                throw new Exception(
                    "No valid crop records were found in the CSV.");
            }

            // Find the nearest dataset examples for each crop.
            var bestCrops = cropDistances
                .Select(entry => new
                {
                    Name = entry.Key,
                    Distance = entry.Value
                        .OrderBy(d => d)
                        .Take(5)
                        .Average()
                })
                .OrderBy(crop => crop.Distance)
                .Take(3)
                .ToList();

            var suggestions = new List<CropSuggestion>();

            foreach (var crop in bestCrops)
            {
                // Similarity score, not success probability.
                int score = (int)Math.Round(
                    100.0 / (1.0 + crop.Distance));

                suggestions.Add(new CropSuggestion
                {
                    CropName = CultureInfo.CurrentCulture
                        .TextInfo.ToTitleCase(
                            crop.Name.ToLowerInvariant()),

                    SuitabilityScore = score,

                    Suitability = score >= 85
                        ? "Good Dataset Match"
                        : score >= 70
                            ? "Moderate Dataset Match"
                            : "Needs Further Assessment",

                    Reason =
                        "This crop matches similar records " +
                        "in the Kaggle dataset based on " +
                        "nitrogen, phosphorus, potassium, " +
                        "temperature, humidity, soil pH " +
                        "and rainfall. The score measures " +
                        "dataset similarity, not guaranteed yield.",

                    WaterRequirement =
                        "Check local irrigation requirements.",

                    GrowingSeason =
                        "Confirm the local sowing season.",

                    FarmingTip =
                        "Check local weather, soil test results " +
                        "and agricultural recommendations " +
                        "before selecting this crop.",

                    NitrogenAdvice = GetNutrientAdvice(
                        farm.Nitrogen, "Nitrogen"),

                    PhosphorusAdvice = GetNutrientAdvice(
                        farm.Phosphorus, "Phosphorus"),

                    PotassiumAdvice = GetNutrientAdvice(
                        farm.Potassium, "Potassium")
                });
            }

            return suggestions;
        }

        private string GetNutrientAdvice(
            double value,
            string nutrient)
        {
            if (value < 0)
            {
                return "Invalid value. Check your soil test.";
            }

            if (value == 0)
            {
                return "The entered value is zero. " +
                       "Verify it using a soil test.";
            }

            return $"Recorded {nutrient} value: {value}. " +
                   "Compare this reading with your soil " +
                   "laboratory report and local crop-specific " +
                   "fertilizer recommendations.";
        }
    } 
}
