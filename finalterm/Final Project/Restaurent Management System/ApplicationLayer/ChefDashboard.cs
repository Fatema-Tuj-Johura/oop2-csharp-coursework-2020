using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Restaurent_Management_System.RepositoryLayer;
using Restaurent_Management_System.EntityLayer;
using Restaurent_Management_System.ValidationLayer;
using MetroFramework.Forms;

namespace Restaurent_Management_System.ApplicationLayer
{
    public partial class ChefDashboard : MetroFramework.Forms.MetroForm
    {
        public LoginPage lp;
        public String id;
        ChefRepository mr = new ChefRepository();
        public ChefDashboard(LoginPage lp, string id)
        {
            InitializeComponent();
            this.lp = lp;
            this.id = id;

            var et = mr.MyProfileLoad(this.id);

            lblUserName.Text = et.ChefName;
        }


        private bool IsValidToSave()
        {
            if (Validation.IsIntValid(this.txtChefId.Text) && Validation.IsStringValid(this.txtChefName.Text)
                && Validation.IsEmailValid(this.txtChefEmail.Text) && Validation.IsStringValid(this.txtChefGender.Text)
                && Validation.IsStringValid(this.dtJoining_Date.Text) && Validation.IsStringValid(this.txtChefMaritalStatus.Text)
                && Validation.IsPhoneValid(this.txtChefPhone.Text) && Validation.IsStringValid(this.txtChefBlood_Group.Text)
                && Validation.IsStringValid(this.dtDate_Of_Birth.Text) && Validation.IsStringValid(this.txtChefAddress.Text))

                return true;

            else
                return false;
        }

        private void mbtnMyProfile_Click(object sender, EventArgs e)
        {
            if (mbtnMyProfile.Text == "My Profile")
            {
                mbtnMyProfile.Text = "Back";
                pnlChefDashboard.Hide();

                var et = mr.MyProfileLoad(this.id);

                txtChefId.Text = et.ChefId;
                txtChefName.Text = et.ChefName;
                txtChefEmail.Text = et.ChefEmail;
                txtChefGender.Text = et.ChefGender;
                dtJoining_Date.Text = et.ChefJoiningDate;
                txtChefMaritalStatus.Text = et.ChefMaritalStatus;
                txtChefPhone.Text = et.ChefPhone;
                txtChefBlood_Group.Text = et.ChefBloodGroup;
                dtDate_Of_Birth.Text = et.ChefDateOfBirth;
                txtChefAddress.Text = et.ChefAddress;
                txtChefSalary.Text = et.ChefSalary;





            }
            else if (mbtnMyProfile.Text == "Back")
            {
                mbtnMyProfile.Text = "My Profile";
                pnlChefDashboard.Show();

            }
        }

        private void metroButton2_Click(object sender, EventArgs e)
        {
            this.Close();
            lp.Show();
        }

        private void mbtnOrderList_Click(object sender, EventArgs e)
        {
            this.Hide();
            ViewOrder vo = new ViewOrder(this);
            vo.Show();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            ChefRepository emp = new ChefRepository();
            var et = emp.MyProfileLoad(this.id);
            if (btnChefUpdate.Text == "Update")
            {

                txtChefName.ReadOnly = false;
                txtChefAddress.ReadOnly = false;
                txtChefEmail.ReadOnly = false;
                txtChefPhone.ReadOnly = false;
                txtChefGender.ReadOnly = false;
                txtChefMaritalStatus.ReadOnly = false;
                txtChefBlood_Group.ReadOnly = false;

                // if (IsValidToSave())
                // {
                et.ChefName = txtChefName.Text;
                et.ChefEmail = txtChefEmail.Text;
                et.ChefAddress = txtChefAddress.Text;
                et.ChefPhone = txtChefPhone.Text;
                et.ChefGender = txtChefGender.Text;
                et.ChefMaritalStatus = txtChefMaritalStatus.Text;
                et.ChefBloodGroup = txtChefBlood_Group.Text;

                //btnAdminUpdate.Text = "Done";
                // }
                btnChefUpdate.Text = "Done";
            }
            else if (btnChefUpdate.Text == "Done")
            {

                et.ChefName = txtChefName.Text;
                et.ChefEmail = txtChefEmail.Text;
                et.ChefAddress = txtChefAddress.Text;
                et.ChefPhone = txtChefPhone.Text;
                et.ChefGender = txtChefGender.Text;
                et.ChefMaritalStatus = txtChefMaritalStatus.Text;
                et.ChefBloodGroup = txtChefBlood_Group.Text;
                emp.Save(et);
                btnChefUpdate.Text = "Update";
                txtChefName.ReadOnly = true;
                txtChefAddress.ReadOnly = true;
                txtChefEmail.ReadOnly = true;
                txtChefPhone.ReadOnly = true;
                txtChefGender.ReadOnly = true;
                txtChefMaritalStatus.ReadOnly = true;
                txtChefBlood_Group.ReadOnly = true;

            }
        }

        private void mbtnMenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            ViewMenu vm = new ViewMenu(this);
            vm.Show();
        }

       
    }
}
