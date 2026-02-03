using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace PGDCS_Project__Group_I_
{
    public partial class frmstaffdashboard : Form
    {
        private const string connectionstring = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=D:\\PGDCS Project (Group I)\\MobilePhoneSales.mdb;";

        public frmstaffdashboard()
        {
            InitializeComponent();
        }

        private void btnstaff_Click(object sender, EventArgs e)
        {
            using (var connection = new OleDbConnection(connectionstring))
            {
                connection.Open();
                string selectquery = "SELECT * FROM tblstaff";

                using (var adapter = new OleDbDataAdapter(selectquery, connection))
                {
                    var dataset = new DataSet();
                    adapter.Fill(dataset, "tblstaff");

                    dataGridView1.DataSource = dataset.Tables["tblstaff"];

                }
            }     
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
            frmlogin frm = new frmlogin();
            frm.Show();
        }

        private void btnproduct_Click(object sender, EventArgs e)
        {
            frmstaffphonelist frm = new frmstaffphonelist();
            frm.ShowDialog();
        }

        private void btnCross_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
