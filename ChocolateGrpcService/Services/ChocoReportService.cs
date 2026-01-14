using ChocolateGrpcService;
using Grpc.Core;
using Proiect_ciocolata.Data;

namespace ChocolateGrpcService.Services
{
    public class ChocoReportService : SalesReporter.SalesReporterBase
    {
        private readonly Proiect_ciocolataContext _db;

        public ChocoReportService(Proiect_ciocolataContext db)
        {
            _db = db;
        }

        public override Task<ReportResponse> GetStatistics(IdRequest request, ServerCallContext context)
        {
            var sales = _db.Sale.Where(s => s.ProductId == request.Id).ToList();
            var product = _db.Product.Find(request.Id);

            if (product == null) return Task.FromResult(new ReportResponse());

            return Task.FromResult(new ReportResponse
            {
                ProductId = product.Id,
                ProductName = product.Name,
                TotalBoxes = sales.Sum(s => s.BoxesShipped),
                TotalAmount = (double)sales.Sum(s => s.Amount)
            });
        }
    }
}
