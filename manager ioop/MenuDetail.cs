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
    public partial class MenuDetail : Form
    {
        public MenuDetail()
        {
            InitializeComponent();
        }

        private void btnUpdateMenu_Click(object sender, EventArgs e)
        {
           
            try
            {
               
                decimal price = decimal.Parse(txtPrice.Text);


                int avail = 0;
                if (cboStatus.Text == "Available")
                {
                    avail = 1;
                }
                else
                {
                    avail = 0;
                }


                Menu m = new Menu(txtMenuID.Text, price, avail);

                
                MessageBox.Show(m.updateMenu());


                dgvMenu.DataSource = manager_ioop.Menu.viewMenu();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for Price and Status!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnAddMenu_Click(object sender, EventArgs e)
        {
         
            try
            {
                decimal price = decimal.Parse(txtPrice.Text);
                
                int avail = 0;
                if (cboStatus.Text == "Available")
                {
                    avail = 1;
                }
                else
                {
                    avail = 0;
                }


                string msg = manager_ioop.Menu.addMenu(txtMenuID.Text, txtItem.Text, cboMenuCategory.Text, price, avail);
                MessageBox.Show(msg);

                
                dgvMenu.DataSource = manager_ioop.Menu.viewMenu();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for Price!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRemoveMenu_Click(object sender, EventArgs e)
        {
            
            try
            {
                
                string msg = manager_ioop.Menu.removeMenu(txtMenuID.Text);
                MessageBox.Show(msg);

                
                dgvMenu.DataSource = manager_ioop.Menu.viewMenu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
    
    
}

