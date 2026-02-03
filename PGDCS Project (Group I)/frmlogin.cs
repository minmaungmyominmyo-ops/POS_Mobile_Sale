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
    public partial class frmlogin : Form
    {
        private const string connectionstring="Provider=Microsoft.Jet.OLEDB.4.0; Data Source=D:\\PGDCS Project (Group I)\\MobilePhoneSales.mdb;";

        public frmlogin()
        {
            InitializeComponent();
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();

            if (txtusername.Text == "" || txtpassword.Text == "")
            {
                MessageBox.Show("Please, type User Name & Password", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OleDbConnection con = new OleDbConnection(connectionstring))
            {
                string query = "SELECT Role FROM tbluser WHERE UserName=? AND [Password]=?";
                OleDbCommand cmd = new OleDbCommand(query, con);

                cmd.Parameters.AddWithValue("?", username);
                cmd.Parameters.AddWithValue("?", password);

                con.Open();
                OleDbDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string role = dr["role"].ToString();

                    if (role == "Admin")
                    {
                        MessageBox.Show("Admin Login Success","Successful", MessageBoxButtons.OK,MessageBoxIcon.Information);

                        frmdashboard dashboard = new frmdashboard();
                        dashboard.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Staff Login Successful", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        frmstaffdashboard sdashboard = new frmstaffdashboard();
                        sdashboard.Show();
                        this.Hide();
                    }
                }              
                    
              }
                         
                //string uname = txtusername.Text.Trim();
                //string pwd = security.HashPassword(txtpassword.Text.Trim());

                //using (OleDbConnection con = new OleDbConnection(connectionstring))
                //{
                //    string sql = "SELECT Role FROM tbluser WHERE UserName=? AND [Password]=?";
                //    OleDbCommand cmd = new OleDbCommand(sql, con);

                //    cmd.Parameters.AddWithValue("?", uname);
                //    cmd.Parameters.AddWithValue("?", pwd);

                //    con.Open();
                //    OleDbDataReader dr = cmd.ExecuteReader();

                //    if (dr.Read())
                //    {
                //        string role = dr["Role"].ToString();           

                //        frmdashboard dashboard = new frmdashboard(role);
                //        dashboard.Show();
                //        this.Hide();
                //    }
                //    else
                //    {
                //        MessageBox.Show("Login Failed","Failed",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    }
                //}
        

        }

        private void txtusername_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            //{
            //    e.Handled = true;
            //}
        }

        private void txtpassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            //{
            //    e.Handled = true;
            //}
        }

        private void btnCross_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
