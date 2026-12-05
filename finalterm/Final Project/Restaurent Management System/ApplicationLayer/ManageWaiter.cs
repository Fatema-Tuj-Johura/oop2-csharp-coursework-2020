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
    public partial class ManageWaiter : MetroFramework.Forms.MetroForm
    {
        AdminDashboard ad;
        WaiterRepository wrepo = new WaiterRepository();
        public ManageWaiter(AdminDashboard ad)
        {
            InitializeComponent();
            this.ad = ad;
        }

        private void PopulateGridView()
        {
            this.dgvWaiter.AutoGenerateColumns = false;
            this.dgvWaiter.DataSource = wrepo.GetAll();
            this.dgvWaiter.Refresh();
            this.dgvWaiter.ClearSelection();
        }

        private void SearchGridView(String Name)
        {
            this.dgvWaiter.AutoGenerateColumns = false;
            this.dgvWaiter.DataSource = wrepo.Search(Name);
            this.dgvWaiter.Refresh();
            this.dgvWaiter.ClearSelection();
        }

        private void mtEmployeeEdit_Click_1(object sender, EventArgs e)
        {
            if (this.dgvWaiter.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select A Row First");
                return;
            }
            else if (this.dgvWaiter.SelectedRows.Count == 1)
            {
                pnlGridWaiter.Hide();
                pnlEdit.Show();
                this.txtAddId.Text = this.dgvWaiter.CurrentRow.Cells["AppId"].Value.ToString();
                this.txtAddName.Text = this.dgvWaiter.CurrentRow.Cells["AddName"].Value.ToString();
                this.txtAddAddress.Text = this.dgvWaiter.CurrentRow.Cells["AddAddress"].Value.ToString();
                this.txtAddEmail.Text = this.dgvWaiter.CurrentRow.Cells["AddEmail"].Value.ToString();
                this.txtAddPhone.Text = this.dgvWaiter.CurrentRow.Cells["AddPhone"].Value.ToString();
                this.dtDate_Of_Birth.Text = this.dgvWaiter.CurrentRow.Cells["AddDate_Of_Birth"].Value.ToString();
                this.dtJoining_Date.Text = this.dgvWaiter.CurrentRow.Cells["AddJoining_Date"].Value.ToString();
                this.cmbMaritalStatus.Text = this.dgvWaiter.CurrentRow.Cells["AddMarital_Status"].Value.ToString();
                this.cmbBlood_Group.Text = this.dgvWaiter.CurrentRow.Cells["AddBlood_Group"].Value.ToString();
                this.txtSalary.Text = this.dgvWaiter.CurrentRow.Cells["AddSalary"].Value.ToString();
                MessageBox.Show("Data has been pushed from grid.");
                Access();
            }
        }

        private void mtEmployeeDelete_Click_1(object sender, EventArgs e)
        {
            if (this.dgvWaiter.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select A Row First");
                return;
            }
            if (MessageBox.Show("Are You Sure?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            string appid = this.dgvWaiter.CurrentRow.Cells["appid"].Value.ToString();
            bool decision = wrepo.Delete(appid);

            if (decision)
            {
                MessageBox.Show("Delete Confirmed.");
                this.PopulateGridView();
            }
            else
                MessageBox.Show("Invalid Id.");
        }

        private void mtEmployeeSearch_Click_1(object sender, EventArgs e)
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

        private void tileWaiterBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
            ad.Show();
        }

        private void tileEditBack_Click(object sender, EventArgs e)
        {
            pnlGridWaiter.Show();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            WaiterRepository arepo = new WaiterRepository();
            WaiterEntity a = new WaiterEntity();
            if (rbGenderFemale.Checked == true || rbGenderMale.Checked == true)
            {
                if (IsValidToSave())
                {
                    a.WaiterName = txtAddName.Text;
                    a.WaiterId = txtAddId.Text;
                    a.WaiterAddress = txtAddAddress.Text;
                    a.WaiterEmail = txtAddEmail.Text;
                    a.WaiterPhone = txtAddPhone.Text;
                    if (rbGenderFemale.Checked == true)
                    {
                        a.WaiterGender = "Female";
                    }
                    else if (rbGenderMale.Checked == true)
                    {
                        a.WaiterGender = "Male";
                    }

                    a.WaiterDateOfBirth = dtDate_Of_Birth.Value.ToString();
                    a.WaiterJoiningDate = dtJoining_Date.Value.ToString();
                    a.WaiterMaritalStatus = cmbMaritalStatus.Text;

                    a.WaiterBloodGroup = cmbBlood_Group.Text;
                    a.WaiterSalary = txtSalary.Text;

                    arepo.Save(a);
                    Denied();
                    PopulateGridView();
                    // clear();

                    // AutoManagerAppId();
                    //AutoAdminAppId();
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
            pnlGridWaiter.Show();
        }

        private void ManageWaiter_Load_1(object sender, EventArgs e)
        {
            PopulateGridView();
        }
    }
}
