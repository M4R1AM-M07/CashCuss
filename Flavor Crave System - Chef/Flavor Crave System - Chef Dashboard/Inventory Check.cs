using System;
using System.Data;
using System.Windows.Forms;

namespace Flavor_Crave_System___Chef_Dashboard
{
    public partial class InventoryCheck : Form
    {
        public InventoryCheck()
        {
            InitializeComponent();
        }

        private void InventoryCheck_Load(object sender, EventArgs e)
        {
            LoadInventoryData();
        }

        private void LoadInventoryData()
        {
            string sql = "SELECT IngredientID,IngredientName,CurrentStockQuantity,MinStockLevel FROM Ingredient";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql);
            dgvInventory.DataSource = dt;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
