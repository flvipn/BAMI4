using System.Text.Json.Serialization;

namespace Iepan_Flaviu_Lab5.Models
{
    public class RiskInput
    {
        // serializeaza ca "inspectionType" nu "InspectionType"
        [JsonPropertyName("inspectionType")]
        public string InspectionType { get; set; }

        [JsonPropertyName("violationDescription")]
        public string ViolationDescription { get; set; }
    }
}