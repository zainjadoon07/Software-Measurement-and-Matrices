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
    public partial class MembershipApprovalForm : Form
    {
        Form prev;
        public MembershipApprovalForm(Form prev)
        {
            InitializeComponent();
            this.Load += MembershipApprovalForm_Load;
            this.prev = prev;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void MembershipApprovalForm_Load(object sender, EventArgs e)
        {
            LoadRequests();


        }
        private void LoadRequests()
        {
            DBHelper db = new DBHelper();

            string query = @"
    SELECT 
        M.MembershipID,
        U.FullName,
        S.SocietyName,
        M.Status
    FROM Memberships M
    JOIN Users U ON M.UserID = U.UserID
    JOIN Societies S ON M.SocietyID = S.SocietyID
    WHERE M.Status = 'Pending'";

            dgvRequests.DataSource = db.ExecuteQuery(query);
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            
                if (dgvRequests.CurrentRow == null)
                {
                    MessageBox.Show("Select a request first");
                    return;
                }

                int id = Convert.ToInt32(dgvRequests.CurrentRow.Cells["MembershipID"].Value);

                DBHelper db = new DBHelper();

                string query = $"UPDATE Memberships SET Status='Approved' WHERE MembershipID={id}";
                db.ExecuteNonQuery(query);

                MessageBox.Show("Request Approved");

                LoadRequests();
            
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            
                if (dgvRequests.CurrentRow == null)
                {
                    MessageBox.Show("Select a request first");
                    return;
                }

                int id = Convert.ToInt32(dgvRequests.CurrentRow.Cells["MembershipID"].Value);

                DBHelper db = new DBHelper();

                string query = $"UPDATE Memberships SET Status='Rejected' WHERE MembershipID={id}";
                db.ExecuteNonQuery(query);

                MessageBox.Show("Request Rejected");

                LoadRequests();
            
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            prev.Show();
        }
    }
}
