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
    public partial class Portfolio2 : Form
    {
        public Portfolio2()
        {
            InitializeComponent();
        }

        private void profilebtn_Click(object sender, EventArgs e)
        {
            Profile2 callingProfile2 = new Profile2();
            callingProfile2.Show();
            this.Hide();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MainPage mainp = new MainPage();
            mainp.Show();
            this.Hide();
        }

        private void Logoutbtn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LogIn callingLogIn = new LogIn();
            callingLogIn.Show();
            this.Hide();
        }

        private void objectiveslbl_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
