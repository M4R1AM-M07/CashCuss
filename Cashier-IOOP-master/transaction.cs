namespace Cashier_Restaurant_System.Models
{
    public class Transaction
    {
        public string TransactionID { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}