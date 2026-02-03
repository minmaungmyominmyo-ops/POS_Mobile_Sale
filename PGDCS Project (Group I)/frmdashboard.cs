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
    public partial class frmdashboard : Form
    {
        private const string connectionstring = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=D:\\PGDCS Project (Group I)\\MobilePhoneSales.mdb;";
       // string userRole;

        public frmdashboard()
        {           
            InitializeComponent();
           // userRole = role;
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

        private void btnadd_Click(object sender, EventArgs e)
        {            
            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();
        }

        private void btndelears_Click(object sender, EventArgs e)
        {
            using (var connection = new OleDbConnection(connectionstring))
            {
                connection.Open();
                string selectquery = "SELECT * FROM tbldealer";

                using (var adapter = new OleDbDataAdapter(selectquery, connection))
                {
                    var dataset = new DataSet();
                    adapter.Fill(dataset, "tbldealer");

                    dataGridView1.DataSource = dataset.Tables["tbldealer"];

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
            frmphonelist frm = new frmphonelist();
            frm.ShowDialog();
        }

        private void btnCross_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
