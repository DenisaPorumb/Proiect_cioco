using System.Threading.Tasks;
using Proiect_ciocolata.Models;
namespace Proiect_ciocolata.Services
{
    public interface IAmountPredictionService
    {
        Task<AmountPredictionViewModel> PredictAmountAsync(AmountPredictionViewModel input);
    }
}
