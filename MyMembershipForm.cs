using FastSocietyManagementSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FASTsocieties_Project_SMM
{
    public partial class MyMembershipForm : Form
    {
        Form prev;
        public MyMembershipForm(Form prev)
        {
            InitializeComponent();
            this.prev = prev;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            
                            DBHelper db = new DBHelper();

                            string query = @"
                SELECT 
                    S.SocietyName,
                    M.Status
                FROM Memberships M
                JOIN Societies S ON M.SocietyID = S.SocietyID
                WHERE M.UserID = " + Session.UserID;

                dgvMemberships.DataSource = db.ExecuteQuery(query);
            
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();

            prev.Show();
        }
    }
}
