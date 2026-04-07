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
    public partial class MainPage : Form
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void MainPage_Load(object sender, EventArgs e)
        {

        }

        private void select1_btn_Click(object sender, EventArgs e) { 
        
           Profile1 callingJuliaProfile = new Profile1();
            callingJuliaProfile.Show();
            this.Hide();
        }

        private void logout_btn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LogIn loginpage = new LogIn();
            loginpage.Show();
            this.Hide();
        }

        private void select2_btn_Click(object sender, EventArgs e)
        {
            Profile2 jasonProfile = new Profile2();
            jasonProfile.Show();    
            this.Hide();
        }
    }
}

