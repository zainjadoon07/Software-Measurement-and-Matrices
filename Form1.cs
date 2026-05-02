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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LoadSocietyForHead(int userId)
        {
            
                DBHelper db = new DBHelper();

                DataTable dt = db.ExecuteQuery(
                    "SELECT TOP 1 SocietyID FROM Societies"
                );

                if (dt.Rows.Count > 0)
                {
                    Session.SocietyID = Convert.ToInt32(dt.Rows[0]["SocietyID"]);
                }
            
        }
        private void OpenDashboard(int userId, string role, string name)
        {
            this.Hide();

            if (role == "Admin")
            {
                AdminDashboard ad = new AdminDashboard(userId, name);
                ad.Show();
            }
            else if (role == "Student")
            {
                StudentDashboard sd = new StudentDashboard(userId, name);
                sd.Show();
            }
            else if (role == "SocietyHead")
            {
                    LoadSocietyForHead(userId);

                    SocietyHeadDashboard sh = new SocietyHeadDashboard(userId, name);
                    this.Hide();

                    sh.FormClosed += (s, args) => this.Show();
                    sh.Show();
                




            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (email == "" || password == "")
            {
                MessageBox.Show("Please enter email and password");
                return;
            }

            DBHelper db = new DBHelper();

            using (var con = db.GetConnection())
            {
                con.Open();

                string query = "SELECT * FROM Users WHERE Email=@Email AND Password=@Password";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int userId = Convert.ToInt32(reader["UserID"]);
                    string role = reader["UserRole"].ToString();
                    string name = reader["FullName"].ToString();

                    MessageBox.Show("Login Successful");
                    Session.UserID = userId;
                    Session.Role = role;
                    Session.Name = name;

                    // ROUTING LOGIC
                    OpenDashboard(userId, role, name);
                }
                else
                {
                    MessageBox.Show("Invalid credentials");
                }


            }

            
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();

            RegisterForm reg = new RegisterForm();
            reg.FormClosed += (s, args) => this.Show();
            reg.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            SocietiesForm sf = new SocietiesForm(this);
            sf.FormClosed += (s, args) => this.Show();
            sf.Show();
        }

        
    }
}
