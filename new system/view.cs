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

namespace new_system
{
    public partial class view : Form
    {
        public view()
        {
            InitializeComponent();
        }
            readonly SqlConnection con = new SqlConnection(connectionString : @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\HP\Documents\EMS.mdf;Integrated Security=True;Connect Timeout=30");
        private void Fetchemp()
        {
            try
            {
                con.Open();
                string query = "select * from ETBL WHERE EmpId = '" + textBox1.Text + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                { 
                    label12.Text = dr["EmpId"].ToString();
                    label11.Text = dr["EmpId"].ToString();
                    label10.Text = dr["EmpId"].ToString();
                    label1.Text = dr["EmpId"].ToString();
                    label16.Text = dr["EmpId"].ToString();
                    label15.Text = dr["EmpId"].ToString();
                    label14.Text = dr["EmpId"].ToString();
                    label13.Text = dr["EmpId"].ToString();
                    label12.Visible = true;
                    label11.Visible = true;
                    label10.Visible = true;
                    label1.Visible = true;
                    label16.Visible = true;
                    label15.Visible = true;
                    label14.Visible = true;
                    label13.Visible = true;
                    

                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Fetchemp();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            selecting st = new selecting();
            st.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}
