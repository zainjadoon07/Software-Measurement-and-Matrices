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
    public partial class SocietyMembersForm : Form
    {
        Form Prev;
        public SocietyMembersForm(Form prev)
        {
            InitializeComponent();
            this.Prev = prev;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            DBHelper db = new DBHelper();

            string query = @"
SELECT 
    S.SocietyName,
    U.FullName,
    U.Email,
    M.Status
FROM Memberships M
JOIN Users U ON M.UserID = U.UserID
JOIN Societies S ON M.SocietyID = S.SocietyID
WHERE M.SocietyID = " + Session.SocietyID;

            dgvMembers.DataSource = db.ExecuteQuery(query);
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            Prev.Show();
        }
    }
}
