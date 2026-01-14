using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Proiect_ciocolata.Models;
namespace Proiect_ciocolata.Services
{
    public class AmountPredictionService : IAmountPredictionService
    {
        private readonly HttpClient _httpClient;

        public AmountPredictionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AmountPredictionViewModel> PredictAmountAsync(AmountPredictionViewModel input)
        {
            var response = await _httpClient.PostAsJsonAsync("https://localhost:52649/predict", input);

            if (response.IsSuccessStatusCode)
            {
                var prediction = await response.Content.ReadFromJsonAsync<PredictionResponse>();
                input.Score = prediction.Score;
            }

            return input;
        }
    }
}
