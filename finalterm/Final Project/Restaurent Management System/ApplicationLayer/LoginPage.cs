using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MetroFramework.Forms;
using Restaurent_Management_System.EntityLayer;
using Restaurent_Management_System.DataLayer;
using Restaurent_Management_System.RepositoryLayer;
using Restaurent_Management_System.ApplicationLayer;

namespace Restaurent_Management_System.ApplicationLayer
{
    public partial class LoginPage : MetroFramework.Forms.MetroForm
    {
        public LoginPage()
        {
            InitializeComponent();
            txtLoginPassword.UseSystemPasswordChar = true;
        }
        private void Clear()
        {

            this.txtLoginId.Text = "";
            this.txtLoginPassword.Text = "";
        }

        private void ckbShowPassword_CheckedChanged_1(object sender, EventArgs e)
        {
            if (!ckbShowPassword.Checked)
            {
                txtLoginPassword.UseSystemPasswordChar = true;
            }
            else
            {
                txtLoginPassword.UseSystemPasswordChar = false;

            }

        }

        private void mbtnLogin_Click(object sender, EventArgs e)
        {
            if (this.txtLoginPassword.Text != "" && this.txtLoginId.Text != "")
            {
                UserLoginEntity user = new UserLoginEntity();
                user.UserId = txtLoginId.Text.Trim();
                user.UserPassword = txtLoginPassword.Text;


                UserLoginRepository emp = new UserLoginRepository();

                if (emp.UserLoginValidation(user))
                {
                    if (user.UserId.Substring(0, 1) == "A")
                    {

                        MessageBox.Show("Logged in as Admin");
                        AdminDashboard admin = new AdminDashboard(this, user.UserId);
                        this.Hide();
                        admin.Show();
                        Clear();

                    }
                    else if (user.UserId.Substring(0, 1) == "W")
                    {
                        MessageBox.Show("Logged in as Waiter");
                        WaiterDashboard wd = new WaiterDashboard(this, user.UserId);
                        this.Hide();
                        wd.Show();
                        Clear();
                    }

                    else if (user.UserId.Substring(0, 1) == "C")
                    {
                        MessageBox.Show("Logged in as Chef");
                        ChefDashboard md = new ChefDashboard(this, user.UserId);
                        this.Hide();
                        md.Show();
                        Clear();
                    }

                    else
                    {
                        MessageBox.Show("Invalid Form Of Id!");
                        Clear();

                    }

                }
                else
                {
                    MessageBox.Show("Invalid Id or Password", "Login Failed");
                    Clear();
                }
            }
            else
            {
                MessageBox.Show("Insert ID or Password", "Login Failed");
                Clear();
            }
        }

        private void mbtnClear_Click_1(object sender, EventArgs e)
        {
            Clear();
        }
    }
}