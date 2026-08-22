using System;
using System.Data;
using System.Windows.Forms;

namespace assignment_chef
{
    public partial class OrderDetailForm : Form
    {
        private readonly string _connStr;
        private string currentOrderId;

        public OrderDetailForm()
        {
            InitializeComponent();
        }

        public OrderDetailForm(string orderId, string connectionString)
        {
            InitializeComponent();
            currentOrderId = orderId;
            _connStr = connectionString;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadOrderDishes();
        }

        private void LoadOrderDishes()
        {
            Chef chef = new Chef(_connStr);
            DataTable dt = chef.GetOrderDishes(currentOrderId);
            dataGridView1.DataSource = dt;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            Chef chef = new Chef(_connStr);
            chef.UpdateOrderStatus(currentOrderId, "Completed");
            chef.DeductIngredientStock(currentOrderId);

            MessageBox.Show("Complete");
            this.Close();
        }
    }
}
