namespace Customer_Resturant_System
{
    public class RefundService
    {
        public void Refund(Customer customer, decimal amount)
        {
            customer.WalletBalance += amount;
        }
    }
}