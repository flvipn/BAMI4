using System.Threading.Tasks;
using Iepan_Flaviu_Lab5.Models;
namespace Iepan_Flaviu_Lab5.Services
{
    public interface IRiskPredictionService
    {
        Task<string> PredictRiskAsync(RiskInput input);
    }
}
