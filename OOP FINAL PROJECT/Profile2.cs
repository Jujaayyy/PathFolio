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
    public partial class Profile2 : Form
    {
        public Profile2()
        {
            InitializeComponent();
        }

        private void namelbl_Click(object sender, EventArgs e)
        {

        }

        private void portfolioBtn_Click(object sender, EventArgs e)
        {
            Portfolio2 callingPortfolio2 = new Portfolio2();
            callingPortfolio2.Show();
            this.Hide();
        }

        private void back_btn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MainPage callingMainPage = new MainPage();
            callingMainPage.Show();
            this.Hide();
        }

        private void Logoutbtn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LogIn callingLogIn = new LogIn();
            callingLogIn.Show();
            this.Hide();
        }
    }
}
