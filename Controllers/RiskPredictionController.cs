using Microsoft.AspNetCore.Mvc;
using Florut_Mara_Lab5.Models;
using Florut_Mara_Lab5.Services;
using System.Threading.Tasks;

namespace Florut_Mara_Lab5.Controllers
{
    public class RiskPredictionController : Controller
    {
        private readonly IRiskPredictionService _riskService;

        public RiskPredictionController(IRiskPredictionService riskService)
        {
            _riskService = riskService;
        }

        // GET: /RiskPrediction/Index
        [HttpGet]
        public IActionResult Index()
        {
            return View(new RiskPredictionViewModel());
        }

        // POST: /RiskPrediction/Index
        [HttpPost]
        public async Task<IActionResult> Index(RiskPredictionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var input = new RiskInput
            {
                InspectionType = model.InspectionType,
                ViolationDescription = model.ViolationDescription
            };

            var prediction = await _riskService.PredictRiskAsync(input);

            model.PredictedRisk = string.IsNullOrEmpty(prediction)
                ? "No risk detected"
                : prediction;

            return View(model);
        }
    }
}
