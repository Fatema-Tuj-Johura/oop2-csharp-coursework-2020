namespace Restaurent_Management_System.ApplicationLayer
{
    partial class ChefDashboard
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
            this.pnlChefDashboard = new MetroFramework.Controls.MetroPanel();
            this.mbtnMenu = new MetroFramework.Controls.MetroButton();
            this.mbtnOrderList = new MetroFramework.Controls.MetroButton();
            this.pnlChefProfile = new MetroFramework.Controls.MetroPanel();
            this.dtJoining_Date = new MetroFramework.Controls.MetroDateTime();
            this.dtDate_Of_Birth = new MetroFramework.Controls.MetroDateTime();
            this.lblAdminBlood_Group = new MetroFramework.Controls.MetroLabel();
            this.txtChefBlood_Group = new System.Windows.Forms.TextBox();
            this.lblAdminMarital_Status = new MetroFramework.Controls.MetroLabel();
            this.txtChefMaritalStatus = new System.Windows.Forms.TextBox();
            this.lblAdminJoining_Date = new MetroFramework.Controls.MetroLabel();
            this.lblAdminDate_Of_Birth = new MetroFramework.Controls.MetroLabel();
            this.lblAdminGender = new MetroFramework.Controls.MetroLabel();
            this.txtChefGender = new System.Windows.Forms.TextBox();
            this.lblAdminEmail = new MetroFramework.Controls.MetroLabel();
            this.txtChefEmail = new System.Windows.Forms.TextBox();
            this.lblAdminPhone = new MetroFramework.Controls.MetroLabel();
            this.txtChefPhone = new System.Windows.Forms.TextBox();
            this.lblAdminAddress = new MetroFramework.Controls.MetroLabel();
            this.txtChefAddress = new System.Windows.Forms.TextBox();
            this.lblAdminName = new MetroFramework.Controls.MetroLabel();
            this.txtChefName = new System.Windows.Forms.TextBox();
            this.lblAdminId = new MetroFramework.Controls.MetroLabel();
            this.txtChefId = new System.Windows.Forms.TextBox();
            this.btnChefUpdate = new MetroFramework.Controls.MetroButton();
            this.lblSalary = new MetroFramework.Controls.MetroLabel();
            this.txtChefSalary = new System.Windows.Forms.TextBox();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.lblUserName = new MetroFramework.Controls.MetroLabel();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.mbtnMyProfile = new MetroFramework.Controls.MetroButton();
            this.metroButton2 = new MetroFramework.Controls.MetroButton();
            this.pnlChefDashboard.SuspendLayout();
            this.pnlChefProfile.SuspendLayout();
            this.metroPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlChefDashboard
            // 
            this.pnlChefDashboard.Controls.Add(this.mbtnMenu);
            this.pnlChefDashboard.Controls.Add(this.mbtnOrderList);
            this.pnlChefDashboard.HorizontalScrollbarBarColor = true;
            this.pnlChefDashboard.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlChefDashboard.HorizontalScrollbarSize = 10;
            this.pnlChefDashboard.Location = new System.Drawing.Point(0, 0);
            this.pnlChefDashboard.Name = "pnlChefDashboard";
            this.pnlChefDashboard.Size = new System.Drawing.Size(517, 444);
            this.pnlChefDashboard.TabIndex = 0;
            this.pnlChefDashboard.VerticalScrollbarBarColor = true;
            this.pnlChefDashboard.VerticalScrollbarHighlightOnWheel = false;
            this.pnlChefDashboard.VerticalScrollbarSize = 10;
            // 
            // mbtnMenu
            // 
            this.mbtnMenu.BackColor = System.Drawing.Color.Peru;
            this.mbtnMenu.FontSize = MetroFramework.MetroButtonSize.Tall;
            this.mbtnMenu.Highlight = true;
            this.mbtnMenu.Location = new System.Drawing.Point(141, 229);
            this.mbtnMenu.Name = "mbtnMenu";
            this.mbtnMenu.Size = new System.Drawing.Size(230, 120);
            this.mbtnMenu.Style = MetroFramework.MetroColorStyle.Black;
            this.mbtnMenu.TabIndex = 3;
            this.mbtnMenu.Text = "Menu";
            this.mbtnMenu.UseCustomBackColor = true;
            this.mbtnMenu.UseCustomForeColor = true;
            this.mbtnMenu.UseSelectable = true;
            this.mbtnMenu.Click += new System.EventHandler(this.mbtnMenu_Click);
            // 
            // mbtnOrderList
            // 
            this.mbtnOrderList.BackColor = System.Drawing.Color.IndianRed;
            this.mbtnOrderList.FontSize = MetroFramework.MetroButtonSize.Tall;
            this.mbtnOrderList.Highlight = true;
            this.mbtnOrderList.Location = new System.Drawing.Point(141, 80);
            this.mbtnOrderList.Name = "mbtnOrderList";
            this.mbtnOrderList.Size = new System.Drawing.Size(230, 120);
            this.mbtnOrderList.Style = MetroFramework.MetroColorStyle.Black;
            this.mbtnOrderList.TabIndex = 2;
            this.mbtnOrderList.Text = "OrderList";
            this.mbtnOrderList.UseCustomBackColor = true;
            this.mbtnOrderList.UseCustomForeColor = true;
            this.mbtnOrderList.UseSelectable = true;
            this.mbtnOrderList.Click += new System.EventHandler(this.mbtnOrderList_Click);
            // 
            // pnlChefProfile
            // 
            this.pnlChefProfile.Controls.Add(this.pnlChefDashboard);
            this.pnlChefProfile.Controls.Add(this.dtJoining_Date);
            this.pnlChefProfile.Controls.Add(this.dtDate_Of_Birth);
            this.pnlChefProfile.Controls.Add(this.lblAdminBlood_Group);
            this.pnlChefProfile.Controls.Add(this.txtChefBlood_Group);
            this.pnlChefProfile.Controls.Add(this.lblAdminMarital_Status);
            this.pnlChefProfile.Controls.Add(this.txtChefMaritalStatus);
            this.pnlChefProfile.Controls.Add(this.lblAdminJoining_Date);
            this.pnlChefProfile.Controls.Add(this.lblAdminDate_Of_Birth);
            this.pnlChefProfile.Controls.Add(this.lblAdminGender);
            this.pnlChefProfile.Controls.Add(this.txtChefGender);
            this.pnlChefProfile.Controls.Add(this.lblAdminEmail);
            this.pnlChefProfile.Controls.Add(this.txtChefEmail);
            this.pnlChefProfile.Controls.Add(this.lblAdminPhone);
            this.pnlChefProfile.Controls.Add(this.txtChefPhone);
            this.pnlChefProfile.Controls.Add(this.lblAdminAddress);
            this.pnlChefProfile.Controls.Add(this.txtChefAddress);
            this.pnlChefProfile.Controls.Add(this.lblAdminName);
            this.pnlChefProfile.Controls.Add(this.txtChefName);
            this.pnlChefProfile.Controls.Add(this.lblAdminId);
            this.pnlChefProfile.Controls.Add(this.txtChefId);
            this.pnlChefProfile.Controls.Add(this.btnChefUpdate);
            this.pnlChefProfile.Controls.Add(this.lblSalary);
            this.pnlChefProfile.Controls.Add(this.txtChefSalary);
            this.pnlChefProfile.HorizontalScrollbarBarColor = true;
            this.pnlChefProfile.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlChefProfile.HorizontalScrollbarSize = 10;
            this.pnlChefProfile.Location = new System.Drawing.Point(273, 4);
            this.pnlChefProfile.Name = "pnlChefProfile";
            this.pnlChefProfile.Size = new System.Drawing.Size(517, 444);
            this.pnlChefProfile.Style = MetroFramework.MetroColorStyle.Lime;
            this.pnlChefProfile.TabIndex = 11;
            this.pnlChefProfile.VerticalScrollbarBarColor = true;
            this.pnlChefProfile.VerticalScrollbarHighlightOnWheel = false;
            this.pnlChefProfile.VerticalScrollbarSize = 10;
            // 
            // dtJoining_Date
            // 
            this.dtJoining_Date.Location = new System.Drawing.Point(378, 171);
            this.dtJoining_Date.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtJoining_Date.Name = "dtJoining_Date";
            this.dtJoining_Date.Size = new System.Drawing.Size(100, 29);
            this.dtJoining_Date.TabIndex = 28;
            // 
            // dtDate_Of_Birth
            // 
            this.dtDate_Of_Birth.Location = new System.Drawing.Point(378, 107);
            this.dtDate_Of_Birth.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtDate_Of_Birth.Name = "dtDate_Of_Birth";
            this.dtDate_Of_Birth.Size = new System.Drawing.Size(100, 29);
            this.dtDate_Of_Birth.TabIndex = 27;
            // 
            // lblAdminBlood_Group
            // 
            this.lblAdminBlood_Group.AutoSize = true;
            this.lblAdminBlood_Group.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminBlood_Group.Location = new System.Drawing.Point(271, 303);
            this.lblAdminBlood_Group.Name = "lblAdminBlood_Group";
            this.lblAdminBlood_Group.Size = new System.Drawing.Size(95, 19);
            this.lblAdminBlood_Group.TabIndex = 21;
            this.lblAdminBlood_Group.Text = "Blood Group";
            // 
            // txtChefBlood_Group
            // 
            this.txtChefBlood_Group.Location = new System.Drawing.Point(378, 305);
            this.txtChefBlood_Group.Name = "txtChefBlood_Group";
            this.txtChefBlood_Group.ReadOnly = true;
            this.txtChefBlood_Group.Size = new System.Drawing.Size(100, 20);
            this.txtChefBlood_Group.TabIndex = 20;
            // 
            // lblAdminMarital_Status
            // 
            this.lblAdminMarital_Status.AutoSize = true;
            this.lblAdminMarital_Status.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminMarital_Status.Location = new System.Drawing.Point(268, 238);
            this.lblAdminMarital_Status.Name = "lblAdminMarital_Status";
            this.lblAdminMarital_Status.Size = new System.Drawing.Size(101, 19);
            this.lblAdminMarital_Status.TabIndex = 19;
            this.lblAdminMarital_Status.Text = "Marital Status";
            // 
            // txtChefMaritalStatus
            // 
            this.txtChefMaritalStatus.Location = new System.Drawing.Point(378, 240);
            this.txtChefMaritalStatus.Name = "txtChefMaritalStatus";
            this.txtChefMaritalStatus.ReadOnly = true;
            this.txtChefMaritalStatus.Size = new System.Drawing.Size(100, 20);
            this.txtChefMaritalStatus.TabIndex = 18;
            // 
            // lblAdminJoining_Date
            // 
            this.lblAdminJoining_Date.AutoSize = true;
            this.lblAdminJoining_Date.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminJoining_Date.Location = new System.Drawing.Point(271, 175);
            this.lblAdminJoining_Date.Name = "lblAdminJoining_Date";
            this.lblAdminJoining_Date.Size = new System.Drawing.Size(92, 19);
            this.lblAdminJoining_Date.TabIndex = 17;
            this.lblAdminJoining_Date.Text = "Joining Date";
            // 
            // lblAdminDate_Of_Birth
            // 
            this.lblAdminDate_Of_Birth.AutoSize = true;
            this.lblAdminDate_Of_Birth.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminDate_Of_Birth.Location = new System.Drawing.Point(271, 114);
            this.lblAdminDate_Of_Birth.Name = "lblAdminDate_Of_Birth";
            this.lblAdminDate_Of_Birth.Size = new System.Drawing.Size(94, 19);
            this.lblAdminDate_Of_Birth.TabIndex = 15;
            this.lblAdminDate_Of_Birth.Text = "Date of Birth";
            // 
            // lblAdminGender
            // 
            this.lblAdminGender.AutoSize = true;
            this.lblAdminGender.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminGender.Location = new System.Drawing.Point(288, 52);
            this.lblAdminGender.Name = "lblAdminGender";
            this.lblAdminGender.Size = new System.Drawing.Size(58, 19);
            this.lblAdminGender.TabIndex = 13;
            this.lblAdminGender.Text = "Gender";
            // 
            // txtChefGender
            // 
            this.txtChefGender.Location = new System.Drawing.Point(378, 52);
            this.txtChefGender.Name = "txtChefGender";
            this.txtChefGender.ReadOnly = true;
            this.txtChefGender.Size = new System.Drawing.Size(100, 20);
            this.txtChefGender.TabIndex = 12;
            // 
            // lblAdminEmail
            // 
            this.lblAdminEmail.AutoSize = true;
            this.lblAdminEmail.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminEmail.Location = new System.Drawing.Point(44, 238);
            this.lblAdminEmail.Name = "lblAdminEmail";
            this.lblAdminEmail.Size = new System.Drawing.Size(45, 19);
            this.lblAdminEmail.TabIndex = 11;
            this.lblAdminEmail.Text = "Email";
            // 
            // txtChefEmail
            // 
            this.txtChefEmail.Location = new System.Drawing.Point(122, 241);
            this.txtChefEmail.Name = "txtChefEmail";
            this.txtChefEmail.ReadOnly = true;
            this.txtChefEmail.Size = new System.Drawing.Size(100, 20);
            this.txtChefEmail.TabIndex = 10;
            // 
            // lblAdminPhone
            // 
            this.lblAdminPhone.AutoSize = true;
            this.lblAdminPhone.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminPhone.Location = new System.Drawing.Point(44, 297);
            this.lblAdminPhone.Name = "lblAdminPhone";
            this.lblAdminPhone.Size = new System.Drawing.Size(51, 19);
            this.lblAdminPhone.TabIndex = 9;
            this.lblAdminPhone.Text = "Phone";
            // 
            // txtChefPhone
            // 
            this.txtChefPhone.Location = new System.Drawing.Point(122, 297);
            this.txtChefPhone.Name = "txtChefPhone";
            this.txtChefPhone.ReadOnly = true;
            this.txtChefPhone.Size = new System.Drawing.Size(100, 20);
            this.txtChefPhone.TabIndex = 8;
            // 
            // lblAdminAddress
            // 
            this.lblAdminAddress.AutoSize = true;
            this.lblAdminAddress.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminAddress.Location = new System.Drawing.Point(36, 180);
            this.lblAdminAddress.Name = "lblAdminAddress";
            this.lblAdminAddress.Size = new System.Drawing.Size(63, 19);
            this.lblAdminAddress.TabIndex = 7;
            this.lblAdminAddress.Text = "Address";
            // 
            // txtChefAddress
            // 
            this.txtChefAddress.Location = new System.Drawing.Point(122, 178);
            this.txtChefAddress.Name = "txtChefAddress";
            this.txtChefAddress.ReadOnly = true;
            this.txtChefAddress.Size = new System.Drawing.Size(100, 20);
            this.txtChefAddress.TabIndex = 6;
            // 
            // lblAdminName
            // 
            this.lblAdminName.AutoSize = true;
            this.lblAdminName.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminName.Location = new System.Drawing.Point(41, 114);
            this.lblAdminName.Name = "lblAdminName";
            this.lblAdminName.Size = new System.Drawing.Size(49, 19);
            this.lblAdminName.TabIndex = 5;
            this.lblAdminName.Text = "Name";
            // 
            // txtChefName
            // 
            this.txtChefName.Location = new System.Drawing.Point(122, 115);
            this.txtChefName.Name = "txtChefName";
            this.txtChefName.ReadOnly = true;
            this.txtChefName.Size = new System.Drawing.Size(100, 20);
            this.txtChefName.TabIndex = 4;
            // 
            // lblAdminId
            // 
            this.lblAdminId.AutoSize = true;
            this.lblAdminId.BackColor = System.Drawing.Color.Transparent;
            this.lblAdminId.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminId.Location = new System.Drawing.Point(56, 53);
            this.lblAdminId.Name = "lblAdminId";
            this.lblAdminId.Size = new System.Drawing.Size(22, 19);
            this.lblAdminId.TabIndex = 3;
            this.lblAdminId.Text = "Id";
            // 
            // txtChefId
            // 
            this.txtChefId.Location = new System.Drawing.Point(122, 52);
            this.txtChefId.Name = "txtChefId";
            this.txtChefId.ReadOnly = true;
            this.txtChefId.Size = new System.Drawing.Size(100, 20);
            this.txtChefId.TabIndex = 2;
            // 
            // btnChefUpdate
            // 
            this.btnChefUpdate.BackColor = System.Drawing.Color.DimGray;
            this.btnChefUpdate.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnChefUpdate.ForeColor = System.Drawing.Color.White;
            this.btnChefUpdate.Location = new System.Drawing.Point(408, 350);
            this.btnChefUpdate.Margin = new System.Windows.Forms.Padding(2);
            this.btnChefUpdate.Name = "btnChefUpdate";
            this.btnChefUpdate.Size = new System.Drawing.Size(70, 43);
            this.btnChefUpdate.TabIndex = 22;
            this.btnChefUpdate.Text = "Update";
            this.btnChefUpdate.UseCustomBackColor = true;
            this.btnChefUpdate.UseCustomForeColor = true;
            this.btnChefUpdate.UseSelectable = true;
            this.btnChefUpdate.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // lblSalary
            // 
            this.lblSalary.AccessibleName = "lblSalary";
            this.lblSalary.AutoSize = true;
            this.lblSalary.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblSalary.Location = new System.Drawing.Point(45, 351);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.Size = new System.Drawing.Size(52, 19);
            this.lblSalary.TabIndex = 24;
            this.lblSalary.Text = "Salary";
            // 
            // txtChefSalary
            // 
            this.txtChefSalary.AcceptsReturn = true;
            this.txtChefSalary.AccessibleName = "";
            this.txtChefSalary.Location = new System.Drawing.Point(122, 350);
            this.txtChefSalary.Name = "txtChefSalary";
            this.txtChefSalary.ReadOnly = true;
            this.txtChefSalary.Size = new System.Drawing.Size(100, 20);
            this.txtChefSalary.TabIndex = 23;
            // 
            // metroPanel1
            // 
            this.metroPanel1.Controls.Add(this.lblUserName);
            this.metroPanel1.Controls.Add(this.metroLabel3);
            this.metroPanel1.Controls.Add(this.mbtnMyProfile);
            this.metroPanel1.Controls.Add(this.metroButton2);
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 10;
            this.metroPanel1.Location = new System.Drawing.Point(38, 84);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(197, 261);
            this.metroPanel1.TabIndex = 14;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 10;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblUserName.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblUserName.Location = new System.Drawing.Point(60, 45);
            this.lblUserName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(100, 25);
            this.lblUserName.Style = MetroFramework.MetroColorStyle.Silver;
            this.lblUserName.TabIndex = 25;
            this.lblUserName.Text = "UserName";
            this.lblUserName.UseStyleColors = true;
            // 
            // metroLabel3
            // 
            this.metroLabel3.AutoSize = true;
            this.metroLabel3.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel3.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.metroLabel3.Location = new System.Drawing.Point(48, 20);
            this.metroLabel3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(91, 25);
            this.metroLabel3.Style = MetroFramework.MetroColorStyle.Silver;
            this.metroLabel3.TabIndex = 26;
            this.metroLabel3.Text = "Welcome";
            this.metroLabel3.UseStyleColors = true;
            // 
            // mbtnMyProfile
            // 
            this.mbtnMyProfile.BackColor = System.Drawing.Color.Tomato;
            this.mbtnMyProfile.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.mbtnMyProfile.ForeColor = System.Drawing.Color.Black;
            this.mbtnMyProfile.Highlight = true;
            this.mbtnMyProfile.Location = new System.Drawing.Point(40, 106);
            this.mbtnMyProfile.Name = "mbtnMyProfile";
            this.mbtnMyProfile.Size = new System.Drawing.Size(120, 46);
            this.mbtnMyProfile.Style = MetroFramework.MetroColorStyle.Black;
            this.mbtnMyProfile.TabIndex = 17;
            this.mbtnMyProfile.Text = "My Profile";
            this.mbtnMyProfile.UseCustomBackColor = true;
            this.mbtnMyProfile.UseCustomForeColor = true;
            this.mbtnMyProfile.UseSelectable = true;
            this.mbtnMyProfile.Click += new System.EventHandler(this.mbtnMyProfile_Click);
            // 
            // metroButton2
            // 
            this.metroButton2.BackColor = System.Drawing.Color.MediumOrchid;
            this.metroButton2.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.metroButton2.ForeColor = System.Drawing.Color.Black;
            this.metroButton2.Highlight = true;
            this.metroButton2.Location = new System.Drawing.Point(40, 176);
            this.metroButton2.Name = "metroButton2";
            this.metroButton2.Size = new System.Drawing.Size(120, 46);
            this.metroButton2.Style = MetroFramework.MetroColorStyle.Black;
            this.metroButton2.TabIndex = 11;
            this.metroButton2.Text = "Sign Out";
            this.metroButton2.UseCustomBackColor = true;
            this.metroButton2.UseCustomForeColor = true;
            this.metroButton2.UseSelectable = true;
            this.metroButton2.Click += new System.EventHandler(this.metroButton2_Click);
            // 
            // ChefDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(798, 450);
            this.Controls.Add(this.metroPanel1);
            this.Controls.Add(this.pnlChefProfile);
            this.Name = "ChefDashboard";
            this.Style = MetroFramework.MetroColorStyle.Silver;
            this.Text = "ChefDashboard";
            this.pnlChefDashboard.ResumeLayout(false);
            this.pnlChefProfile.ResumeLayout(false);
            this.pnlChefProfile.PerformLayout();
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel pnlChefDashboard;
        private MetroFramework.Controls.MetroPanel pnlChefProfile;
        private MetroFramework.Controls.MetroLabel lblAdminBlood_Group;
        private System.Windows.Forms.TextBox txtChefBlood_Group;
        private MetroFramework.Controls.MetroLabel lblAdminMarital_Status;
        private System.Windows.Forms.TextBox txtChefMaritalStatus;
        private MetroFramework.Controls.MetroLabel lblAdminJoining_Date;
        private MetroFramework.Controls.MetroLabel lblAdminDate_Of_Birth;
        private MetroFramework.Controls.MetroLabel lblAdminGender;
        private System.Windows.Forms.TextBox txtChefGender;
        private MetroFramework.Controls.MetroLabel lblAdminEmail;
        private System.Windows.Forms.TextBox txtChefEmail;
        private MetroFramework.Controls.MetroLabel lblAdminPhone;
        private System.Windows.Forms.TextBox txtChefPhone;
        private MetroFramework.Controls.MetroLabel lblAdminAddress;
        private System.Windows.Forms.TextBox txtChefAddress;
        private MetroFramework.Controls.MetroLabel lblAdminName;
        private System.Windows.Forms.TextBox txtChefName;
        private MetroFramework.Controls.MetroLabel lblAdminId;
        private System.Windows.Forms.TextBox txtChefId;
        private MetroFramework.Controls.MetroButton btnChefUpdate;
        private MetroFramework.Controls.MetroLabel lblSalary;
        private System.Windows.Forms.TextBox txtChefSalary;
        private MetroFramework.Controls.MetroPanel metroPanel1;
        private MetroFramework.Controls.MetroLabel lblUserName;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroButton mbtnMyProfile;
        private MetroFramework.Controls.MetroButton metroButton2;
        private MetroFramework.Controls.MetroButton mbtnOrderList;
        private MetroFramework.Controls.MetroButton mbtnMenu;
        private MetroFramework.Controls.MetroDateTime dtDate_Of_Birth;
        private MetroFramework.Controls.MetroDateTime dtJoining_Date;
    }
}