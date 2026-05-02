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
    public partial class SocietyTaskForm : Form
    {
        Form Prev;
        public SocietyTaskForm(Form prev)
        {
            InitializeComponent();
            Prev = prev;
        }


        private void LoadEvents()
        {
            DBHelper db = new DBHelper();

            DataTable dt = db.ExecuteQuery(
                "SELECT EventID, EventName FROM Events WHERE SocietyID = " + Session.SocietyID
            );

            cmbEvents.DataSource = dt;
            cmbEvents.DisplayMember = "EventName";
            cmbEvents.ValueMember = "EventID";

            // 🔥 force load first event students
            if (dt.Rows.Count > 0)
            {
                int firstEventId = Convert.ToInt32(dt.Rows[0]["EventID"]);
                LoadStudents(firstEventId);
            }
        }

        private void LoadStudents(int eventId)
        {
            DBHelper db = new DBHelper();

            DataTable dt = db.ExecuteQuery($@"
        SELECT U.UserID, U.FullName
        FROM EventRegistrations R
        JOIN Users U ON R.UserID = U.UserID
        WHERE R.EventID = {eventId}
    ");

            cmbStudents.DataSource = dt;
            cmbStudents.DisplayMember = "FullName";
            cmbStudents.ValueMember = "UserID";
        }

        private void cmbEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEvents.SelectedValue == null || cmbEvents.SelectedValue is DataRowView)
                return;

            int eventId = Convert.ToInt32(cmbEvents.SelectedValue);
            LoadStudents(eventId);
        }
        private void SocietyTaskForm_Load(object sender, EventArgs e)
        {
            LoadEvents();
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (cmbEvents.SelectedValue == null || cmbStudents.SelectedValue == null)
            {
                MessageBox.Show("Select event and student");
                return;
            }

            int eventId = Convert.ToInt32(cmbEvents.SelectedValue);
            int userId = Convert.ToInt32(cmbStudents.SelectedValue);

            string title = textBox1.Text.Trim();
            string desc = textBox2.Text.Trim();

            if (title == "" || desc == "")
            {
                MessageBox.Show("Fill all fields");
                return;
            }

            DBHelper db = new DBHelper();

            // 🔥 CHECK BEFORE INSERT
            DataTable check = db.ExecuteQuery($@"
SELECT * FROM Tasks 
WHERE EventID = {eventId}
AND AssignedToUserID = {userId}
AND Title = '{title}'
");

            if (check.Rows.Count > 0)
            {
                MessageBox.Show("This task is already assigned to this student for this event.");
                return;
            }

            string query = "INSERT INTO Tasks (SocietyID, EventID, AssignedToUserID, Title, Description) " +
  "VALUES (" + Session.SocietyID + ", " + eventId + ", " + userId + ", '" +
  title.Replace("'", "''") + "', '" + desc.Replace("'", "''") + "')";
            db.ExecuteNonQuery(query);

            MessageBox.Show("Task Assigned Successfully");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            Prev.Show();
        }
    }
}
