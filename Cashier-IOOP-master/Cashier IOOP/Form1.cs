using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cashier_IOOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblOrderStatus_Click(object sender, EventArgs e)
        {

        }

        private void CashierSystemTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer
            {
                CustomerID = "C001",
                CustomerName = "John Smith",
                EWalletBalance = 100
            };

            Order order = new Order
            {
                OrderID = "O001",
                TotalCost = 25,
                Status = "Pending"
            };

            PaymentService paymentService = new PaymentService();

            bool success = paymentService.ProcessPayment(customer, order);

            if (success)
            {
                lblCustomerNameValue.Text = customer.CustomerName;

                lblWalletBalanceValue.Text =
                    $"RM {customer.EWalletBalance:F2}";

                lblOrderTotalValue.Text =
                    $"RM {order.TotalCost:F2}";

                lblOrderStatusValue.Text =
                    order.Status;

                MessageBox.Show("Payment Successful!");
            }
            else
            {
                MessageBox.Show("Insufficient Balance!");
            }
        }
    }
}
