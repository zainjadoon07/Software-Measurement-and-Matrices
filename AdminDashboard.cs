using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace FASTsocieties_Project_SMM
{
    public partial class AdminDashboard : Form
    {
        int userId;
        string name;
        public AdminDashboard(int uid,string uname)
        {
            InitializeComponent();
            userId = uid;
            name = uname;
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnManage_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminSocietiesForm f = new AdminSocietiesForm(this);
            f.Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            AdminReportForm f = new AdminReportForm(this);
            f.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
