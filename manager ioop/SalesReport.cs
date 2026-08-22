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
    public partial class SalesReport : Form
    {
        public SalesReport()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {


                string monthNumber = "";

                switch (cboMonth.Text)
                {
                    case "JAN": monthNumber = "1"; break;
                    case "FEB": monthNumber = "2"; break;
                    case "MAR": monthNumber = "3"; break;
                    case "APRIL": monthNumber = "4"; break; 
                    case "MAY": monthNumber = "5"; break;
                    case "JUN": monthNumber = "6"; break;
                    case "JULY": monthNumber = "7"; break; 
                    case "AUG": monthNumber = "8"; break;
                    case "SEP": monthNumber = "9"; break;
                    case "OCT": monthNumber = "10"; break;
                    case "NOV": monthNumber = "11"; break;
                    case "DEC": monthNumber = "12"; break;
                    default: monthNumber = ""; break; 
                }

                DataTable dt = manager_ioop.Report.getSalesData(monthNumber, cboYear.Text, cboCategory.Text);


                dgvreport.DataSource = dt;

                decimal totalRevenue = 0;
                foreach (DataRow row in dt.Rows)
                {
                    totalRevenue += Convert.ToDecimal(row["Subtotal"]);
                }

                lblTotal.Text = "RM " + totalRevenue.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    
}
