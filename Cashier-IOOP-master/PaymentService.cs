using Cashier_Restaurant_System.Models;

namespace Cashier_Restaurant_System.Services
{
    public class PaymentService
    {
        public bool ProcessPayment(Customer customer, Order order)
        {
            if (customer.EWalletBalance >= order.TotalCost)
            {
                customer.EWalletBalance -= order.TotalCost;
                order.Status = "Paid";

                return true;
            }

            return false;
        }
    }
}