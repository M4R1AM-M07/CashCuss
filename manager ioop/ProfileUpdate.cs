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
    public partial class ProfileUpdate : Form
    {
        public ProfileUpdate()
        {
            InitializeComponent();
        }

        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrEmpty(txtNewPassword.Text) || string.IsNullOrEmpty(txtConfirmPassword.Text))
                {
                    MessageBox.Show("Please enter and confirm your new password!");
                    return; 
                }

                if (txtNewPassword.Text == txtConfirmPassword.Text)
                {
                    
                    manager_ioop.Profile p = new manager_ioop.Profile(txtUserID.Text, txtNewPassword.Text);

                   
                    MessageBox.Show(p.updatePassword());

                   
                    txtNewPassword.Clear();
                    txtConfirmPassword.Clear();
                }
                else
                {
                    
                    MessageBox.Show("Passwords do not match. Please try again.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
    
}
