using FastSocietyManagementSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FASTsocieties_Project_SMM
{
    public partial class SocietiesForm : Form
    {
        Form previous;
        public SocietiesForm(Form previous)
        {
            InitializeComponent();
            this.previous = previous;
        }

        private void SocietiesForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'fAST_SOCIETY_DATABASEDataSet.Societies' table. You can move, or remove it, as needed.
            this.societiesTableAdapter.Fill(this.fAST_SOCIETY_DATABASEDataSet.Societies);

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            
                DBHelper db = new DBHelper();

                string query = "SELECT * FROM Societies";

                dgvSocieties.DataSource = db.ExecuteQuery(query);
            
        }

        private void btnJoin_Click(object sender, EventArgs e)
        {
           
                if (dgvSocieties.CurrentRow == null)
                {
                    MessageBox.Show("Select a society first");
                    return;
                }

                int societyId = Convert.ToInt32(dgvSocieties.CurrentRow.Cells["SocietyID"].Value);
                int userId = Session.UserID;

                DBHelper db = new DBHelper();

                using (var con = db.GetConnection())
                {
                    con.Open();

                    // CHECK IF ALREADY MEMBER
                    string checkQuery = @"SELECT COUNT(*) FROM Memberships 
                              WHERE UserID=@UserID AND SocietyID=@SocietyID";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@UserID", userId);
                    checkCmd.Parameters.AddWithValue("@SocietyID", societyId);

                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        MessageBox.Show("You already applied/joined this society!");
                        return;
                    }

                    // INSERT REQUEST
                    string insert = @"INSERT INTO Memberships (UserID, SocietyID, Status)
                          VALUES (@UserID, @SocietyID, 'Pending')";

                    SqlCommand cmd = new SqlCommand(insert, con);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@SocietyID", societyId);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Membership request sent!");
                }
            

        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            previous.Show();

        }
    }
}
