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
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }
        private void showpass_chckbx_CheckedChanged(object sender, EventArgs e)
        {
            System.Windows.Forms.CheckBox ShowPass = (System.Windows.Forms.CheckBox)sender;
            if (ShowPass.Checked)
            {
                password_txtb.PasswordChar = '\0';
            }
            else
            {
                password_txtb.PasswordChar = '*';
            }
        }

        private void login_btn_Click(object sender, EventArgs e)
        {
            string login = "Data Source=localhost;Initial Catalog=OOPFINALPROJECT;Integrated Security=True";

            using (SqlConnection con = new SqlConnection(login))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Username=@user AND UserPassword=@pass";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@user", username_txtb.Text.Trim());
                cmd.Parameters.AddWithValue("@pass", password_txtb.Text.Trim());

                con.Open();

                int result = (int)cmd.ExecuteScalar();

                if (result > 0)
                {
                    MessageBox.Show("Login Successful!");

                    this.Hide();

                    MainPage mainp = new MainPage();
                    mainp.Show();
                }

                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            SignUp signpage = new SignUp();
            signpage.Show();
            this.Hide();
        }
    }
}
