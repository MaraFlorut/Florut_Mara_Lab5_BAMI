using System.Threading.Tasks;
using Florut_Mara_Lab5.Models;

namespace Florut_Mara_Lab5.Services
{
    public interface IRiskPredictionService
    {
        Task<string> PredictRiskAsync(RiskInput input);
    }
}
