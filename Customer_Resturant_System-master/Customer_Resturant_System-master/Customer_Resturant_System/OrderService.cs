namespace Customer_Resturant_System
{
    public class OrderService
    {
        public bool PlaceOrder(Customer customer,
                               decimal totalCost)
        {
            if (customer.WalletBalance >= totalCost)
            {
                customer.WalletBalance -= totalCost;
                return true;
            }

            return false;
        }
    }
}