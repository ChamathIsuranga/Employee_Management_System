using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace new_system
{
    public partial class register : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\HP\Documents\loginData.mdf;Integrated Security=True;Connect Timeout=30;");
        public register()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Main mn = new Main();
            mn.Show();
            this.Close();   
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (connect.State != ConnectionState.Open)
            {
                try
                {

                    connect.Open();
                    string checkUsername = "SELECT * FROM admin WHERE username = '" + textBox2.Text.Trim() + "'";

                    using (SqlCommand checkUser = new SqlCommand(checkUsername, connect))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(checkUser);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        if (table.Rows.Count >= 1)
                        {
                            MessageBox.Show(textBox2.Text + " is already exist", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }
                        else
                        {
                            string insertData = "INSERT INTO admin (email , username, password ,data_created)" + "VALUES(@email, @username, @pass, @data)";

                            DateTime data = DateTime.Today;

                            using (SqlCommand cmd = new SqlCommand(insertData, connect))
                            {
                                cmd.Parameters.AddWithValue("@email", textBox1.Text.Trim());
                                cmd.Parameters.AddWithValue("@username", textBox2.Text.Trim());
                                cmd.Parameters.AddWithValue("@Pass", textBox3.Text.Trim());
                                cmd.Parameters.AddWithValue("@data", data);

                                cmd.ExecuteNonQuery();

                                MessageBox.Show("Registered Succesfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                Main mn = new Main();
                                mn.Show();
                                this.Close();


                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Connecting Database : " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                finally
                { 
                 connect.Close();
                }

            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox3.PasswordChar = '\0';
            }
            else
            {
                textBox3.PasswordChar = '*';
            }
        }
    }
}
