using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace FASTsocieties_Project_SMM
{
    public partial class SocietyHeadDashboard : Form
    {
        int userId; string name;
        public SocietyHeadDashboard(int userId,string name)
        {
            InitializeComponent();
            this.userId = userId;
            this.name = name;
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            this.Hide();
            MembershipApprovalForm sf = new MembershipApprovalForm(this);
            sf.FormClosed += (s, args) => this.Show();
            sf.Show();
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            this.Hide();
            SocietyEventsForm sf = new SocietyEventsForm(this);
            sf.FormClosed += (s, args) => this.Show();
            sf.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SocietyMembersForm f = new SocietyMembersForm(this);
            f.Show();
            this.Hide();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            SocietyHeadCreateSociety sf=new SocietyHeadCreateSociety(this);
            sf.Show();
            this.Hide();
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            SocietyTaskForm sf = new SocietyTaskForm(this);
            sf.Show();
            this.Hide();
        }

        private void btnChecktaskstatus_Click(object sender, EventArgs e)
        {
            HeadTaskStatusForm sf = new HeadTaskStatusForm(this);
            sf.Show();
            this.Hide();
        }
    }
}
