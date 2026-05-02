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
    public partial class SocietyEventsForm : Form
    {
        Form Prev;
        public SocietyEventsForm(Form prev)
        {
            InitializeComponent();
            Prev = prev;
        }

        private void LoadEvents()
        {
            DBHelper db = new DBHelper();

            dgvEvents.DataSource = db.ExecuteQuery(
                "SELECT EventID, EventName, EventDate, Description FROM Events WHERE SocietyID = " + Session.SocietyID
            );
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {

            LoadEvents();

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
          string name = txtEventName.Text;
                string desc = txtDescription.Text;
                DateTime date = dateTime.Value;

            DBHelper db = new DBHelper();

            var dt = db.ExecuteQuery(
                "SELECT Status FROM Societies WHERE SocietyID = " + Session.SocietyID
            );

            if (dt.Rows.Count == 0 || dt.Rows[0]["Status"].ToString() != "Active")
            {
                MessageBox.Show("Society is not approved yet!");
                return;
            }

            string query = $@"
INSERT INTO Events (SocietyID, EventName, EventDate, Description)
VALUES ({Session.SocietyID}, '{name}', '{date}', '{desc}')";

            db.ExecuteNonQuery(query);

                MessageBox.Show("Event Created");

                LoadEvents();
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
           
                if (dgvEvents.CurrentRow == null)
                {
                    MessageBox.Show("Select an event first");
                    return;
                }

                int id = Convert.ToInt32(dgvEvents.CurrentRow.Cells["EventID"].Value);

                DBHelper db = new DBHelper();

                string query = $"DELETE FROM Events WHERE EventID={id}";
                db.ExecuteNonQuery(query);

                MessageBox.Show("Event Deleted");

                LoadEvents();
            
        }

        private void dgvEvents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            Prev.Show();
        }
    }
}
