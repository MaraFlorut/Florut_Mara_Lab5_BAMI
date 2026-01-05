namespace Florut_Mara_Lab5.Models
{
    public class RiskPredictionViewModel
    {
        public string InspectionType { get; set; }
        public string ViolationDescription { get; set; }

        //rezultat intors de API
        public string PredictedRisk { get; set; }
    }
}
