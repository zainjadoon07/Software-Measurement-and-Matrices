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
    public partial class StudentEventsForm : Form
    {

        Form previous;
        public StudentEventsForm(Form prev)
        {
            InitializeComponent();
            previous = prev;
        }

        private void StudentEventsForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'fAST_SOCIETY_DATABASEDataSet1.Events' table. You can move, or remove it, as needed.
            this.eventsTableAdapter.Fill(this.fAST_SOCIETY_DATABASEDataSet1.Events);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
                if (dgvEvents.CurrentRow == null)
                {
                    MessageBox.Show("Select an event");
                    return;
                }

                int eventId = Convert.ToInt32(dgvEvents.CurrentRow.Cells["EventID"].Value);

                DBHelper db = new DBHelper();

                using (var con = db.GetConnection())
                {
                    con.Open();

                    // prevent duplicate
                    string check = @"SELECT COUNT(*) FROM EventRegistrations 
                         WHERE UserID=@U AND EventID=@E";

                    SqlCommand c = new SqlCommand(check, con);
                    c.Parameters.AddWithValue("@U", Session.UserID);
                    c.Parameters.AddWithValue("@E", eventId);

                    int exists = (int)c.ExecuteScalar();

                    if (exists > 0)
                    {
                        MessageBox.Show("Already registered");
                        return;
                    }

                    // insert
                    string insert = @"INSERT INTO EventRegistrations (UserID, EventID)
                          VALUES (@U, @E)";

                    SqlCommand cmd = new SqlCommand(insert, con);
                    cmd.Parameters.AddWithValue("@U", Session.UserID);
                    cmd.Parameters.AddWithValue("@E", eventId);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registered successfully");
                
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            MyeventsForm f = new MyeventsForm(this);
            f.Show();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            previous.Show();
        }
    }
}
