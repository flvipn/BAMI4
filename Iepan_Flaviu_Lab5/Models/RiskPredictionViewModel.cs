using System.Net.NetworkInformation;

namespace Iepan_Flaviu_Lab5.Models
{
    public class RiskPredictionViewModel
    {
        public String InspectionType { get; set; }
        public string ViolationDescription { get; set; }

        // ce da api:
        public string ? PredictedRisk { get; set; }
    }
}
