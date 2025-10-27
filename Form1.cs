using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace application_Login
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void but_login_Click(object sender, EventArgs e)
        {
            string username = txt_n.Text;
            string password = txt_p.Text;
            string correctname = "essam";
            string correctpassword = "essam123";
            if(username==correctname && password==correctpassword)
            {
                MessageBox.Show("Login successfully");
            }
            else if(!string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password) && checklogin.Checked)
            {
                MessageBox.Show("verification code has been sent to your email");
            }
            else
            {
                MessageBox.Show("Login faild");
            }
        }
    }
}
