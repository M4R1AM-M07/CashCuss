using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace manager_ioop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnManageInventory_Click(object sender, EventArgs e)
        {
            InventoryManagement invForm = new InventoryManagement();

            invForm.ShowDialog();
        }

        private void btnViewSalesReport_Click(object sender, EventArgs e)
        {
            SalesReport salesForm = new SalesReport();
            salesForm.ShowDialog();
        }

        private void btnManageMenuDetails_Click(object sender, EventArgs e)
        {
            MenuDetail menuForm = new MenuDetail();
            menuForm.ShowDialog();
        }

        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            ProfileUpdate profileForm = new ProfileUpdate();
            profileForm.ShowDialog();
        }
    }
}
