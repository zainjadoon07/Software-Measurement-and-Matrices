using FastSocietyManagementSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace FASTsocieties_Project_SMM
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void Registerbutton_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string role = txtRole.Text;

            if (name == "" || email == "" || password == "")
            {
                MessageBox.Show("Fill all fields");
                return;
            }

            DBHelper db = new DBHelper();

            using (var con = db.GetConnection())
            {
                con.Open();

                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email=@Email";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@Email", email);

                int exist = (int)checkCmd.ExecuteScalar();

                if (exist > 0)
                {
                    MessageBox.Show("Email already exists. Try another one.");
                    return;
                }

                string check = "SELECT COUNT(*) FROM Users WHERE Email=@Email";
                SqlCommand cmdCheck = new SqlCommand(check, con);
                cmdCheck.Parameters.AddWithValue("@Email", email);

                int exists = (int)cmdCheck.ExecuteScalar();

                if (exists > 0)
                {
                    MessageBox.Show("Email already exists");
                    return;
                }

                string insert = "INSERT INTO Users (FullName, Email, Password, UserRole) VALUES (@Name, @Email, @Pass, @Role)";
                SqlCommand cmd = new SqlCommand(insert, con);

                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Pass", password);
                cmd.Parameters.AddWithValue("@Role", role);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Registered Successfully!");
                this.Close();
            }
        }
    }
}
