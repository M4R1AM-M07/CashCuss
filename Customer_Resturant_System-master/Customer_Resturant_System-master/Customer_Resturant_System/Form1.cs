using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Customer_Resturant_System
{
    public partial class PanelCustomerOrder : Form
    {
        private Customer customer;

        public PanelCustomerOrder()
        {
            InitializeComponent();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }


        private void Form1_Load(object sender, EventArgs e)
        {
          
            customer = new Customer()
            {
                CustomerID = "C001",
                CustomerName = "John Smith",
                WalletBalance = 100.00m
            };

            txtCustomerID.Text = customer.CustomerID;
            txtCustomerName.Text = customer.CustomerName;
            txtWalletBalance.Text =
                customer.WalletBalance.ToString("F2");
        }



        private void lblCustomerName_Click(object sender, EventArgs e)
        {

        }

        private void CustomerDashboard_Click(object sender, EventArgs e)
        {

        }

        private void txtTopUpAmount_Customer_Click(object sender, EventArgs e)
        {
           
            }

        private void btnTopUp_Customer_Click(object sender, EventArgs e)
        {
            decimal amount;

            if (decimal.TryParse(TxtTopUpAmountValue_Customer.Text, out amount))
            {
                WalletService walletService = new WalletService();

                walletService.TopUp(customer, amount);

                txtWalletBalance.Text =
                    customer.WalletBalance.ToString("F2");

                MessageBox.Show("Top Up Successful!");
            }
            else
            {
                MessageBox.Show("Please enter a valid amount.");
            }
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Customer_DGV_Menu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            decimal price =
    Convert.ToDecimal(
        Customer_DGV_Menu.CurrentRow.Cells[2].Value);
        }

        private void txtCustomerOrderQuantityValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCustomerMakeOrder_Click(object sender, EventArgs e)
        {
            if (Customer_DGV_Menu.CurrentRow == null)
            {
                MessageBox.Show("Please select a menu item.");
                return;
            }

            int quantity;

            if (!int.TryParse(txtCustomerOrderQuantityValue.Text, out quantity))
            {
                MessageBox.Show("Enter a valid quantity.");
                return;
            }

            decimal price = 15.00m;

            decimal totalCost = price * quantity;

            OrderService orderService = new OrderService();

            bool success =
                orderService.PlaceOrder(customer, totalCost);

            if (success)
            {
                txtWalletBalance.Text =
                    customer.WalletBalance.ToString("F2");

                MessageBox.Show(
                    $"Order placed!\nTotal Cost: RM {totalCost:F2}");
            }
            else
            {
                MessageBox.Show(
                    "Insufficient wallet balance.");
            }
        }

        private void CustomerLogout_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void CustomerAccountUpdate_btn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Profile Updated");
        }

        private void btnViewStatus_Customer_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Order Status: Pending");
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Order Cancelled");
        }
    }
    }

