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
    public partial class WaiterDashboard : MetroFramework.Forms.MetroForm

    {
        public LoginPage lp;
        public String id;
        WaiterRepository wr = new WaiterRepository();
        WaiterEntity we = new WaiterEntity();
        public WaiterDashboard(LoginPage lp, string id)
        {
            InitializeComponent();
            this.lp = lp;
            this.id = id;
            WaiterRepository emp = new WaiterRepository();
            var et = emp.MyProfileLoad(this.id);

            lblUserName.Text = et.WaiterName;
        }

        private bool IsValidToSave()
        {
            if (Validation.IsIntValid(this.txtWaiterId.Text) && Validation.IsStringValid(this.txtWaiterName.Text)
                && Validation.IsEmailValid(this.txtWaiterEmail.Text) && Validation.IsStringValid(this.txtWaiterGender.Text)
                && Validation.IsStringValid(this.txtWaiterJoining_Date.Text) && Validation.IsStringValid(this.txtWaiterMaritalStatus.Text)
                && Validation.IsPhoneValid(this.txtWaiterPhone.Text) && Validation.IsStringValid(this.txtWaiterBlood_Group.Text)
                && Validation.IsStringValid(this.txtWaiterDate_Of_Birth.Text) && Validation.IsStringValid(this.txtWaiterAddress.Text))

                return true;

            else
                return false;
        }

        private void mbtnMyProfile_Click(object sender, EventArgs e)
        {
            if (mbtnMyProfile.Text == "My Profile")
            {
                mbtnMyProfile.Text = "Back";
                pnlWaiterDashboard.Hide();
                WaiterRepository emp = new WaiterRepository();

                var et = emp.MyProfileLoad(this.id);

                txtWaiterId.Text = et.WaiterId;
                txtWaiterName.Text = et.WaiterName;
                txtWaiterEmail.Text = et.WaiterEmail;
                txtWaiterGender.Text = et.WaiterGender;
                txtWaiterJoining_Date.Text = et.WaiterJoiningDate;
                txtWaiterMaritalStatus.Text = et.WaiterMaritalStatus;
                txtWaiterPhone.Text = et.WaiterPhone;
                txtWaiterBlood_Group.Text = et.WaiterBloodGroup;
                txtWaiterDate_Of_Birth.Text = et.WaiterDateOfBirth;
                txtWaiterAddress.Text = et.WaiterAddress;
                txtSalary.Text = et.WaiterSalary;





            }
            else if (mbtnMyProfile.Text == "Back")
            {
                mbtnMyProfile.Text = "My Profile";
                pnlWaiterDashboard.Show();

            }
        }

        private void metroButton2_Click(object sender, EventArgs e)
        {
            lp.Show();
            this.Close();
        }

        private void mbtnOrder_Click(object sender, EventArgs e)
        {
            this.Hide();
            TakeOrder to = new TakeOrder(this);
            to.Show();
        }

        private void mbtnMenu_Click(object sender, EventArgs e)
        {
            WaiterMenu wm = new WaiterMenu(this);
            wm.Show();
            this.Hide();
        }

        private void mbtnViewCart_Click(object sender, EventArgs e)
        {
            this.Hide();
            ViewCart vc = new ViewCart(this);
            vc.Show();
        }

       

        private void mbtnBillGenerate_Click(object sender, EventArgs e)
        {
            WaiterGenarateBill mgb = new WaiterGenarateBill(this);
            mgb.Show();
            this.Hide();
        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            WaiterRepository emp = new WaiterRepository();
            var et = emp.MyProfileLoad(this.id);
            if (btnEdit.Text == "Update")
            {

                txtWaiterName.ReadOnly = false;
                txtWaiterAddress.ReadOnly = false;
                txtWaiterEmail.ReadOnly = false;
                txtWaiterPhone.ReadOnly = false;
                txtWaiterBlood_Group.ReadOnly = false;
                txtWaiterGender.ReadOnly = false;
                txtWaiterMaritalStatus.ReadOnly = false;

                et.WaiterName = txtWaiterName.Text;
                et.WaiterEmail = txtWaiterEmail.Text;
                et.WaiterAddress = txtWaiterAddress.Text;
                et.WaiterPhone = txtWaiterPhone.Text;
                et.WaiterBloodGroup = txtWaiterBlood_Group.Text;
                et.WaiterGender = txtWaiterGender.Text;
                et.WaiterMaritalStatus = txtWaiterMaritalStatus.Text;

                btnEdit.Text = "Done";

            }
            else if (btnEdit.Text == "Done")
            {
                // if (IsValidToSave())
                // {
                et.WaiterName = txtWaiterName.Text;
                et.WaiterEmail = txtWaiterEmail.Text;
                et.WaiterAddress = txtWaiterAddress.Text;
                et.WaiterPhone = txtWaiterPhone.Text;
                et.WaiterBloodGroup = txtWaiterBlood_Group.Text;
                et.WaiterGender = txtWaiterGender.Text;
                et.WaiterMaritalStatus = txtWaiterMaritalStatus.Text;
                emp.Save(et);
                btnEdit.Text = "Update";
                txtWaiterName.ReadOnly = true;
                txtWaiterAddress.ReadOnly = true;
                txtWaiterEmail.ReadOnly = true;
                txtWaiterPhone.ReadOnly = true;
                txtWaiterBlood_Group.ReadOnly = true;
                txtWaiterGender.ReadOnly = true;
                txtWaiterMaritalStatus.ReadOnly = true;

            }
        }

        private void mbtnViewWaiter_Click(object sender, EventArgs e)
        {
            ViewWaiters vw = new ViewWaiters(this);
            vw.Show();
            this.Hide();
        }

        private void mbtnOrderList_Click(object sender, EventArgs e)
        {
            this.Hide();
            ViewOrderWaiter vo = new ViewOrderWaiter(this);
            vo.Show();
        }

        
    }
}
