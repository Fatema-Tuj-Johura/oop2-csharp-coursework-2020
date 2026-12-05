namespace Restaurent_Management_System.ApplicationLayer
{
    partial class ManageAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle40 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle41 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle42 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.pnlGridAdmin = new System.Windows.Forms.Panel();
            this.txtSearch = new MetroFramework.Controls.MetroTextBox();
            this.tileBack = new MetroFramework.Controls.MetroTile();
            this.lblEmployeeInfo = new MetroFramework.Controls.MetroLabel();
            this.dgvAdmin = new MetroFramework.Controls.MetroGrid();
            this.AppId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddGender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddDate_Of_Birth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddJoining_Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddMarital_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddBlood_Group = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddSalary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mtEmployeeSearch = new MetroFramework.Controls.MetroTile();
            this.mtEmployeeDelete = new MetroFramework.Controls.MetroTile();
            this.mtEmployeeEdit = new MetroFramework.Controls.MetroTile();
            this.tileEditBack = new MetroFramework.Controls.MetroTile();
            this.lblSalary = new MetroFramework.Controls.MetroLabel();
            this.btnSave = new MetroFramework.Controls.MetroButton();
            this.cmbBlood_Group = new MetroFramework.Controls.MetroComboBox();
            this.dtJoining_Date = new MetroFramework.Controls.MetroDateTime();
            this.dtDate_Of_Birth = new MetroFramework.Controls.MetroDateTime();
            this.rbGenderFemale = new MetroFramework.Controls.MetroRadioButton();
            this.rbGenderMale = new MetroFramework.Controls.MetroRadioButton();
            this.txtAddPhone = new MetroFramework.Controls.MetroTextBox();
            this.txtAddEmail = new MetroFramework.Controls.MetroTextBox();
            this.txtAddAddress = new MetroFramework.Controls.MetroTextBox();
            this.txtAddName = new MetroFramework.Controls.MetroTextBox();
            this.txtAddId = new MetroFramework.Controls.MetroTextBox();
            this.lblBloodGroup = new MetroFramework.Controls.MetroLabel();
            this.lblMeritalStatusel1 = new MetroFramework.Controls.MetroLabel();
            this.lblJoiningDate = new MetroFramework.Controls.MetroLabel();
            this.lblDateOfBirth = new MetroFramework.Controls.MetroLabel();
            this.lblGender = new MetroFramework.Controls.MetroLabel();
            this.lblPhone = new MetroFramework.Controls.MetroLabel();
            this.lblEmail = new MetroFramework.Controls.MetroLabel();
            this.lblAddress = new MetroFramework.Controls.MetroLabel();
            this.lblName = new MetroFramework.Controls.MetroLabel();
            this.lblId = new MetroFramework.Controls.MetroLabel();
            this.btnCancel = new MetroFramework.Controls.MetroButton();
            this.txtSalary = new MetroFramework.Controls.MetroTextBox();
            this.cmbMaritalStatus = new MetroFramework.Controls.MetroComboBox();
            this.pnlEdit.SuspendLayout();
            this.pnlGridAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmin)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEdit
            // 
            this.pnlEdit.Controls.Add(this.pnlGridAdmin);
            this.pnlEdit.Controls.Add(this.tileEditBack);
            this.pnlEdit.Controls.Add(this.lblSalary);
            this.pnlEdit.Controls.Add(this.btnSave);
            this.pnlEdit.Controls.Add(this.cmbBlood_Group);
            this.pnlEdit.Controls.Add(this.dtJoining_Date);
            this.pnlEdit.Controls.Add(this.dtDate_Of_Birth);
            this.pnlEdit.Controls.Add(this.rbGenderFemale);
            this.pnlEdit.Controls.Add(this.rbGenderMale);
            this.pnlEdit.Controls.Add(this.txtAddPhone);
            this.pnlEdit.Controls.Add(this.txtAddEmail);
            this.pnlEdit.Controls.Add(this.txtAddAddress);
            this.pnlEdit.Controls.Add(this.txtAddName);
            this.pnlEdit.Controls.Add(this.txtAddId);
            this.pnlEdit.Controls.Add(this.lblBloodGroup);
            this.pnlEdit.Controls.Add(this.lblMeritalStatusel1);
            this.pnlEdit.Controls.Add(this.lblJoiningDate);
            this.pnlEdit.Controls.Add(this.lblDateOfBirth);
            this.pnlEdit.Controls.Add(this.lblGender);
            this.pnlEdit.Controls.Add(this.lblPhone);
            this.pnlEdit.Controls.Add(this.lblEmail);
            this.pnlEdit.Controls.Add(this.lblAddress);
            this.pnlEdit.Controls.Add(this.lblName);
            this.pnlEdit.Controls.Add(this.lblId);
            this.pnlEdit.Controls.Add(this.btnCancel);
            this.pnlEdit.Controls.Add(this.txtSalary);
            this.pnlEdit.Controls.Add(this.cmbMaritalStatus);
            this.pnlEdit.Location = new System.Drawing.Point(0, 5);
            this.pnlEdit.Name = "pnlEdit";
            this.pnlEdit.Size = new System.Drawing.Size(780, 436);
            this.pnlEdit.TabIndex = 7;
            // 
            // pnlGridAdmin
            // 
            this.pnlGridAdmin.Controls.Add(this.txtSearch);
            this.pnlGridAdmin.Controls.Add(this.tileBack);
            this.pnlGridAdmin.Controls.Add(this.lblEmployeeInfo);
            this.pnlGridAdmin.Controls.Add(this.dgvAdmin);
            this.pnlGridAdmin.Controls.Add(this.mtEmployeeSearch);
            this.pnlGridAdmin.Controls.Add(this.mtEmployeeDelete);
            this.pnlGridAdmin.Controls.Add(this.mtEmployeeEdit);
            this.pnlGridAdmin.Location = new System.Drawing.Point(0, 0);
            this.pnlGridAdmin.Name = "pnlGridAdmin";
            this.pnlGridAdmin.Size = new System.Drawing.Size(783, 441);
            this.pnlGridAdmin.TabIndex = 32;
            // 
            // txtSearch
            // 
            // 
            // 
            // 
            this.txtSearch.CustomButton.Image = null;
            this.txtSearch.CustomButton.Location = new System.Drawing.Point(151, 1);
            this.txtSearch.CustomButton.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearch.CustomButton.Name = "";
            this.txtSearch.CustomButton.Size = new System.Drawing.Size(17, 17);
            this.txtSearch.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtSearch.CustomButton.TabIndex = 1;
            this.txtSearch.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtSearch.CustomButton.UseSelectable = true;
            this.txtSearch.CustomButton.Visible = false;
            this.txtSearch.Lines = new string[0];
            this.txtSearch.Location = new System.Drawing.Point(520, 44);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearch.MaxLength = 32767;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PasswordChar = '\0';
            this.txtSearch.PromptText = "Search by names";
            this.txtSearch.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSearch.SelectedText = "";
            this.txtSearch.SelectionLength = 0;
            this.txtSearch.SelectionStart = 0;
            this.txtSearch.ShortcutsEnabled = true;
            this.txtSearch.Size = new System.Drawing.Size(169, 19);
            this.txtSearch.TabIndex = 17;
            this.txtSearch.UseSelectable = true;
            this.txtSearch.WaterMark = "Search by names";
            this.txtSearch.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtSearch.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // tileBack
            // 
            this.tileBack.ActiveControl = null;
            this.tileBack.Location = new System.Drawing.Point(13, 13);
            this.tileBack.Name = "tileBack";
            this.tileBack.Size = new System.Drawing.Size(63, 38);
            this.tileBack.Style = MetroFramework.MetroColorStyle.Teal;
            this.tileBack.TabIndex = 16;
            this.tileBack.Text = "Back";
            this.tileBack.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tileBack.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Bold;
            this.tileBack.UseSelectable = true;
            this.tileBack.Click += new System.EventHandler(this.tileBack_Click);
            // 
            // lblEmployeeInfo
            // 
            this.lblEmployeeInfo.AutoSize = true;
            this.lblEmployeeInfo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblEmployeeInfo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblEmployeeInfo.Location = new System.Drawing.Point(306, 99);
            this.lblEmployeeInfo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEmployeeInfo.Name = "lblEmployeeInfo";
            this.lblEmployeeInfo.Size = new System.Drawing.Size(175, 25);
            this.lblEmployeeInfo.TabIndex = 8;
            this.lblEmployeeInfo.Text = "Admin Information";
            // 
            // dgvAdmin
            // 
            this.dgvAdmin.AllowUserToAddRows = false;
            this.dgvAdmin.AllowUserToDeleteRows = false;
            this.dgvAdmin.AllowUserToResizeRows = false;
            this.dgvAdmin.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvAdmin.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAdmin.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvAdmin.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle40.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle40.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(173)))));
            dataGridViewCellStyle40.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle40.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle40.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle40.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle40.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAdmin.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle40;
            this.dgvAdmin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdmin.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.AppId,
            this.AddName,
            this.AddAddress,
            this.AddEmail,
            this.AddPhone,
            this.AddGender,
            this.AddDate_Of_Birth,
            this.AddJoining_Date,
            this.AddMarital_Status,
            this.AddBlood_Group,
            this.AddSalary});
            dataGridViewCellStyle41.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle41.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle41.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle41.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle41.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle41.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle41.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAdmin.DefaultCellStyle = dataGridViewCellStyle41;
            this.dgvAdmin.EnableHeadersVisualStyles = false;
            this.dgvAdmin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvAdmin.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvAdmin.Location = new System.Drawing.Point(26, 129);
            this.dgvAdmin.Margin = new System.Windows.Forms.Padding(2);
            this.dgvAdmin.Name = "dgvAdmin";
            this.dgvAdmin.ReadOnly = true;
            this.dgvAdmin.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle42.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle42.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(173)))));
            dataGridViewCellStyle42.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle42.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle42.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle42.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle42.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAdmin.RowHeadersDefaultCellStyle = dataGridViewCellStyle42;
            this.dgvAdmin.RowHeadersWidth = 51;
            this.dgvAdmin.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvAdmin.RowTemplate.Height = 24;
            this.dgvAdmin.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdmin.Size = new System.Drawing.Size(750, 298);
            this.dgvAdmin.Style = MetroFramework.MetroColorStyle.Teal;
            this.dgvAdmin.TabIndex = 6;
            // 
            // AppId
            // 
            this.AppId.DataPropertyName = "AppId";
            this.AppId.HeaderText = "Id";
            this.AppId.MinimumWidth = 6;
            this.AppId.Name = "AppId";
            this.AppId.ReadOnly = true;
            this.AppId.Width = 125;
            // 
            // AddName
            // 
            this.AddName.DataPropertyName = "Name";
            this.AddName.HeaderText = "Name";
            this.AddName.MinimumWidth = 6;
            this.AddName.Name = "AddName";
            this.AddName.ReadOnly = true;
            this.AddName.Width = 125;
            // 
            // AddAddress
            // 
            this.AddAddress.DataPropertyName = "Address";
            this.AddAddress.HeaderText = "Address";
            this.AddAddress.MinimumWidth = 6;
            this.AddAddress.Name = "AddAddress";
            this.AddAddress.ReadOnly = true;
            this.AddAddress.Width = 125;
            // 
            // AddEmail
            // 
            this.AddEmail.DataPropertyName = "Email";
            this.AddEmail.HeaderText = "Email ";
            this.AddEmail.MinimumWidth = 6;
            this.AddEmail.Name = "AddEmail";
            this.AddEmail.ReadOnly = true;
            this.AddEmail.Width = 125;
            // 
            // AddPhone
            // 
            this.AddPhone.DataPropertyName = "Phone";
            this.AddPhone.HeaderText = "Phone";
            this.AddPhone.MinimumWidth = 6;
            this.AddPhone.Name = "AddPhone";
            this.AddPhone.ReadOnly = true;
            this.AddPhone.Width = 125;
            // 
            // AddGender
            // 
            this.AddGender.DataPropertyName = "Gender";
            this.AddGender.HeaderText = "Gender";
            this.AddGender.MinimumWidth = 6;
            this.AddGender.Name = "AddGender";
            this.AddGender.ReadOnly = true;
            this.AddGender.Width = 125;
            // 
            // AddDate_Of_Birth
            // 
            this.AddDate_Of_Birth.DataPropertyName = "Date_Of_Birth";
            this.AddDate_Of_Birth.HeaderText = "Date Of Birth";
            this.AddDate_Of_Birth.MinimumWidth = 6;
            this.AddDate_Of_Birth.Name = "AddDate_Of_Birth";
            this.AddDate_Of_Birth.ReadOnly = true;
            this.AddDate_Of_Birth.Width = 125;
            // 
            // AddJoining_Date
            // 
            this.AddJoining_Date.DataPropertyName = "Joining_Date";
            this.AddJoining_Date.HeaderText = "Joining Date";
            this.AddJoining_Date.MinimumWidth = 6;
            this.AddJoining_Date.Name = "AddJoining_Date";
            this.AddJoining_Date.ReadOnly = true;
            this.AddJoining_Date.Width = 125;
            // 
            // AddMarital_Status
            // 
            this.AddMarital_Status.DataPropertyName = "Marital_Status";
            this.AddMarital_Status.HeaderText = "Marital Status";
            this.AddMarital_Status.MinimumWidth = 6;
            this.AddMarital_Status.Name = "AddMarital_Status";
            this.AddMarital_Status.ReadOnly = true;
            this.AddMarital_Status.Width = 125;
            // 
            // AddBlood_Group
            // 
            this.AddBlood_Group.DataPropertyName = "Blood_Group";
            this.AddBlood_Group.HeaderText = "Blood Group";
            this.AddBlood_Group.MinimumWidth = 6;
            this.AddBlood_Group.Name = "AddBlood_Group";
            this.AddBlood_Group.ReadOnly = true;
            this.AddBlood_Group.Width = 125;
            // 
            // AddSalary
            // 
            this.AddSalary.DataPropertyName = "Salary";
            this.AddSalary.HeaderText = "Salary";
            this.AddSalary.MinimumWidth = 6;
            this.AddSalary.Name = "AddSalary";
            this.AddSalary.ReadOnly = true;
            this.AddSalary.Width = 125;
            // 
            // mtEmployeeSearch
            // 
            this.mtEmployeeSearch.ActiveControl = null;
            this.mtEmployeeSearch.Location = new System.Drawing.Point(429, 32);
            this.mtEmployeeSearch.Name = "mtEmployeeSearch";
            this.mtEmployeeSearch.Size = new System.Drawing.Size(67, 47);
            this.mtEmployeeSearch.Style = MetroFramework.MetroColorStyle.Teal;
            this.mtEmployeeSearch.TabIndex = 4;
            this.mtEmployeeSearch.Text = "Search";
            this.mtEmployeeSearch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.mtEmployeeSearch.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Bold;
            this.mtEmployeeSearch.UseSelectable = true;
            this.mtEmployeeSearch.Click += new System.EventHandler(this.mtEmployeeSearch_Click);
            // 
            // mtEmployeeDelete
            // 
            this.mtEmployeeDelete.ActiveControl = null;
            this.mtEmployeeDelete.Location = new System.Drawing.Point(348, 32);
            this.mtEmployeeDelete.Name = "mtEmployeeDelete";
            this.mtEmployeeDelete.Size = new System.Drawing.Size(67, 47);
            this.mtEmployeeDelete.Style = MetroFramework.MetroColorStyle.Teal;
            this.mtEmployeeDelete.TabIndex = 3;
            this.mtEmployeeDelete.Text = "Delete";
            this.mtEmployeeDelete.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.mtEmployeeDelete.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Bold;
            this.mtEmployeeDelete.UseSelectable = true;
            this.mtEmployeeDelete.Click += new System.EventHandler(this.mtEmployeeDelete_Click);
            // 
            // mtEmployeeEdit
            // 
            this.mtEmployeeEdit.ActiveControl = null;
            this.mtEmployeeEdit.Location = new System.Drawing.Point(269, 32);
            this.mtEmployeeEdit.Name = "mtEmployeeEdit";
            this.mtEmployeeEdit.Size = new System.Drawing.Size(67, 47);
            this.mtEmployeeEdit.Style = MetroFramework.MetroColorStyle.Teal;
            this.mtEmployeeEdit.TabIndex = 2;
            this.mtEmployeeEdit.Text = "Edit";
            this.mtEmployeeEdit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.mtEmployeeEdit.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Bold;
            this.mtEmployeeEdit.UseSelectable = true;
            this.mtEmployeeEdit.Click += new System.EventHandler(this.mtEmployeeEdit_Click);
            // 
            // tileEditBack
            // 
            this.tileEditBack.ActiveControl = null;
            this.tileEditBack.Location = new System.Drawing.Point(13, 13);
            this.tileEditBack.Name = "tileEditBack";
            this.tileEditBack.Size = new System.Drawing.Size(63, 38);
            this.tileEditBack.Style = MetroFramework.MetroColorStyle.Teal;
            this.tileEditBack.TabIndex = 31;
            this.tileEditBack.Text = "Back";
            this.tileEditBack.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tileEditBack.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Bold;
            this.tileEditBack.UseSelectable = true;
            this.tileEditBack.Click += new System.EventHandler(this.tileEditBack_Click_1);
            // 
            // lblSalary
            // 
            this.lblSalary.AutoSize = true;
            this.lblSalary.Location = new System.Drawing.Point(451, 275);
            this.lblSalary.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.Size = new System.Drawing.Size(45, 19);
            this.lblSalary.TabIndex = 28;
            this.lblSalary.Text = "Salary";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Teal;
            this.btnSave.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnSave.Location = new System.Drawing.Point(542, 350);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(87, 45);
            this.btnSave.Style = MetroFramework.MetroColorStyle.Blue;
            this.btnSave.TabIndex = 24;
            this.btnSave.Text = "Save";
            this.btnSave.Theme = MetroFramework.MetroThemeStyle.Light;
            this.btnSave.UseCustomBackColor = true;
            this.btnSave.UseCustomForeColor = true;
            this.btnSave.UseSelectable = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // cmbBlood_Group
            // 
            this.cmbBlood_Group.Enabled = false;
            this.cmbBlood_Group.FormattingEnabled = true;
            this.cmbBlood_Group.ItemHeight = 23;
            this.cmbBlood_Group.Items.AddRange(new object[] {
            "A+",
            "A-",
            "B+",
            "B-",
            "AB+",
            "AB-",
            "O+",
            "O-"});
            this.cmbBlood_Group.Location = new System.Drawing.Point(543, 228);
            this.cmbBlood_Group.Name = "cmbBlood_Group";
            this.cmbBlood_Group.Size = new System.Drawing.Size(200, 29);
            this.cmbBlood_Group.TabIndex = 23;
            this.cmbBlood_Group.UseSelectable = true;
            // 
            // dtJoining_Date
            // 
            this.dtJoining_Date.Enabled = false;
            this.dtJoining_Date.Location = new System.Drawing.Point(543, 148);
            this.dtJoining_Date.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtJoining_Date.Name = "dtJoining_Date";
            this.dtJoining_Date.Size = new System.Drawing.Size(200, 29);
            this.dtJoining_Date.TabIndex = 20;
            // 
            // dtDate_Of_Birth
            // 
            this.dtDate_Of_Birth.Checked = false;
            this.dtDate_Of_Birth.Enabled = false;
            this.dtDate_Of_Birth.Location = new System.Drawing.Point(543, 101);
            this.dtDate_Of_Birth.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtDate_Of_Birth.Name = "dtDate_Of_Birth";
            this.dtDate_Of_Birth.Size = new System.Drawing.Size(200, 29);
            this.dtDate_Of_Birth.TabIndex = 19;
            // 
            // rbGenderFemale
            // 
            this.rbGenderFemale.AutoSize = true;
            this.rbGenderFemale.Enabled = false;
            this.rbGenderFemale.Location = new System.Drawing.Point(671, 64);
            this.rbGenderFemale.Name = "rbGenderFemale";
            this.rbGenderFemale.Size = new System.Drawing.Size(61, 15);
            this.rbGenderFemale.TabIndex = 18;
            this.rbGenderFemale.Text = "Female";
            this.rbGenderFemale.UseSelectable = true;
            // 
            // rbGenderMale
            // 
            this.rbGenderMale.AutoSize = true;
            this.rbGenderMale.Enabled = false;
            this.rbGenderMale.Location = new System.Drawing.Point(542, 64);
            this.rbGenderMale.Name = "rbGenderMale";
            this.rbGenderMale.Size = new System.Drawing.Size(49, 15);
            this.rbGenderMale.TabIndex = 17;
            this.rbGenderMale.Text = "Male";
            this.rbGenderMale.UseSelectable = true;
            // 
            // txtAddPhone
            // 
            // 
            // 
            // 
            this.txtAddPhone.CustomButton.Image = null;
            this.txtAddPhone.CustomButton.Location = new System.Drawing.Point(99, 1);
            this.txtAddPhone.CustomButton.Name = "";
            this.txtAddPhone.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtAddPhone.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtAddPhone.CustomButton.TabIndex = 1;
            this.txtAddPhone.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtAddPhone.CustomButton.UseSelectable = true;
            this.txtAddPhone.CustomButton.Visible = false;
            this.txtAddPhone.Lines = new string[0];
            this.txtAddPhone.Location = new System.Drawing.Point(165, 271);
            this.txtAddPhone.MaxLength = 32767;
            this.txtAddPhone.Name = "txtAddPhone";
            this.txtAddPhone.PasswordChar = '\0';
            this.txtAddPhone.ReadOnly = true;
            this.txtAddPhone.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtAddPhone.SelectedText = "";
            this.txtAddPhone.SelectionLength = 0;
            this.txtAddPhone.SelectionStart = 0;
            this.txtAddPhone.ShortcutsEnabled = true;
            this.txtAddPhone.Size = new System.Drawing.Size(121, 23);
            this.txtAddPhone.TabIndex = 16;
            this.txtAddPhone.UseSelectable = true;
            this.txtAddPhone.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtAddPhone.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtAddEmail
            // 
            // 
            // 
            // 
            this.txtAddEmail.CustomButton.Image = null;
            this.txtAddEmail.CustomButton.Location = new System.Drawing.Point(99, 1);
            this.txtAddEmail.CustomButton.Name = "";
            this.txtAddEmail.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtAddEmail.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtAddEmail.CustomButton.TabIndex = 1;
            this.txtAddEmail.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtAddEmail.CustomButton.UseSelectable = true;
            this.txtAddEmail.CustomButton.Visible = false;
            this.txtAddEmail.Lines = new string[0];
            this.txtAddEmail.Location = new System.Drawing.Point(165, 227);
            this.txtAddEmail.MaxLength = 32767;
            this.txtAddEmail.Name = "txtAddEmail";
            this.txtAddEmail.PasswordChar = '\0';
            this.txtAddEmail.ReadOnly = true;
            this.txtAddEmail.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtAddEmail.SelectedText = "";
            this.txtAddEmail.SelectionLength = 0;
            this.txtAddEmail.SelectionStart = 0;
            this.txtAddEmail.ShortcutsEnabled = true;
            this.txtAddEmail.Size = new System.Drawing.Size(121, 23);
            this.txtAddEmail.TabIndex = 15;
            this.txtAddEmail.UseSelectable = true;
            this.txtAddEmail.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtAddEmail.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtAddAddress
            // 
            // 
            // 
            // 
            this.txtAddAddress.CustomButton.Image = null;
            this.txtAddAddress.CustomButton.Location = new System.Drawing.Point(99, 1);
            this.txtAddAddress.CustomButton.Name = "";
            this.txtAddAddress.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtAddAddress.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtAddAddress.CustomButton.TabIndex = 1;
            this.txtAddAddress.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtAddAddress.CustomButton.UseSelectable = true;
            this.txtAddAddress.CustomButton.Visible = false;
            this.txtAddAddress.Lines = new string[0];
            this.txtAddAddress.Location = new System.Drawing.Point(165, 183);
            this.txtAddAddress.MaxLength = 32767;
            this.txtAddAddress.Name = "txtAddAddress";
            this.txtAddAddress.PasswordChar = '\0';
            this.txtAddAddress.ReadOnly = true;
            this.txtAddAddress.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtAddAddress.SelectedText = "";
            this.txtAddAddress.SelectionLength = 0;
            this.txtAddAddress.SelectionStart = 0;
            this.txtAddAddress.ShortcutsEnabled = true;
            this.txtAddAddress.Size = new System.Drawing.Size(121, 23);
            this.txtAddAddress.TabIndex = 14;
            this.txtAddAddress.UseSelectable = true;
            this.txtAddAddress.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtAddAddress.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtAddName
            // 
            // 
            // 
            // 
            this.txtAddName.CustomButton.Image = null;
            this.txtAddName.CustomButton.Location = new System.Drawing.Point(99, 1);
            this.txtAddName.CustomButton.Name = "";
            this.txtAddName.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtAddName.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtAddName.CustomButton.TabIndex = 1;
            this.txtAddName.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtAddName.CustomButton.UseSelectable = true;
            this.txtAddName.CustomButton.Visible = false;
            this.txtAddName.Lines = new string[0];
            this.txtAddName.Location = new System.Drawing.Point(165, 144);
            this.txtAddName.MaxLength = 32767;
            this.txtAddName.Name = "txtAddName";
            this.txtAddName.PasswordChar = '\0';
            this.txtAddName.ReadOnly = true;
            this.txtAddName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtAddName.SelectedText = "";
            this.txtAddName.SelectionLength = 0;
            this.txtAddName.SelectionStart = 0;
            this.txtAddName.ShortcutsEnabled = true;
            this.txtAddName.Size = new System.Drawing.Size(121, 23);
            this.txtAddName.TabIndex = 12;
            this.txtAddName.UseSelectable = true;
            this.txtAddName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtAddName.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtAddId
            // 
            // 
            // 
            // 
            this.txtAddId.CustomButton.Image = null;
            this.txtAddId.CustomButton.Location = new System.Drawing.Point(99, 1);
            this.txtAddId.CustomButton.Name = "";
            this.txtAddId.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtAddId.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtAddId.CustomButton.TabIndex = 1;
            this.txtAddId.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtAddId.CustomButton.UseSelectable = true;
            this.txtAddId.CustomButton.Visible = false;
            this.txtAddId.Lines = new string[0];
            this.txtAddId.Location = new System.Drawing.Point(165, 105);
            this.txtAddId.MaxLength = 32767;
            this.txtAddId.Name = "txtAddId";
            this.txtAddId.PasswordChar = '\0';
            this.txtAddId.ReadOnly = true;
            this.txtAddId.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtAddId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtAddId.SelectedText = "";
            this.txtAddId.SelectionLength = 0;
            this.txtAddId.SelectionStart = 0;
            this.txtAddId.ShortcutsEnabled = true;
            this.txtAddId.Size = new System.Drawing.Size(121, 23);
            this.txtAddId.TabIndex = 11;
            this.txtAddId.UseSelectable = true;
            this.txtAddId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtAddId.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblBloodGroup
            // 
            this.lblBloodGroup.AutoSize = true;
            this.lblBloodGroup.Location = new System.Drawing.Point(421, 236);
            this.lblBloodGroup.Name = "lblBloodGroup";
            this.lblBloodGroup.Size = new System.Drawing.Size(85, 19);
            this.lblBloodGroup.TabIndex = 10;
            this.lblBloodGroup.Text = "Blood Group";
            // 
            // lblMeritalStatusel1
            // 
            this.lblMeritalStatusel1.AutoSize = true;
            this.lblMeritalStatusel1.Location = new System.Drawing.Point(418, 196);
            this.lblMeritalStatusel1.Name = "lblMeritalStatusel1";
            this.lblMeritalStatusel1.Size = new System.Drawing.Size(88, 19);
            this.lblMeritalStatusel1.TabIndex = 9;
            this.lblMeritalStatusel1.Text = "Marital Status";
            // 
            // lblJoiningDate
            // 
            this.lblJoiningDate.AutoSize = true;
            this.lblJoiningDate.Location = new System.Drawing.Point(422, 152);
            this.lblJoiningDate.Name = "lblJoiningDate";
            this.lblJoiningDate.Size = new System.Drawing.Size(81, 19);
            this.lblJoiningDate.TabIndex = 8;
            this.lblJoiningDate.Text = "Joining Date";
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.Location = new System.Drawing.Point(420, 108);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(84, 19);
            this.lblDateOfBirth.TabIndex = 7;
            this.lblDateOfBirth.Text = "Date of Birth";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(443, 64);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(52, 19);
            this.lblGender.TabIndex = 6;
            this.lblGender.Text = "Gender";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(66, 271);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(46, 19);
            this.lblPhone.TabIndex = 5;
            this.lblPhone.Text = "Phone";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(71, 227);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(41, 19);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(56, 183);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(56, 19);
            this.lblAddress.TabIndex = 3;
            this.lblAddress.Text = "Address";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(66, 144);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(45, 19);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Name";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(88, 105);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(20, 19);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "Id";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Teal;
            this.btnCancel.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnCancel.Location = new System.Drawing.Point(656, 350);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(87, 45);
            this.btnCancel.TabIndex = 25;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseCustomBackColor = true;
            this.btnCancel.UseCustomForeColor = true;
            this.btnCancel.UseSelectable = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtSalary
            // 
            // 
            // 
            // 
            this.txtSalary.CustomButton.Image = null;
            this.txtSalary.CustomButton.Location = new System.Drawing.Point(181, 1);
            this.txtSalary.CustomButton.Margin = new System.Windows.Forms.Padding(2);
            this.txtSalary.CustomButton.Name = "";
            this.txtSalary.CustomButton.Size = new System.Drawing.Size(17, 17);
            this.txtSalary.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtSalary.CustomButton.TabIndex = 1;
            this.txtSalary.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtSalary.CustomButton.UseSelectable = true;
            this.txtSalary.CustomButton.Visible = false;
            this.txtSalary.Lines = new string[0];
            this.txtSalary.Location = new System.Drawing.Point(543, 275);
            this.txtSalary.Margin = new System.Windows.Forms.Padding(2);
            this.txtSalary.MaxLength = 32767;
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.PasswordChar = '\0';
            this.txtSalary.ReadOnly = true;
            this.txtSalary.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSalary.SelectedText = "";
            this.txtSalary.SelectionLength = 0;
            this.txtSalary.SelectionStart = 0;
            this.txtSalary.ShortcutsEnabled = true;
            this.txtSalary.Size = new System.Drawing.Size(199, 19);
            this.txtSalary.TabIndex = 29;
            this.txtSalary.UseSelectable = true;
            this.txtSalary.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtSalary.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // cmbMaritalStatus
            // 
            this.cmbMaritalStatus.FormattingEnabled = true;
            this.cmbMaritalStatus.ItemHeight = 23;
            this.cmbMaritalStatus.Items.AddRange(new object[] {
            "Married",
            "Single",
            "Divorced"});
            this.cmbMaritalStatus.Location = new System.Drawing.Point(543, 188);
            this.cmbMaritalStatus.Margin = new System.Windows.Forms.Padding(2);
            this.cmbMaritalStatus.Name = "cmbMaritalStatus";
            this.cmbMaritalStatus.Size = new System.Drawing.Size(200, 29);
            this.cmbMaritalStatus.TabIndex = 30;
            this.cmbMaritalStatus.UseSelectable = true;
            // 
            // ManageAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(813, 450);
            this.Controls.Add(this.pnlEdit);
            this.Name = "ManageAdmin";
            this.Style = MetroFramework.MetroColorStyle.Teal;
            this.Text = "ManageAdmin";
            this.Load += new System.EventHandler(this.ManageAdmin_Load_1);
            this.pnlEdit.ResumeLayout(false);
            this.pnlEdit.PerformLayout();
            this.pnlGridAdmin.ResumeLayout(false);
            this.pnlGridAdmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmin)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEdit;
        private System.Windows.Forms.Panel pnlGridAdmin;
        private MetroFramework.Controls.MetroTextBox txtSearch;
        private MetroFramework.Controls.MetroTile tileBack;
        private MetroFramework.Controls.MetroLabel lblEmployeeInfo;
        private MetroFramework.Controls.MetroGrid dgvAdmin;
        private System.Windows.Forms.DataGridViewTextBoxColumn AppId;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddName;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddGender;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddDate_Of_Birth;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddJoining_Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddMarital_Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddBlood_Group;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddSalary;
        private MetroFramework.Controls.MetroTile mtEmployeeSearch;
        private MetroFramework.Controls.MetroTile mtEmployeeDelete;
        private MetroFramework.Controls.MetroTile mtEmployeeEdit;
        private MetroFramework.Controls.MetroTile tileEditBack;
        private MetroFramework.Controls.MetroLabel lblSalary;
        private MetroFramework.Controls.MetroButton btnSave;
        private MetroFramework.Controls.MetroComboBox cmbBlood_Group;
        private MetroFramework.Controls.MetroDateTime dtJoining_Date;
        private MetroFramework.Controls.MetroDateTime dtDate_Of_Birth;
        private MetroFramework.Controls.MetroRadioButton rbGenderFemale;
        private MetroFramework.Controls.MetroRadioButton rbGenderMale;
        private MetroFramework.Controls.MetroTextBox txtAddPhone;
        private MetroFramework.Controls.MetroTextBox txtAddEmail;
        private MetroFramework.Controls.MetroTextBox txtAddAddress;
        private MetroFramework.Controls.MetroTextBox txtAddName;
        private MetroFramework.Controls.MetroTextBox txtAddId;
        private MetroFramework.Controls.MetroLabel lblBloodGroup;
        private MetroFramework.Controls.MetroLabel lblMeritalStatusel1;
        private MetroFramework.Controls.MetroLabel lblJoiningDate;
        private MetroFramework.Controls.MetroLabel lblDateOfBirth;
        private MetroFramework.Controls.MetroLabel lblGender;
        private MetroFramework.Controls.MetroLabel lblPhone;
        private MetroFramework.Controls.MetroLabel lblEmail;
        private MetroFramework.Controls.MetroLabel lblAddress;
        private MetroFramework.Controls.MetroLabel lblName;
        private MetroFramework.Controls.MetroLabel lblId;
        private MetroFramework.Controls.MetroButton btnCancel;
        private MetroFramework.Controls.MetroTextBox txtSalary;
        private MetroFramework.Controls.MetroComboBox cmbMaritalStatus;
    }
}