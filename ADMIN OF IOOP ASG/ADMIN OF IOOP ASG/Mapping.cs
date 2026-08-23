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
    public partial class Mapping : Form
    {
        public Mapping()
        {
            InitializeComponent();
        }
        private void Mapping_Load(object sender, EventArgs e)
        {
            lblResult.Text = "";

            LoadComboBoxData();
            RefreshGrid();
            ApplyModeUI();
        }

        private void RefreshGrid()
        {
            dgvMenuIngredient.DataSource = MenuIngredient.GetAllMappings();
        }

        private void LoadComboBoxData()
        {
            // load menu
            cmbMenu.DataSource = null;
            cmbMenu.Items.Clear();
            var menuList = MenuItem.GetAllMenuDisplay();
            foreach (var item in menuList)
            {
                cmbMenu.Items.Add(item);
            }
            if (cmbMenu.Items.Count > 0) cmbMenu.SelectedIndex = 0;

            // load ingredient
            cmbIngredient.DataSource = null;
            cmbIngredient.Items.Clear();
            var ingredientList = Ingredient.GetAllIngredientDisplay();
            foreach (var item in ingredientList)
            {
                cmbIngredient.Items.Add(item);
            }
            if (cmbIngredient.Items.Count > 0) cmbIngredient.SelectedIndex = 0;
        }

        private void chkRemoveMode_CheckedChanged(object sender, EventArgs e)
        {
            ApplyModeUI();
        }

        private void ApplyModeUI()
        {
            bool isRemove = cbMode.Checked;

            cmbMenu.Enabled = !isRemove;
            cmbIngredient.Enabled = !isRemove;
            nudUnit.Enabled = !isRemove;

            btnAdd.Enabled = !isRemove;
            btnUpdate.Enabled = !isRemove;
            btnRemove.Enabled = isRemove;

            lblResult.Text = isRemove ? "Remove Mode Active: Enter Menu Ingredient ID to remove." : "";
            lblResult.ForeColor = Color.Blue;
        }

        private string ExtractID(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            string[] parts = text.Split('-');
            return parts[0].Trim();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string miID = txtMenuIngredientId.Text.Trim();
            string selectedMenu = cmbMenu.SelectedItem?.ToString();
            string selectedIngredient = cmbIngredient.SelectedItem?.ToString();
            int unitVal = (int)nudUnit.Value;

            if (string.IsNullOrWhiteSpace(miID) || string.IsNullOrEmpty(selectedMenu) || string.IsNullOrEmpty(selectedIngredient))
            {
                SetResultText("Please complete all required fields!", Color.Red);
                return;
            }

            if (MenuIngredient.IsExists(miID))
            {
                SetResultText("Menu Ingredient ID already exists!", Color.Red);
                return;
            }

            if (unitVal <= 0)
            {
                SetResultText("Ingredient Required must be greater than 0 gram!", Color.Red);
                return;
            }

            string menuID = ExtractID(selectedMenu);
            string ingredientID = ExtractID(selectedIngredient);

            if (MenuIngredient.IsDuplicateMapping(menuID, ingredientID))
            {
                SetResultText("This Menu already has this Ingredient configured!", Color.Red);
                return;
            }

            MenuIngredient mi = new MenuIngredient(miID, menuID, ingredientID, unitVal);
            if (mi.AddMapping())
            {
                SetResultText("Mapping added successfully!", Color.Green);
                RefreshGrid();
                ClearInputs();
            }
            else
            {
                SetResultText("Failed to add mapping.", Color.Red);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            string miID = txtMenuIngredientId.Text.Trim();

            if (string.IsNullOrWhiteSpace(miID))
            {
                SetResultText("Please enter Menu Ingredient ID to remove!", Color.Red);
                return;
            }

            if (!MenuIngredient.IsExists(miID))
            {
                SetResultText("ID does not exist!", Color.Red);
                return;
            }

            if (MenuIngredient.RemoveMapping(miID))
            {
                SetResultText("Mapping removed successfully!", Color.Green);
                RefreshGrid();
                ClearInputs();
            }
            else
            {
                SetResultText("Failed to remove mapping.", Color.Red);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string miID = txtMenuIngredientId.Text.Trim();
            string selectedMenu = cmbMenu.SelectedItem?.ToString();
            string selectedIngredient = cmbIngredient.SelectedItem?.ToString();
            int unitVal = (int)nudUnit.Value;

            if (string.IsNullOrWhiteSpace(miID))
            {
                SetResultText("Please enter Menu Ingredient ID to update!", Color.Red);
                return;
            }

            if (!MenuIngredient.IsExists(miID))
            {
                SetResultText("Menu Ingredient ID does not exist!", Color.Red);
                return;
            }

            if (unitVal <= 0)
            {
                SetResultText("Ingredient Required must be greater than 0 gram!", Color.Red);
                return;
            }

            string menuID = ExtractID(selectedMenu);
            string ingredientID = ExtractID(selectedIngredient);

            MenuIngredient mi = new MenuIngredient(miID, menuID, ingredientID, unitVal);
            if (mi.UpdateMapping())
            {
                SetResultText("Mapping updated successfully!", Color.Green);
                RefreshGrid();
                ClearInputs();
            }
            else
            {
                SetResultText("Failed to update mapping.", Color.Red);
            }
        }
        // DataGridView auto show
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMenuIngredient.Rows[e.RowIndex];
                txtMenuIngredientId.Text = row.Cells["MenuIngredientID"].Value?.ToString();

                string menuID = row.Cells["MenuID"].Value?.ToString();
                string ingredientID = row.Cells["IngredientID"].Value?.ToString();

                SelectComboByPrefix(cmbMenu, menuID);
                SelectComboByPrefix(cmbIngredient, ingredientID);

                // connect Unit with database
                if (row.Cells["Unit"].Value != null)
                {
                    nudUnit.Value = Convert.ToDecimal(row.Cells["Unit"].Value);
                }
            }
        }

        private void SelectComboByPrefix(ComboBox cb, string prefix)
        {
            for (int i = 0; i < cb.Items.Count; i++)
            {
                if (cb.Items[i].ToString().StartsWith(prefix))
                {
                    cb.SelectedIndex = i;
                    break;
                }
            }
        }

        private void SetResultText(string msg, Color color)
        {
            lblResult.Text = msg;
            lblResult.ForeColor = color;
        }

        private void ClearInputs()
        {
            txtMenuIngredientId.Clear();
            nudUnit.Value = 0;
        }
    }
}