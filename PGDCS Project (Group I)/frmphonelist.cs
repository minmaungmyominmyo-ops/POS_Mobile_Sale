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
    public partial class frmphonelist : Form
    {
        private const string connectionstring = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=D:\\PGDCS Project (Group I)\\MobilePhoneSales.mdb;";

        public frmphonelist()
        {
            InitializeComponent();
            LoadPhoneList();
            DisableTextBox();
          
        }

        private void LoadPhoneList()
        {
            using (var connection = new OleDbConnection(connectionstring))
            {
                connection.Open();
                string selectquery = "SELECT * FROM tblphonelist1 ORDER BY MID DESC";

                using (var adapter = new OleDbDataAdapter(selectquery, connection))
                {
                    var dataset = new DataSet();
                    adapter.Fill(dataset, "tblphonelist1");

                    dataGridView1.DataSource = dataset.Tables["tblphonelist1"];
                    //dataGridView1.Sort(dataGridView1.Columns["ID"], ListSortDirection.Ascending);

                }
            }     
        }

        private void DisableTextBox()
        {
            txtid.Enabled = false;
            txtproductID.Enabled = false;
            txtbrandname.Enabled = false;
            txtproductmodel.Enabled = false;
            txtqty.Enabled = false;
            txtcolor.Enabled = false;
            txtramstorage.Enabled = false;
            txtprice.Enabled = false;
        }
        
        private void EnableTextBox()
        {
            txtid.Enabled = true;
            txtproductID.Enabled = true;
            txtbrandname.Enabled = true;
            txtproductmodel.Enabled = true;
            txtqty.Enabled = true;
            txtcolor.Enabled = true;
            txtramstorage.Enabled = true;
            txtprice.Enabled = true;
            txtid.Focus();
        }

        private void DiableTextBox()
        {
            txtid.Enabled = false;
            txtproductID.Enabled = false;
            txtbrandname.Enabled = false;
            txtproductmodel.Enabled = false;
            txtqty.Enabled = false;
            txtcolor.Enabled = false;
            txtramstorage.Enabled = false;
            txtprice.Enabled = false;
        }

        private void ClearField()
        {
            txtid.Text = "";
            txtproductID.Text = "";
            txtbrandname.Text = "";
            txtproductmodel.Text = "";
            txtqty.Text = "";
            txtcolor.Text = "";
            txtramstorage.Text = "";
            txtprice.Text = "";
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btninsert_Click(object sender, EventArgs e)
        {                       
            OleDbConnection connection = new OleDbConnection(connectionstring);
            connection.Open();

            string insertquery = @"INSERT INTO tblphonelist1(MID,Product_ID,Brand_Name,Product_Model,Quantity,Color,Ram_Storage,Price) 
                        VALUES (@MID,@Product_ID,@Brand_Name,@Product_Model,@Quantity,@Color,@Ram_Storage,@Price)";

            OleDbCommand command = new OleDbCommand(insertquery, connection);
            command.Parameters.AddWithValue("@MID",txtid.Text);
            command.Parameters.AddWithValue("@Product_ID",txtproductID.Text);
            command.Parameters.AddWithValue("@Brand_Name",txtbrandname.Text);
            command.Parameters.AddWithValue("@Product_Model",txtproductmodel.Text);
            command.Parameters.AddWithValue("@Quantity",int.Parse(txtqty.Text));
            command.Parameters.AddWithValue("@Color", txtcolor.Text);
            command.Parameters.AddWithValue("@Ram_Storage", txtramstorage.Text);
            command.Parameters.AddWithValue("@Price",int.Parse(txtprice.Text));

            command.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Successfully Inserted","Operation Status", MessageBoxButtons.OK,MessageBoxIcon.Information);
            LoadPhoneList();
            ClearField();
            DisableTextBox();

            //int a = int.Parse(dataGridView1.Rows[0].Cells[0].Value.ToString());
            //txtid.Text = (a + 1).ToString();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearField();
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            EnableTextBox();
            int a = int.Parse(dataGridView1.Rows[0].Cells[0].Value.ToString());
            txtid.Text = (a + 1).ToString();
           
        }

        private void frmphonelist_Load(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            frmsearch frm = new frmsearch();
            frm.ShowDialog();
        }

        private void btnCross_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
