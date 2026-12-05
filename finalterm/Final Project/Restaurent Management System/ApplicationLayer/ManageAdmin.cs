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

namespace Restaurent_Management_System.ApplicationLayer
{
    public partial class ManageAdmin : MetroFramework.Forms.MetroForm
    {
        AdminDashboard ad;
        AdminRepository arepo = new AdminRepository();


        public ManageAdmin(AdminDashboard ad)
        {
            InitializeComponent();
            this.ad = ad;
        }

        private void PopulateGridView()
        {
            this.dgvAdmin.AutoGenerateColumns = false;
            this.dgvAdmin.DataSource = arepo.GetAll();
            this.dgvAdmin.Refresh();
            this.dgvAdmin.ClearSelection();
        }

        private void SearchGridView(String Name)
        {
            this.dgvAdmin.AutoGenerateColumns = false;
            this.dgvAdmin.DataSource = arepo.Search(Name);
            this.dgvAdmin.Refresh();
            this.dgvAdmin.ClearSelection();
        }

        private void ManageAdmin_Load_1(object sender, EventArgs e)
        {
            PopulateGridView();
        }

        private void tileBack_Click(object sender, EventArgs e)
        {
            this.Close();
            ad.Show();
        }

        private void mtEmployeeEdit_Click(object sender, EventArgs e)
        {
            if (this.dgvAdmin.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select A Row First");
                return;
            }
            else if (this.dgvAdmin.SelectedRows.Count == 1)
            {
                pnlGridAdmin.Hide();
                pnlEdit.Show();
                this.txtAddId.Text = this.dgvAdmin.CurrentRow.Cells["AppId"].Value.ToString();
                this.txtAddName.Text = this.dgvAdmin.CurrentRow.Cells["AddName"].Value.ToString();
                this.txtAddAddress.Text = this.dgvAdmin.CurrentRow.Cells["AddAddress"].Value.ToString();
                this.txtAddEmail.Text = this.dgvAdmin.CurrentRow.Cells["AddEmail"].Value.ToString();
                this.txtAddPhone.Text = this.dgvAdmin.CurrentRow.Cells["AddPhone"].Value.ToString();
                this.dtDate_Of_Birth.Text = this.dgvAdmin.CurrentRow.Cells["AddDate_Of_Birth"].Value.ToString();
                this.dtJoining_Date.Text = this.dgvAdmin.CurrentRow.Cells["AddJoining_Date"].Value.ToString();
                this.cmbMaritalStatus.Text = this.dgvAdmin.CurrentRow.Cells["AddMarital_Status"].Value.ToString();
                this.cmbBlood_Group.Text = this.dgvAdmin.CurrentRow.Cells["AddBlood_Group"].Value.ToString();
                this.txtSalary.Text = this.dgvAdmin.CurrentRow.Cells["AddSalary"].Value.ToString();
                MessageBox.Show("Data has been pushed from grid.");
                Access();
            }
        }

        private void mtEmployeeDelete_Click(object sender, EventArgs e)
        {
            if (this.dgvAdmin.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select A Row First");
                return;
            }
            if (MessageBox.Show("Are You Sure?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            string appid = this.dgvAdmin.CurrentRow.Cells["appid"].Value.ToString();
            bool decision = arepo.Delete(appid);

            if (decision)
            {
                MessageBox.Show("Delete Confirmed.");
                this.PopulateGridView();
            }
            else
                MessageBox.Show("Invalid Id.");
        }

        private void mtEmployeeSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                PopulateGridView();
            }
            else
            {
                SearchGridView(txtSearch.Text);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            AdminRepository arepo = new AdminRepository();
            AdminEntity a = new AdminEntity();
            if (rbGenderFemale.Checked == true || rbGenderMale.Checked == true)
            {
                if (IsValidToSave())
                {
                    a.AdminName = txtAddName.Text;
                    a.AdminId = txtAddId.Text;
                    a.AdminAddress = txtAddAddress.Text;
                    a.AdminEmail = txtAddEmail.Text;
                    a.AdminPhone = txtAddPhone.Text;
                    if (rbGenderFemale.Checked == true)
                    {
                        a.AdminGender = "Female";
                    }
                    else if (rbGenderMale.Checked == true)
                    {
                        a.AdminGender = "Male";
                    }

                    a.AdminDateOfBirth = dtDate_Of_Birth.Value.ToString();
                    a.AdminJoiningDate = dtJoining_Date.Value.ToString();
                    a.AdminMaritalStatus = cmbMaritalStatus.Text;

                    a.AdminBloodGroup = cmbBlood_Group.Text;
                    a.AdminSalary = txtSalary.Text;

                    arepo.Save(a);
                    Denied();
                    PopulateGridView();
                    // clear();

                    
                }
                else
                {
                    MessageBox.Show("Invalid Fiels");
                }

            }
            else
            {
                MessageBox.Show("Please Select A Gender");
            }
        }
        private bool IsValidToSave()
        {
            if (Validation.IsStringValid(this.txtAddId.Text) && Validation.IsStringValid(this.txtAddName.Text)
                && Validation.IsEmailValid(this.txtAddEmail.Text) && Validation.IsStringValid(this.txtAddAddress.Text)
                && Validation.IsPhoneValid(this.txtAddPhone.Text) && Validation.IsStringValid(this.txtSalary.Text))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void clear()
        {
            txtAddName.Text = "";
            txtAddAddress.Text = "";
            txtAddEmail.Text = "";
            txtAddPhone.Text = "";
            cmbBlood_Group.Text = "";
            txtSalary.Text = "";
        }
        private void Access()
        {
            txtAddName.ReadOnly = false;
            txtAddAddress.ReadOnly = false;
            txtAddEmail.ReadOnly = false;
            txtAddPhone.ReadOnly = false;
            rbGenderMale.Enabled = true;
            rbGenderFemale.Enabled = true;
            dtDate_Of_Birth.Enabled = true;
            dtJoining_Date.Enabled = true;
            cmbMaritalStatus.Enabled = true;
            cmbBlood_Group.Enabled = true;
            txtSalary.ReadOnly = true;
        }

        private void Denied()
        {
            txtAddName.ReadOnly = true;
            txtAddAddress.ReadOnly = true;
            txtAddEmail.ReadOnly = true;
            txtAddPhone.ReadOnly = true;
            rbGenderMale.Enabled = false;
            rbGenderFemale.Enabled = false;
            dtDate_Of_Birth.Enabled = false;
            dtJoining_Date.Enabled = false;
            cmbMaritalStatus.Enabled = false;
            cmbBlood_Group.Enabled = false;
            txtSalary.ReadOnly = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void tileEditBack_Click_1(object sender, EventArgs e)
        {
            pnlGridAdmin.Show();
        }
    }
}
