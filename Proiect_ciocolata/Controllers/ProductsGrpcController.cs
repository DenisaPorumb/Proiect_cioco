using Microsoft.AspNetCore.Mvc;
using ChocolateGrpcService;
using Grpc.Net.Client;
using Proiect_ciocolata.Models;
using System.Threading.Channels;

namespace Proiect_ciocolata.Controllers
{
    public class ProductsGrpcController : Controller
    {
        private readonly GrpcChannel channel;

        public ProductsGrpcController()
        {
            channel = GrpcChannel.ForAddress("https://localhost:7134");
        }

        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var client = new SalesReporter.SalesReporterClient(channel);

            var response = await client.GetStatisticsAsync(new IdRequest { Id = id });

            if (response == null)
            {
                return NotFound();
            }

            return View(response);
        }

    }
}

