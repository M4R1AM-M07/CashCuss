namespace Cashier_Restaurant_System.Models;

public record Customer(string CustomerID, string CustomerName)
{
    private global::System.Decimal eWalletBalance;

    public decimal EWalletBalance { get => eWalletBalance; set => eWalletBalance = value; }
}