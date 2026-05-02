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
    public partial class CheckStatusHeadSociety : Form
    {
        Form Prev;
        public CheckStatusHeadSociety(Form Prev)
        {
            InitializeComponent();
            this.Prev = Prev;
        }

        private void CheckStatusHeadSociety_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'fAST_SOCIETY_DATABASEDataSet.Societies' table. You can move, or remove it, as needed.
            this.societiesTableAdapter.Fill(this.fAST_SOCIETY_DATABASEDataSet.Societies);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
            Prev.Show();
        }
    }
}
