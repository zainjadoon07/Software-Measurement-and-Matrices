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
    public partial class HeadTaskStatusForm : Form
    {
        Form Prev;
        public HeadTaskStatusForm(Form prev)
        {
            InitializeComponent();
            Prev = prev;
        }

        private void HeadTaskStatusForm_Load(object sender, EventArgs e)
        {
            LoadTaskStatus();
        }
        private void LoadTaskStatus()
        {
            DBHelper db = new DBHelper();

            DataTable dt = db.ExecuteQuery($@"
        SELECT 
            T.TaskID,
            T.Title,
            T.Description,
            T.Status,
            U.FullName AS AssignedTo,
            E.EventName
        FROM Tasks T
        INNER JOIN Users U ON T.AssignedToUserID = U.UserID
        INNER JOIN Events E ON T.EventID = E.EventID
        WHERE T.SocietyID = {Session.SocietyID}
    ");

            dgvTaskStatus.DataSource = dt;
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadTaskStatus();
        }

        private void dgvTaskStatus_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            Prev.Show();
        }
    }
}
