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
    public partial class AdminSocietyStatus : Form
    {
        Form Prev;
        public AdminSocietyStatus(Form prev)

        {
            InitializeComponent();
            Prev = prev;
        }

        private void AdminSocietyStatus_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'fAST_SOCIETY_DATABASEDataSet.Societies' table. You can move, or remove it, as needed.
            this.societiesTableAdapter.Fill(this.fAST_SOCIETY_DATABASEDataSet.Societies);

        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (societiesDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Select a society first");
                return;
            }

            int id = Convert.ToInt32(
                societiesDataGridView.CurrentRow.Cells["SocietyID"].Value
            );

            string status = societiesDataGridView.CurrentRow.Cells["Status"].Value.ToString();

            // 🚫 BLOCK if already active
            if (status == "Active")
            {
                MessageBox.Show("This society is already approved!");
                return;
            }

            // 🚫 BLOCK if suspended (optional but better logic)
            if (status == "Suspended")
            {
                MessageBox.Show("Suspended society cannot be approved!");
                return;
            }

            DBHelper db = new DBHelper();

            db.ExecuteNonQuery(
                $"UPDATE Societies SET Status = 'Active' WHERE SocietyID = {id}"
            );

            MessageBox.Show("Society Approved");

            // 🔄 Reload grid
            this.societiesTableAdapter.Fill(this.fAST_SOCIETY_DATABASEDataSet.Societies);
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (societiesDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Select a society first");
                return;
            }

            int id = Convert.ToInt32(
                societiesDataGridView.CurrentRow.Cells["SocietyID"].Value
            );

            string status = societiesDataGridView.CurrentRow.Cells["Status"].Value.ToString();

            // 🚫 BLOCK if already active
            if (status == "Active")
            {
                MessageBox.Show("Active society cannot be rejected!");
                return;
            }

            // 🚫 BLOCK if already suspended (optional logic)
            if (status == "Suspended")
            {
                MessageBox.Show("Already suspended/rejected!");
                return;
            }

            DBHelper db = new DBHelper();

            // 👉 Simple reject = DELETE (clean approach)
            db.ExecuteNonQuery(
                $"DELETE FROM Societies WHERE SocietyID = {id}"
            );

            MessageBox.Show("Society Rejected & Deleted");

            // 🔄 Reload grid
            this.societiesTableAdapter.Fill(this.fAST_SOCIETY_DATABASEDataSet.Societies);
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            Prev.Show();

        }
    }
}
