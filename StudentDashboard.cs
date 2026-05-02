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
    public partial class StudentDashboard : Form
    {
        int userId;
        string name;
        public StudentDashboard(int uid,string uname)
        {
            InitializeComponent();
            userId = uid;
            name= uname;
        }

        private void btnsociety_Click(object sender, EventArgs e)
        {
            
              SocietiesForm sf = new SocietiesForm(this);
           this.Hide();
            sf.Show();
               
            
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            StudentEventsForm f = new StudentEventsForm(this);
            f.Show();
            this.Hide();

        }

        private void btnMembership_Click(object sender, EventArgs e)
        {
            MyMembershipForm f = new MyMembershipForm(this);
            f.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentTaskForm f = new StudentTaskForm(this);
            f.Show();
            this.Hide();
        }
    }
}
