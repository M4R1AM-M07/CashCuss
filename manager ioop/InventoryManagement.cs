using System;
using System.Collections;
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
    public partial class InventoryManagement : Form
    {
        public InventoryManagement()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int stock = int.Parse(txtStock.Text);
                int min = int.Parse(txtThreshold.Text);

                Ingredient newIng = new Ingredient(txtID.Text, txtName.Text, stock, min);

                MessageBox.Show(newIng.addIngredient());
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for Stock and Min Threshold!");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            
            try
            {
                
                dgvInventory.DataSource = Ingredient.viewAllIngredients();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
          
            try
            {
               
                dgvInventory.DataSource = Ingredient.viewLowStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }  
}
 

