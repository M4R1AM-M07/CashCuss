using System;
using System.Data;
using System.Windows.Forms;

namespace Flavor_Crave_System___Chef_Dashboard
{
    public partial class ChefDashboard : Form
    {
        public string LoginChefUserID { get; set; }

        public ChefDashboard()
        {
            InitializeComponent();
        }

        private void ChefDashboard_Load(object sender, EventArgs e)
        {
            cboUpdateStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUpdateStatus.Items.Clear();
            cboUpdateStatus.Items.Add("In Progress");
            cboUpdateStatus.Items.Add("Completed");

            RefreshOrderDataGrid();
        }

        private void RefreshOrderDataGrid()
        {
            string sql = @"
SELECT o.OrderID, m.DishName, od.Quantity, o.OrderStatus
FROM Orders o
INNER JOIN OrderDetails od ON o.OrderID = od.OrderID
INNER JOIN Menu m ON od.MenuID = m.MenuID
WHERE o.OrderStatus IN ('Pending','In Progress')
";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql);

            dgvIncomingOrders.DataSource = dt;
        }

        private void btnRefreshOrders_Click(object sender, EventArgs e)
        {
            RefreshOrderDataGrid();
        }

        private void dgvIncomingOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvIncomingOrders.Rows[e.RowIndex];
            txtSelectedOrderID.Text = row.Cells["OrderID"].Value.ToString();
        }

        private void btnConfirmUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSelectedOrderID.Text))
            {
                MessageBox.Show("Please select an order first");
                return;
            }
            if (cboUpdateStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select new status");
                return;
            }

            string targetOrderId = txtSelectedOrderID.Text;
            string newStatus = cboUpdateStatus.SelectedItem.ToString();

            bool ok = DatabaseHelper.UpdateOrderAndDeductStock(targetOrderId, newStatus);
            if (ok)
            {
                MessageBox.Show("Update successful");
                RefreshOrderDataGrid();
                txtSelectedOrderID.Clear();
                cboUpdateStatus.SelectedIndex = -1;
            }
            else
            {
                MessageBox.Show("Operation failed, changes rolled back");
            }
        }

        private void btnCheckInventory_Click(object sender, EventArgs e)
        {
            InventoryCheck frmInv = new InventoryCheck();
            frmInv.ShowDialog();
        }

        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            UpdateProfileForm frmProfile = new UpdateProfileForm();
            frmProfile.CurrentUserID = this.LoginChefUserID;
            frmProfile.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
