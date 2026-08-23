namespace Customer_Resturant_System
{
    public class Order
    {
        public string OrderID { get; set; }
        public string CustomerID { get; set; }
        public decimal TotalCost { get; set; }
        public string Status { get; set; }
    }
}