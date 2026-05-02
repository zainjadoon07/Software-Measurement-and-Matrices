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
    public partial class SocietyHeadCreateSociety : Form
    {
        Form Prev;
        public SocietyHeadCreateSociety(Form prev)
        {
            InitializeComponent();
            Prev = prev;
        }

        private void CreateSociety_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string desc = textBox2.Text.Trim();

            // 🛑 Validation
            if (name == "" || desc == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            DBHelper db = new DBHelper();
            var dt = db.ExecuteQuery(
    $"SELECT * FROM Societies WHERE SocietyName = '{name}'"
);

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Society already exists!");
                return;
            }

            string query = $@"
    INSERT INTO Societies (SocietyName, Description, Status, HeadUserID)
    VALUES ('{name}', '{desc}', 'Pending', {Session.UserID})";

            db.ExecuteNonQuery(query);

            MessageBox.Show("Society created successfully!\nWaiting for admin approval.");

            // 🔄 Clear fields after creation
            textBox1.Text = "";
            textBox2.Text = "";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            CheckStatusHeadSociety sf= new CheckStatusHeadSociety(this);
            sf.Show();
            this.Hide();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            Prev.Show();
        }
    }
}
