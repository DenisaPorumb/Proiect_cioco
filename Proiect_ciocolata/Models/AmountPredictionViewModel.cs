namespace Proiect_ciocolata.Models
{
    public class AmountPredictionViewModel
    {
        public string sales_Person { get; set; }
        public string country { get; set; }
        public string product { get; set; }
        public float boxes_Shipped { get; set; }

        public float Score { get; set; }
    }
}
