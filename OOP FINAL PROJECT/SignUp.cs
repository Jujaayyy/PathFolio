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

namespace OOP_FINAL_PROJECT
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }

        private void SignUp_Load(object sender, EventArgs e)
        { 
        }
        private void signup_btn_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=localhost;Initial Catalog=OOPFINALPROJECT;Integrated Security=True;TrustServerCertificate=True";

            string username = username_txtbx.Text.Trim();
            string password = password_txtbx.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password!");
                return;
            }

            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "INSERT INTO Users (Username, UserPassword) VALUES (@username, @password)";
                        
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@username", username_txtbx.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", password_txtbx.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Registration successful!");

                        username_txtbx.Clear();
                        password_txtbx.Clear();

                        LogIn loginpage = new LogIn();
                        loginpage.Show();
                        this.Hide();

                    }

                    else
                    {
                        MessageBox.Show("Registration failed!");
                    }

                }
                catch (SqlException ex)
                {

                if (ex.Number == 2627)
                {
                    MessageBox.Show("Username already exists! Try another.");
                }

                else
                {
                    MessageBox.Show("SQL Error: " + ex.Message);
                }

            }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

            }
        }

        private void showpass_chckbx_CheckedChanged(object sender, EventArgs e)
        {
            System.Windows.Forms.CheckBox ShowPass = (System.Windows.Forms.CheckBox)sender;
            if (ShowPass.Checked)
            {
                password_txtbx.PasswordChar = '\0';
            }
            else
            {
                password_txtbx.PasswordChar = '*';
            }
        }
    }
}
