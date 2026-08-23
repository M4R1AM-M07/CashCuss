namespace Cashier_Restaurant_System.Models
{
    public class Order
    {
        public string OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalCost { get; set; }
        public string Status { get; set; }
    }
}