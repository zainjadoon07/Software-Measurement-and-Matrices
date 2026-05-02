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
    public partial class StudentTaskForm : Form
    {
        Form prev;
        public StudentTaskForm(Form prev)
        {
            InitializeComponent();
            this.prev = prev;
        }

        private void dgvTasks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnMark_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow == null)
            {
                MessageBox.Show("Select a task first");
                return;
            }

            int taskId = Convert.ToInt32(dgvTasks.CurrentRow.Cells["TaskID"].Value);

            string status = dgvTasks.CurrentRow.Cells["Status"].Value.ToString();

            if (status == "Completed")
            {
                MessageBox.Show("Task already completed");
                return;
            }

            DBHelper db = new DBHelper();

            db.ExecuteNonQuery(
                "UPDATE Tasks SET Status = 'Completed' WHERE TaskID = " + taskId
            );

            MessageBox.Show("Task marked as completed");

            LoadTasks();
        }

        private void LoadTasks()
        {
            DBHelper db = new DBHelper();

            DataTable dt = db.ExecuteQuery($@"
        SELECT 
            T.TaskID,
            T.Title,
            T.Description,
            T.Status,
            E.EventName,
            S.SocietyName
        FROM Tasks T
        INNER JOIN Events E ON T.EventID = E.EventID
        INNER JOIN Societies S ON T.SocietyID = S.SocietyID
        WHERE T.AssignedToUserID = {Session.UserID}
    ");

            dgvTasks.DataSource = dt;
        }

        private void StudentTaskForm_Load(object sender, EventArgs e)
        {
            LoadTasks();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadTasks();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            prev.Show();
        }
    }
}
