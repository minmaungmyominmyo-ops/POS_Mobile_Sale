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
    public partial class frmstaffphonelist : Form
    {
        private const string connectionstring = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=D:\\PGDCS Project (Group I)\\MobilePhoneSales.mdb;";

        public frmstaffphonelist()
        {
            InitializeComponent();
            LoadPhoneList();
        }

        private void LoadPhoneList()
        {
            using (var connection = new OleDbConnection(connectionstring))
            {
                connection.Open();
                string selectquery = "SELECT * FROM tblphonelist1";

                using (var adapter = new OleDbDataAdapter(selectquery, connection))
                {
                    var dataset = new DataSet();
                    adapter.Fill(dataset, "tblphonelist1");

                    dataGridView1.DataSource = dataset.Tables["tblphonelist1"];                   
                }
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            frmsearch frm = new frmsearch();
            frm.ShowDialog();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();            
        }

        private void btnCross_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
