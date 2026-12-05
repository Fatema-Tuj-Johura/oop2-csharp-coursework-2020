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
using Restaurent_Management_System.ValidationLayer;
using Restaurent_Management_System.EntityLayer;

namespace Restaurent_Management_System.ApplicationLayer
{
    public partial class ManageChef : MetroFramework.Forms.MetroForm
    {
        AdminDashboard ad;
        ChefRepository mrepo = new ChefRepository();


        public ManageChef(AdminDashboard ad)
        {
            InitializeComponent();
            this.ad = ad;
        }

        private void PopulateGridView()
        {
            this.dgvManager.AutoGenerateColumns = false;
            this.dgvManager.DataSource = mrepo.GetAll();
            this.dgvManager.Refresh();
            this.dgvManager.ClearSelection();
        }

        private void SearchGridView(String Name)
        {
            this.dgvManager.AutoGenerateColumns = false;
            this.dgvManager.DataSource = mrepo.Search(Name);
            this.dgvManager.Refresh();
            this.dgvManager.ClearSelection();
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

        private void mtEmployeeEdit_Click_1(object sender, EventArgs e)
        {
            if (this.dgvManager.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select A Row First");
                return;
            }
            else if (this.dgvManager.SelectedRows.Count == 1)
            {
                pnlGridChef.Hide();
                pnlEdit.Show();
                
                
                
                    this.txtAddId.Text = this.dgvManager.CurrentRow.Cells["AppId"].Value.ToString();
                    this.txtAddName.Text = this.dgvManager.CurrentRow.Cells["AddName"].Value.ToString();
                    this.txtAddAddress.Text = this.dgvManager.CurrentRow.Cells["AddAddress"].Value.ToString();
                    this.txtAddEmail.Text = this.dgvManager.CurrentRow.Cells["AddEmail"].Value.ToString();
                    this.txtAddPhone.Text = this.dgvManager.CurrentRow.Cells["AddPhone"].Value.ToString();
                    this.dtDate_Of_Birth.Text = this.dgvManager.CurrentRow.Cells["AddDate_Of_Birth"].Value.ToString();
                    this.dtJoining_Date.Text = this.dgvManager.CurrentRow.Cells["AddJoining_Date"].Value.ToString();
                    this.cmbMaritalStatus.Text = this.dgvManager.CurrentRow.Cells["AddMarital_Status"].Value.ToString();
                    this.cmbBlood_Group.Text = this.dgvManager.CurrentRow.Cells["AddBlood_Group"].Value.ToString();
                    this.txtSalary.Text = this.dgvManager.CurrentRow.Cells["AddSalary"].Value.ToString();
                    MessageBox.Show("Data has been pushed from grid.");
                    Access();
                
             
            }
        }

        private void mtEmployeeDelete_Click_1(object sender, EventArgs e)
        {
            if (this.dgvManager.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select A Row First");
                return;
            }
            if (MessageBox.Show("Are You Sure?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            string appid = this.dgvManager.CurrentRow.Cells["appid"].Value.ToString();
            bool decision = mrepo.Delete(appid);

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

        private void tileBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
            ad.Show();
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

        private void ManageChef_Load(object sender, EventArgs e)
        {
            PopulateGridView();
        }

        private void tileEditBack_Click_1(object sender, EventArgs e)
        {
            pnlGridChef.Show();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            ChefRepository mrepo = new ChefRepository();
            ChefEntity c = new ChefEntity();
            if (rbGenderFemale.Checked == true || rbGenderMale.Checked == true)
            {
                if (IsValidToSave())
                {
                    c.ChefName = txtAddName.Text;
                    c.ChefId = txtAddId.Text;
                    c.ChefAddress = txtAddAddress.Text;
                    c.ChefEmail = txtAddEmail.Text;
                    c.ChefPhone = txtAddPhone.Text;
                    if (rbGenderFemale.Checked == true)
                    {
                        c.ChefGender = "Female";
                    }
                    else if (rbGenderMale.Checked == true)
                    {
                        c.ChefGender = "Male";
                    }

                    c.ChefDateOfBirth = dtDate_Of_Birth.Value.Date.ToString();
                    c.ChefJoiningDate = dtJoining_Date.Value.Date.ToString();
                    c.ChefMaritalStatus = cmbMaritalStatus.Text;

                    c.ChefBloodGroup = cmbBlood_Group.Text;
                    c.ChefSalary = txtSalary.Text;

                    mrepo.Save(c);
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
    }
}
