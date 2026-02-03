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
    public partial class frmsearch : Form
    {
        private const string connectionstring = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=D:\\PGDCS Project (Group I)\\MobilePhoneSales.mdb;";

        public frmsearch()
        {
            InitializeComponent();
            LoadBrandName();
            LoadModel();
        }

        private void LoadBrandName()
        {
            using (var connection = new OleDbConnection(connectionstring))
            {
                connection.Open();
                string selectquery = "SELECT DISTINCT Brand_Name FROM tblphonelist1";

                using (var command = new OleDbCommand(selectquery, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string brandname = reader["Brand_Name"].ToString();
                            cbobrand.Items.Add(brandname);
                        }
                    }
                }
            }
        }

        private void LoadModel()
        {
            using (var connection = new OleDbConnection(connectionstring))
            {
                connection.Open();
                string selectquery = "SELECT DISTINCT Product_Model FROM tblphonelist1";

                using (var command = new OleDbCommand(selectquery, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string pmodel = reader["Product_Model"].ToString();                            
                            cbomodel.Items.Add(pmodel);
                        }
                    }
                }
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            string selectedbrandname = cbobrand.SelectedItem as string;      
            
            if (!string.IsNullOrEmpty(selectedbrandname))
            {
                using (var connection = new OleDbConnection(connectionstring))
                {
                    connection.Open();

                    string selectQuery = "SELECT * FROM tblphonelist1 WHERE Brand_Name=@Brand_Name";

                    using (var adapter = new OleDbDataAdapter(selectQuery, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@Brand_Name", selectedbrandname);                        

                        var dataset = new DataSet();
                        adapter.Fill(dataset, "tblphonelist1");

                        dataGridView1.DataSource = dataset.Tables["tblphonelist1"];
                    }
                }
            }
            else
            {
                MessageBox.Show("Please Select Brand Name", "Search Brand Name", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnsearchall_Click(object sender, EventArgs e)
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
                    //dataGridView1.Sort(dataGridView1.Columns["ID"], ListSortDirection.Ascending);

                }
            }     
        }

        private void btnsearchmodel_Click(object sender, EventArgs e)
        {            
            string selectedmodel = cbomodel.SelectedItem as string;

            if (!string.IsNullOrEmpty(selectedmodel))
            {
                using (var connection = new OleDbConnection(connectionstring))
                {
                    connection.Open();

                    string selectQuery = "SELECT * FROM tblphonelist1 WHERE Product_Model=@Product_Model";

                    using (var adapter = new OleDbDataAdapter(selectQuery, connection))
                    {                        
                        adapter.SelectCommand.Parameters.AddWithValue("@Product_Model", selectedmodel);

                        var dataset = new DataSet();
                        adapter.Fill(dataset, "tblphonelist1");

                        dataGridView1.DataSource = dataset.Tables["tblphonelist1"];
                    }
                }
            }
            else
            {
                MessageBox.Show("Please Select Product Model", "Search Model", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnsbm_Click(object sender, EventArgs e)
        {
            string selectedbrandname = cbobrand.SelectedItem as string;
            string selectedmodel = cbomodel.SelectedItem as string;

            if (!string.IsNullOrEmpty(selectedbrandname))
            {
                using (var connection = new OleDbConnection(connectionstring))
                {
                    connection.Open();

                    string selectQuery = "SELECT * FROM tblphonelist1 WHERE Brand_Name=@Brand_Name AND Product_Model=@Product_Model";

                    using (var adapter = new OleDbDataAdapter(selectQuery, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@Brand_Name", selectedbrandname);
                        adapter.SelectCommand.Parameters.AddWithValue("@Product_Model", selectedmodel);

                        var dataset = new DataSet();
                        adapter.Fill(dataset, "tblphonelist1");

                        dataGridView1.DataSource = dataset.Tables["tblphonelist1"];
                    }
                }
            }
            else
            {
                MessageBox.Show("Please Select Brand Name", "Search Brand Name", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void frmsearch_Load(object sender, EventArgs e)
        {

        }

        private void btnCross_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
