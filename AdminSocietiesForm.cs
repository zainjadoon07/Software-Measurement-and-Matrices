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
    public partial class AdminSocietiesForm : Form
    {

        Form Prev;
        public AdminSocietiesForm  (Form prev)
        {
            InitializeComponent();
            Prev = prev;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            DBHelper db = new DBHelper();

            dgvSocieties.DataSource = db.ExecuteQuery(
                "SELECT SocietyID, SocietyName, Description, Status FROM Societies"
            );
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSocieties.CurrentRow == null)
            {
                MessageBox.Show("Select a society");
                return;
            }

            int id = Convert.ToInt32(dgvSocieties.CurrentRow.Cells["SocietyID"].Value);

            DBHelper db = new DBHelper();

            try
            {
                // 1️⃣ Delete EventRegistrations first
                db.ExecuteNonQuery($@"
        DELETE FROM EventRegistrations 
        WHERE EventID IN (
            SELECT EventID FROM Events WHERE SocietyID = {id}
        )");

                // 2️⃣ Delete Events
                db.ExecuteNonQuery($"DELETE FROM Events WHERE SocietyID = {id}");

                // 3️⃣ Delete Memberships
                db.ExecuteNonQuery($"DELETE FROM Memberships WHERE SocietyID = {id}");

                // 4️⃣ Delete Society
                db.ExecuteNonQuery($"DELETE FROM Societies WHERE SocietyID = {id}");

                MessageBox.Show("Society Deleted Successfully");

                btnLoad_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnSuspend_Click(object sender, EventArgs e)
        {
            if (dgvSocieties.CurrentRow == null)
            {
                MessageBox.Show("Select a society");
                return;
            }

            int id = Convert.ToInt32(dgvSocieties.CurrentRow.Cells["SocietyID"].Value);

            DBHelper db = new DBHelper();

            string query = $"UPDATE Societies SET Status='Suspended' WHERE SocietyID = {id}";
            db.ExecuteNonQuery(query);

            MessageBox.Show("Society Suspended");

            btnLoad_Click(null, null);
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            AdminSocietyStatus adminSocietyStatus = new AdminSocietyStatus(this);
            adminSocietyStatus.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            Prev.Show();
        }
    }
}
