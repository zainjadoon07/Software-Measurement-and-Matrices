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
    public partial class AdminReportForm : Form
    {
        Form Prev;
        public AdminReportForm(Form Prev)
        {
            this.Prev = Prev;
            InitializeComponent();
        }
        private void AdminReportsForm_Load(object sender, EventArgs e)
        {
            LoadStats();
            LoadSocieties();
            LoadEvents();
        }
        private void LoadStats()
        {
            DBHelper db = new DBHelper();

            // 📊 Students
            DataTable students = db.ExecuteQuery(
                "SELECT COUNT(*) AS Total FROM Users WHERE UserRole = 'Student'"
            );
            lblStudents.Text = "Students: " + students.Rows[0]["Total"];

            // 📊 Societies
            DataTable societies = db.ExecuteQuery(
                "SELECT COUNT(*) AS Total FROM Societies"
            );
            lblSocieties.Text = "Societies: " + societies.Rows[0]["Total"];

            // 📊 Events
            DataTable events = db.ExecuteQuery(
                "SELECT COUNT(*) AS Total FROM Events"
            );
            lblEvents.Text = "Events: " + events.Rows[0]["Total"];

            // 📊 Tasks
            DataTable tasks = db.ExecuteQuery(
                "SELECT COUNT(*) AS Total FROM Tasks"
            );
            lblTasks.Text = "Tasks: " + tasks.Rows[0]["Total"];
        }

        private void LoadSocieties()
        {
            DBHelper db = new DBHelper();

            dgvSocieties.DataSource = db.ExecuteQuery(@"
        SELECT SocietyID, SocietyName, Status
        FROM Societies
    ");
        }

        private void LoadEvents()
        {
            DBHelper db = new DBHelper();

            dgvEvents.DataSource = db.ExecuteQuery(@"
        SELECT E.EventID, E.EventName, S.SocietyName, E.EventDate
        FROM Events E
        INNER JOIN Societies S ON E.SocietyID = S.SocietyID
    ");
        }

        private void dgvSocieties_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadStats();
            LoadSocieties();
            LoadEvents();
        
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            Prev.Show();
        }
    }
}
