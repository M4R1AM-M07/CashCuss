using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ADMIN_OF_IOOP_ASG
{
    public partial class MIM : Form
    {
        public MIM()
        {
            InitializeComponent();
        }
        // refresh list box content
        private void RefreshListBoxes()
        {
            lstMenu.DataSource = MenuItem.GetAllMenuDisplay();
            lstIngredients.DataSource = Ingredient.GetAllIngredientDisplay();
        }

        // UI control concept
        private void UpdateUIState()
        {
            lblResult.Text = "";
            bool isRemoveMode = cbMode.Checked;
            bool isIngredientSelected = cbMI.Checked;
            // false = Menu, true = Ingredient

            if (isRemoveMode)
            {
                // Remove Mode on
                cmbCategory.Enabled = false;
                txtMenu.Enabled = false;
                txtIngredient.Enabled = false;

                // According check box to show different design
                txtMenuId.Enabled = !isIngredientSelected;
                txtIngredientId.Enabled = isIngredientSelected;

                btnMenuAdd.Enabled = false;
                btnIngredientAdd.Enabled = false;

                lstMenu.Enabled = !isIngredientSelected;
                btnMenuRemove.Enabled = !isIngredientSelected;

                lstIngredients.Enabled = isIngredientSelected;
                btnIngredientRemove.Enabled = isIngredientSelected;

            }
            else
            {
                // Normal (Add) Mode
                btnMenuRemove.Enabled = false;
                btnIngredientRemove.Enabled = false;

                if (!isIngredientSelected)
                {
                    cmbCategory.Enabled = true;
                    txtMenuId.Enabled = true;
                    txtMenu.Enabled = true;
                    lstMenu.Enabled = true;
                    btnMenuAdd.Enabled = true;

                    txtIngredientId.Enabled = false;
                    txtIngredient.Enabled = false;
                    lstIngredients.Enabled = false;
                    btnIngredientAdd.Enabled = false;

                }
                else
                {
                    txtIngredientId.Enabled = true;
                    txtIngredient.Enabled = true;
                    lstIngredients.Enabled = true;
                    btnIngredientAdd.Enabled = true;

                    cmbCategory.Enabled = false;
                    txtMenuId.Enabled = false;
                    txtMenu.Enabled = false;
                    lstMenu.Enabled = false;
                    btnMenuAdd.Enabled = false;
                }
            }
        }


        //Change mode Menu / Ingredient CheckBox
        private void chkMenuIngredients_CheckedChanged(object sender, EventArgs e)
        {
            UpdateUIState();
        }

        //Change to Remove Mode CheckBox
        private void chkRemoveMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateUIState();
        }
        private void MIM_Load(object sender, EventArgs e)
        {
            lblResult.Text = "";

            RefreshListBoxes();
            UpdateUIState();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string id = txtIngredientId.Text.Trim();
            string name = txtIngredient.Text.Trim();

            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
            {
                lblResult.Text = "Please fill in both Ingredient ID & Name!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            if (Ingredient.IsExists(id))
            {
                lblResult.Text = "Ingredient ID already exists!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            Ingredient newIng = new Ingredient(id, name);
            if (newIng.AddIngredient())
            {
                lblResult.Text = "Ingredient added successfully!";
                lblResult.ForeColor = Color.Green;
                RefreshListBoxes();
                txtIngredientId.Clear();
                txtIngredient.Clear();
            }
            else
            {
                lblResult.Text = "Failed to add ingredient.";
                lblResult.ForeColor = Color.Red;
            }
        }

        private void btnMenuAdd_Click(object sender, EventArgs e)
        {
            string id = txtMenuId.Text.Trim();
            string name = txtMenu.Text.Trim();

            if (cmbCategory.SelectedIndex == -1 || string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
            {
                lblResult.Text = "Please select Category and fill in Dishes ID & Name!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            if (MenuItem.IsExists(id))
            {
                lblResult.Text = "Menu ID already exists!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            MenuItem newMenu = new MenuItem(id, name, cmbCategory.SelectedItem.ToString());
            if (newMenu.AddMenu())
            {
                lblResult.Text = "Menu added successfully!";
                lblResult.ForeColor = Color.Green;
                RefreshListBoxes();
                txtMenuId.Clear();
                txtMenu.Clear();
            }
            else
            {
                lblResult.Text = "Failed to add menu.";
                lblResult.ForeColor = Color.Red;
            }
        }

        private void btnMenuRemove_Click(object sender, EventArgs e)
        {
            string id = txtMenuId.Text.Trim();

            if (string.IsNullOrWhiteSpace(id))
            {
                lblResult.Text = "Please enter a valid Dishes ID to remove!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            if (!MenuItem.IsExists(id))
            {
                lblResult.Text = "Remove Failed: Menu ID does not exist!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            if (MenuItem.IsMenuUsedInMenuIngredient(id))
            {
                lblResult.Text = "Cannot remove! This Menu is currently used in MenuIngredient recipe.";
                lblResult.ForeColor = Color.Red;
                return;
            }

            if (MenuItem.RemoveMenu(id))
            {
                lblResult.Text = "Menu removed successfully!";
                lblResult.ForeColor = Color.Green;
                RefreshListBoxes();
                txtMenuId.Clear();
            }
            else
            {
                lblResult.Text = "Failed to remove menu.";
                lblResult.ForeColor = Color.Red;
            }
        }

        private void btnIngredientRemove_Click(object sender, EventArgs e)
        {
            string id = txtIngredientId.Text.Trim();

            if (string.IsNullOrWhiteSpace(id))
            {
                lblResult.Text = "Please enter a valid Ingredient ID to remove!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            if (!Ingredient.IsExists(id))
            {
                lblResult.Text = "Remove Failed: Ingredient ID does not exist!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            // add validation foreign key
            if (Ingredient.IsIngredientUsedInMenuIngredient(id))
            {
                lblResult.Text = "Cannot remove! This Ingredient is used in MenuIngredient recipe.";
                lblResult.ForeColor = Color.Red;
                return;
            }

            if (Ingredient.RemoveIngredient(id))
            {
                lblResult.Text = "Ingredient removed successfully!";
                lblResult.ForeColor = Color.Green;
                RefreshListBoxes();
                txtIngredientId.Clear();
            }
            else
            {
                lblResult.Text = "Failed to remove ingredient.";
                lblResult.ForeColor = Color.Red;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}