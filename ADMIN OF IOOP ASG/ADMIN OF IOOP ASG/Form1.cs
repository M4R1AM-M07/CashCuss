using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ADMIN_OF_IOOP_ASG
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnUpdateOwn_Click(object sender, EventArgs e)
        {
            OwnProfile form = new OwnProfile();
            form.ShowDialog();
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            UserDirectory form = new UserDirectory();
            form.ShowDialog();
        }

        private void btnMapping_Click(object sender, EventArgs e)
        {
            Mapping form = new Mapping();
            form.ShowDialog();
        }

        private void btnManagement_Click(object sender, EventArgs e)
        {
            MIM form = new MIM();
            form.ShowDialog();
        }
    }
}
