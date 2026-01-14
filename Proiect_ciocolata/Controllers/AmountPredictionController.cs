using Microsoft.AspNetCore.Mvc;
using Proiect_ciocolata.Models;
using Proiect_ciocolata.Services;

namespace Proiect_ciocolata.Controllers
{
    public class AmountPredictionController : Controller
    {
        private readonly IAmountPredictionService _predictionService;

        public AmountPredictionController(IAmountPredictionService predictionService)
        {
            _predictionService = predictionService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new AmountPredictionViewModel();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(AmountPredictionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var input = new AmountPredictionViewModel
            {
                sales_Person = model.sales_Person,
                country = model.country,
                product = model.product,
                boxes_Shipped = model.boxes_Shipped
            };

            var prediction = await _predictionService.PredictAmountAsync(input);

            model.Score = prediction.Score;

            return View(model);
        }
    }
}
