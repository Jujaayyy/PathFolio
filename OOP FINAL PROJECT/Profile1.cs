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
    public partial class Profile1 : Form
    {
        public Profile1()
        {
            InitializeComponent();
        }

        private void portfolioBtn_Click(object sender, EventArgs e)
        {
            Portfolio1 callingPortfolio = new Portfolio1();
            callingPortfolio.Show();
            this.Hide();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Logoutbtn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LogIn callingLogIn = new LogIn();
            callingLogIn.Show();
            this.Hide();
        }

        private void back_btn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MainPage callingMainPage = new MainPage();
            callingMainPage.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
