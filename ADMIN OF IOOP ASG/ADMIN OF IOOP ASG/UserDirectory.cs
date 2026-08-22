using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ADMIN_OF_IOOP_ASG
{
    public partial class UserDirectory : Form
    {
        // normal mode  = not remove mode
        private bool isRemoveMode = false;

        public UserDirectory()
        {
            InitializeComponent();
        }

        private void UserDirectory_Load(object sender, EventArgs e)
        {

            txtPassword.PasswordChar = '*';
            lblPassword.Text = "";
            lblResult.Text = "";

            // initial mode
            ApplyModeUI();

            RefreshGrid();
        }

        // control ui
        private void ApplyModeUI()
        {
            if (isRemoveMode)
            {
                // Remove mode
                // show regarding item
                txtId.Enabled = true;
                btnRemove.Enabled = true;
                dataGridView1.Enabled = true;

                // hide regarding item
                txtUser.Enabled = false;
                txtPassword.Enabled = false;
                cmbRole.Enabled = false;
                cbVisible.Enabled = false;
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;



                // changing different word hints
                btnMode.Text = "Switch to Normal Mode";
                lblResult.Text = "Mode: Remove User (Only User ID required)";
                lblResult.ForeColor = Color.Blue;
            }
            else
            {
                // normal mode
                // show the normal version
                txtId.Enabled = true;
                txtUser.Enabled = true;
                txtPassword.Enabled = true;
                cmbRole.Enabled = true;
                cbVisible.Enabled = true;
                btnAdd.Enabled = true;
                btnUpdate.Enabled = true;
                dataGridView1.Enabled = true;

                // hide remove button
                btnRemove.Enabled = false;


                // Changing mode txt
                btnMode.Text = "Switch to Remove Mode";
                lblResult.Text = "";
            }
        }

        private void RefreshGrid()
        {
            dataGridView1.DataSource = User.GetAllUsers();
        }


        private void chkVisible_CheckedChanged(object sender, EventArgs e)
        {
            if (cbVisible.Checked)
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }

        private bool ValidatePassword()
        {
            if (txtPassword.Text.Length > 10)
            {
                lblPassword.Text = "Invalid (Max 10 characters)";
                lblPassword.ForeColor = Color.Red;
                return false;
            }
            else
            {
                lblPassword.Text = "";
                return true;
            }
        }

        private bool ValidateInputs()
        {
            if (cmbRole.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtId.Text) ||
                string.IsNullOrWhiteSpace(txtUser.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblResult.Text = "Please fill in all fields!";
                lblResult.ForeColor = Color.Red;
                return false;
            }

            if (!ValidatePassword())
            {
                lblResult.Text = "Password exceeds 10 characters!";
                lblResult.ForeColor = Color.Red;
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string id = txtId.Text.Trim();

            if (User.IsUserIDExists(id))
            {
                lblResult.Text = "User ID already exists!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            User newUser = new User(id, txtUser.Text.Trim(), txtPassword.Text.Trim(), cmbRole.SelectedItem.ToString());

            if (newUser.AddUser())
            {
                lblResult.Text = "User added successfully!";
                lblResult.ForeColor = Color.Green;
                RefreshGrid();
            }
            else
            {
                lblResult.Text = "Failed to add user.";
                lblResult.ForeColor = Color.Red;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string id = txtId.Text.Trim();

            if (!User.IsUserIDExists(id))
            {
                lblResult.Text = "User ID does not exist!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            User userToUpdate = new User(id, txtUser.Text.Trim(), txtPassword.Text.Trim(), cmbRole.SelectedItem.ToString());

            if (userToUpdate.UpdateUser())
            {
                lblResult.Text = "User updated successfully!";
                lblResult.ForeColor = Color.Green;
                RefreshGrid();
            }
            else
            {
                lblResult.Text = "Failed to update.";
                lblResult.ForeColor = Color.Red;
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();

            if (string.IsNullOrWhiteSpace(id))
            {
                lblResult.Text = "Please enter a valid User ID to remove!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            if (!User.IsUserIDExists(id))
            {
                lblResult.Text = "User ID does not exist!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            if (User.RemoveUser(id))
            {
                lblResult.Text = "User removed successfully!";
                lblResult.ForeColor = Color.Green;
                RefreshGrid();
            }
            else
            {
                lblResult.Text = "Failed to remove user";
                lblResult.ForeColor = Color.Red;
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            ValidatePassword();
        }

        private void btnMode_Click_1(object sender, EventArgs e)
        {
            isRemoveMode = !isRemoveMode; // changging mode
            ApplyModeUI();
        }
    }
}