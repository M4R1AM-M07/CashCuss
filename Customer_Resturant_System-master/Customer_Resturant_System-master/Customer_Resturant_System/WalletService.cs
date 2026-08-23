namespace Customer_Resturant_System
{
    public class WalletService
    {
        public void TopUp(Customer customer,
                          decimal amount)
        {
            customer.WalletBalance += amount;
        }
    }
}