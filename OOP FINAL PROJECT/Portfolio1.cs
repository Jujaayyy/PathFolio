using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_FINAL_PROJECT
{
    public partial class Portfolio1 : Form
    {
        public Portfolio1()
        {
            InitializeComponent();
        }

        private void Logoutbtn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LogIn loginpage = new LogIn();
            loginpage.Show();
            this.Hide();
        }

        private void profilebtn_Click(object sender, EventArgs e)
        {
            Profile1 callingProfile1 = new Profile1();
            callingProfile1.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MainPage callingMainPage = new MainPage();      
            callingMainPage.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
