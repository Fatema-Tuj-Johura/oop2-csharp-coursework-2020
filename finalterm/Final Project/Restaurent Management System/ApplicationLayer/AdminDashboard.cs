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
using Restaurent_Management_System.DataLayer;
using Restaurent_Management_System.RepositoryLayer;
using Restaurent_Management_System.EntityLayer;
using Restaurent_Management_System.ValidationLayer;
using Restaurent_Management_System.ApplicationLayer;

namespace Restaurent_Management_System.ApplicationLayer
{
    public partial class AdminDashboard : MetroForm
    {
        public LoginPage lp;
        public String id;

        public AdminDashboard(LoginPage lp, string id)
        {
            InitializeComponent();
            this.lp = lp;
            this.id = id;
            AdminRepository emp = new AdminRepository();
            var et = emp.MyProfileLoad(this.id);

            lblUserName.Text = et.AdminName;

        }


        private void mbtnMyProfile_Click(object sender, EventArgs e)
        {
            if (mbtnMyProfile.Text == "My Profile")
            {
                mbtnMyProfile.Text = "Back";
                pnlAdminDashboard.Hide();
                AdminRepository emp = new AdminRepository();
                var et = emp.MyProfileLoad(this.id);

                txtAdminId.Text = et.AdminId;
                txtAdminName.Text = et.AdminName;
                txtAdminEmail.Text = et.AdminEmail;
                txtAdminGender.Text = et.AdminGender;
                dtJoining_Date.Text = et.AdminJoiningDate;
                txtAdminMaritalStatus.Text = et.AdminMaritalStatus;
                txtAdminPhone.Text = et.AdminPhone;
                txtAdminBlood_Group.Text = et.AdminBloodGroup;
                dtDate_Of_Birth.Text = et.AdminDateOfBirth;
                txtAdminAddress.Text = et.AdminAddress;
                txtSalary.Text = et.AdminSalary;





            }
            else if (mbtnMyProfile.Text == "Back")
            {
                mbtnMyProfile.Text = "My Profile";
                pnlAdminDashboard.Show();

            }
        }

        private void mbtnLogOut_Click(object sender, EventArgs e)
        {
            this.Close();

            lp.Show();

        }
        private void mtAddEmployee_Click(object sender, EventArgs e)
        {
            AddEmployee emp = new AddEmployee(this);
            this.Hide();
            emp.Show();

        }

        private void mtManageAdmin_Click_1(object sender, EventArgs e)
        {
            ManageAdmin ma = new ManageAdmin(this);
            this.Hide();
            ma.Show();
        }

        private void mtManageWaiter_Click_1(object sender, EventArgs e)
        {
            ManageWaiter mw = new ManageWaiter(this);
            this.Hide();
            mw.Show();
        }

        private void mtManageChef_Click(object sender, EventArgs e)
        {
            ManageChef mm = new ManageChef(this);
            this.Hide();
            mm.Show();
        }

        private void mtTable_Click(object sender, EventArgs e)
        {
            Table ta = new Table(this);
            ta.Show();
            this.Hide();
        }

        private void mtOrder_Click(object sender, EventArgs e)
        {
            Order or = new Order(this);
            or.Show();
            this.Hide();
        }

        private void mtMenu_Click(object sender, EventArgs e)
        {
            Menu me = new Menu(this);
            me.Show();
            this.Hide();
        }

        private void mtFinancials_Click(object sender, EventArgs e)
        {
            AdminFinancial af = new AdminFinancial(this);
            af.Show();
            this.Hide();
        }

        private void btnAdminUpdate_Click_1(object sender, EventArgs e)
        {
            AdminRepository emp = new AdminRepository();
            var et = emp.MyProfileLoad(this.id);
            if (btnAdminUpdate.Text == "Update")
            {

                txtAdminName.ReadOnly = false;
                txtAdminAddress.ReadOnly = false;
                txtAdminEmail.ReadOnly = false;
                txtAdminPhone.ReadOnly = false;
                txtAdminGender.ReadOnly = false;
                txtAdminMaritalStatus.ReadOnly = false;
                txtAdminBlood_Group.ReadOnly = false;

                
               
                et.AdminName = txtAdminName.Text;
                et.AdminEmail = txtAdminEmail.Text;
                et.AdminAddress = txtAdminAddress.Text;
                et.AdminPhone = txtAdminPhone.Text;
                et.AdminGender = txtAdminGender.Text;
                et.AdminMaritalStatus = txtAdminMaritalStatus.Text;
                et.AdminBloodGroup = txtAdminBlood_Group.Text;

                
                btnAdminUpdate.Text = "Done";
            }
            else if (btnAdminUpdate.Text == "Done")
            {

                et.AdminName = txtAdminName.Text;
                et.AdminEmail = txtAdminEmail.Text;
                et.AdminAddress = txtAdminAddress.Text;
                et.AdminPhone = txtAdminPhone.Text;
                et.AdminGender = txtAdminGender.Text;
                et.AdminMaritalStatus = txtAdminMaritalStatus.Text;
                et.AdminBloodGroup = txtAdminBlood_Group.Text;
                emp.Save(et);
                btnAdminUpdate.Text = "Update";
                txtAdminName.ReadOnly = true;
                txtAdminAddress.ReadOnly = true;
                txtAdminEmail.ReadOnly = true;
                txtAdminPhone.ReadOnly = true;
                txtAdminGender.ReadOnly = true;
                txtAdminMaritalStatus.ReadOnly = true;
                txtAdminBlood_Group.ReadOnly = true;

            }
        }
        private bool IsValidToSave()
        {
            if (Validation.IsIntValid(this.txtAdminId.Text) && Validation.IsStringValid(this.txtAdminName.Text)
                && Validation.IsEmailValid(this.txtAdminEmail.Text) && Validation.IsStringValid(this.txtAdminGender.Text)
                && Validation.IsStringValid(this.dtJoining_Date.Text) && Validation.IsStringValid(this.txtAdminMaritalStatus.Text)
                && Validation.IsPhoneValid(this.txtAdminPhone.Text) && Validation.IsStringValid(this.txtAdminBlood_Group.Text)
                && Validation.IsStringValid(this.dtDate_Of_Birth.Text) && Validation.IsStringValid(this.txtAdminAddress.Text))

                return true;

            else
                return false;
        }

      
    }
}
