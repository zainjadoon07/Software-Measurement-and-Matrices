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
    public partial class MyeventsForm : Form
    {
        Form prev;
        public MyeventsForm(Form prev)
        {
            InitializeComponent();
            this.prev = prev;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            
                DBHelper db = new DBHelper();

                string query = @"
    SELECT 
        E.EventID,
        E.EventName,
        E.EventDate,
        E.Description,
        S.SocietyName
    FROM EventRegistrations R
    JOIN Events E ON R.EventID = E.EventID
    JOIN Societies S ON E.SocietyID = S.SocietyID
    WHERE R.UserID = " + Session.UserID;

                dgvMyEvents.DataSource = db.ExecuteQuery(query);
            
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            prev.Show();
        }
    }
}
