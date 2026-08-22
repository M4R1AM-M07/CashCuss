using System;
using System.Data;
using System.Windows.Forms;

namespace assignment_chef
{
    public partial class ChefMainForm : Form
    {
        private readonly string connStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FlavorCraveManagementSystem;Integrated Security=True";

        public ChefMainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Chef chef = new Chef(connStr);
            DataTable dt = chef.GetAllPendingOrders();
            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string selectedOrderId = dataGridView1.Rows[e.RowIndex].Cells["OrderID"].Value.ToString();

            OrderDetailForm form2 = new OrderDetailForm(selectedOrderId, connStr);
            form2.ShowDialog(this);


            button1_Click(sender, e);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            Chef chef = new Chef(connStr);
            DataTable dt = chef.GetAllIngredientInventory();

            Form tempInv = new Form();
            DataGridView dgv = new DataGridView();
            dgv.Dock = DockStyle.Fill;
            dgv.DataSource = dt;
            tempInv.Controls.Add(dgv);
            tempInv.Size = new System.Drawing.Size(650, 400);
            tempInv.ShowDialog(this);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
