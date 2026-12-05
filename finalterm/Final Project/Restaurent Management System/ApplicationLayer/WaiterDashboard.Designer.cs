namespace Restaurent_Management_System.ApplicationLayer
{
    partial class WaiterDashboard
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
            this.pnlWaiterDashboard = new MetroFramework.Controls.MetroPanel();
            this.mbtnOrderList = new MetroFramework.Controls.MetroButton();
            this.mbtnViewWaiter = new MetroFramework.Controls.MetroButton();
            this.mbtnBillGenerate = new MetroFramework.Controls.MetroButton();
            this.mbtnViewCart = new MetroFramework.Controls.MetroButton();
            this.mbtnMenu = new MetroFramework.Controls.MetroButton();
            this.mbtnOrder = new MetroFramework.Controls.MetroButton();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.lblUserName = new MetroFramework.Controls.MetroLabel();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.mbtnMyProfile = new MetroFramework.Controls.MetroButton();
            this.metroButton2 = new MetroFramework.Controls.MetroButton();
            this.pnlAdminProfile = new MetroFramework.Controls.MetroPanel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.lblAdminBlood_Group = new MetroFramework.Controls.MetroLabel();
            this.txtWaiterBlood_Group = new System.Windows.Forms.TextBox();
            this.lblAdminMarital_Status = new MetroFramework.Controls.MetroLabel();
            this.txtWaiterMaritalStatus = new System.Windows.Forms.TextBox();
            this.lblAdminJoining_Date = new MetroFramework.Controls.MetroLabel();
            this.txtWaiterJoining_Date = new System.Windows.Forms.TextBox();
            this.lblAdminDate_Of_Birth = new MetroFramework.Controls.MetroLabel();
            this.txtWaiterDate_Of_Birth = new System.Windows.Forms.TextBox();
            this.lblAdminGender = new MetroFramework.Controls.MetroLabel();
            this.txtWaiterGender = new System.Windows.Forms.TextBox();
            this.lblAdminEmail = new MetroFramework.Controls.MetroLabel();
            this.txtWaiterEmail = new System.Windows.Forms.TextBox();
            this.lblAdminPhone = new MetroFramework.Controls.MetroLabel();
            this.txtWaiterPhone = new System.Windows.Forms.TextBox();
            this.lblAdminAddress = new MetroFramework.Controls.MetroLabel();
            this.txtWaiterAddress = new System.Windows.Forms.TextBox();
            this.lblAdminName = new MetroFramework.Controls.MetroLabel();
            this.txtWaiterName = new System.Windows.Forms.TextBox();
            this.lblAdminId = new MetroFramework.Controls.MetroLabel();
            this.txtWaiterId = new System.Windows.Forms.TextBox();
            this.btnEdit = new MetroFramework.Controls.MetroButton();
            this.pnlWaiterDashboard.SuspendLayout();
            this.metroPanel1.SuspendLayout();
            this.pnlAdminProfile.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlWaiterDashboard
            // 
            this.pnlWaiterDashboard.Controls.Add(this.mbtnOrderList);
            this.pnlWaiterDashboard.Controls.Add(this.mbtnViewWaiter);
            this.pnlWaiterDashboard.Controls.Add(this.mbtnBillGenerate);
            this.pnlWaiterDashboard.Controls.Add(this.mbtnViewCart);
            this.pnlWaiterDashboard.Controls.Add(this.mbtnMenu);
            this.pnlWaiterDashboard.Controls.Add(this.mbtnOrder);
            this.pnlWaiterDashboard.HorizontalScrollbarBarColor = true;
            this.pnlWaiterDashboard.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlWaiterDashboard.HorizontalScrollbarSize = 10;
            this.pnlWaiterDashboard.Location = new System.Drawing.Point(0, 0);
            this.pnlWaiterDashboard.Name = "pnlWaiterDashboard";
            this.pnlWaiterDashboard.Size = new System.Drawing.Size(554, 444);
            this.pnlWaiterDashboard.TabIndex = 0;
            this.pnlWaiterDashboard.VerticalScrollbarBarColor = true;
            this.pnlWaiterDashboard.VerticalScrollbarHighlightOnWheel = false;
            this.pnlWaiterDashboard.VerticalScrollbarSize = 10;
            // 
            // mbtnOrderList
            // 
            this.mbtnOrderList.BackColor = System.Drawing.Color.DimGray;
            this.mbtnOrderList.FontSize = MetroFramework.MetroButtonSize.Tall;
            this.mbtnOrderList.Highlight = true;
            this.mbtnOrderList.Location = new System.Drawing.Point(56, 292);
            this.mbtnOrderList.Name = "mbtnOrderList";
            this.mbtnOrderList.Size = new System.Drawing.Size(200, 100);
            this.mbtnOrderList.Style = MetroFramework.MetroColorStyle.Black;
            this.mbtnOrderList.TabIndex = 15;
            this.mbtnOrderList.Text = "OrderList";
            this.mbtnOrderList.UseCustomBackColor = true;
            this.mbtnOrderList.UseCustomForeColor = true;
            this.mbtnOrderList.UseSelectable = true;
            this.mbtnOrderList.Click += new System.EventHandler(this.mbtnOrderList_Click);
            // 
            // mbtnViewWaiter
            // 
            this.mbtnViewWaiter.BackColor = System.Drawing.Color.DimGray;
            this.mbtnViewWaiter.FontSize = MetroFramework.MetroButtonSize.Tall;
            this.mbtnViewWaiter.Highlight = true;
            this.mbtnViewWaiter.Location = new System.Drawing.Point(300, 292);
            this.mbtnViewWaiter.Name = "mbtnViewWaiter";
            this.mbtnViewWaiter.Size = new System.Drawing.Size(200, 100);
            this.mbtnViewWaiter.Style = MetroFramework.MetroColorStyle.Black;
            this.mbtnViewWaiter.TabIndex = 14;
            this.mbtnViewWaiter.Text = "View Waiter";
            this.mbtnViewWaiter.UseCustomBackColor = true;
            this.mbtnViewWaiter.UseCustomForeColor = true;
            this.mbtnViewWaiter.UseSelectable = true;
            this.mbtnViewWaiter.Click += new System.EventHandler(this.mbtnViewWaiter_Click);
            // 
            // mbtnBillGenerate
            // 
            this.mbtnBillGenerate.BackColor = System.Drawing.Color.DimGray;
            this.mbtnBillGenerate.FontSize = MetroFramework.MetroButtonSize.Tall;
            this.mbtnBillGenerate.Highlight = true;
            this.mbtnBillGenerate.Location = new System.Drawing.Point(56, 34);
            this.mbtnBillGenerate.Name = "mbtnBillGenerate";
            this.mbtnBillGenerate.Size = new System.Drawing.Size(200, 100);
            this.mbtnBillGenerate.Style = MetroFramework.MetroColorStyle.Black;
            this.mbtnBillGenerate.TabIndex = 13;
            this.mbtnBillGenerate.Text = "Generate Bill";
            this.mbtnBillGenerate.UseCustomBackColor = true;
            this.mbtnBillGenerate.UseCustomForeColor = true;
            this.mbtnBillGenerate.UseSelectable = true;
            this.mbtnBillGenerate.Click += new System.EventHandler(this.mbtnBillGenerate_Click);
            // 
            // mbtnViewCart
            // 
            this.mbtnViewCart.BackColor = System.Drawing.Color.DimGray;
            this.mbtnViewCart.FontSize = MetroFramework.MetroButtonSize.Tall;
            this.mbtnViewCart.Highlight = true;
            this.mbtnViewCart.Location = new System.Drawing.Point(56, 169);
            this.mbtnViewCart.Name = "mbtnViewCart";
            this.mbtnViewCart.Size = new System.Drawing.Size(200, 100);
            this.mbtnViewCart.Style = MetroFramework.MetroColorStyle.Black;
            this.mbtnViewCart.TabIndex = 11;
            this.mbtnViewCart.Text = "View Cart";
            this.mbtnViewCart.UseCustomBackColor = true;
            this.mbtnViewCart.UseCustomForeColor = true;
            this.mbtnViewCart.UseSelectable = true;
            this.mbtnViewCart.Click += new System.EventHandler(this.mbtnViewCart_Click);
            // 
            // mbtnMenu
            // 
            this.mbtnMenu.BackColor = System.Drawing.Color.DimGray;
            this.mbtnMenu.FontSize = MetroFramework.MetroButtonSize.Tall;
            this.mbtnMenu.Highlight = true;
            this.mbtnMenu.Location = new System.Drawing.Point(300, 169);
            this.mbtnMenu.Name = "mbtnMenu";
            this.mbtnMenu.Size = new System.Drawing.Size(200, 100);
            this.mbtnMenu.Style = MetroFramework.MetroColorStyle.Black;
            this.mbtnMenu.TabIndex = 10;
            this.mbtnMenu.Text = "Menu";
            this.mbtnMenu.UseCustomBackColor = true;
            this.mbtnMenu.UseCustomForeColor = true;
            this.mbtnMenu.UseSelectable = true;
            this.mbtnMenu.Click += new System.EventHandler(this.mbtnMenu_Click);
            // 
            // mbtnOrder
            // 
            this.mbtnOrder.BackColor = System.Drawing.Color.DimGray;
            this.mbtnOrder.FontSize = MetroFramework.MetroButtonSize.Tall;
            this.mbtnOrder.Highlight = true;
            this.mbtnOrder.Location = new System.Drawing.Point(300, 34);
            this.mbtnOrder.Name = "mbtnOrder";
            this.mbtnOrder.Size = new System.Drawing.Size(200, 100);
            this.mbtnOrder.Style = MetroFramework.MetroColorStyle.Black;
            this.mbtnOrder.TabIndex = 9;
            this.mbtnOrder.Text = "Take Order";
            this.mbtnOrder.UseCustomBackColor = true;
            this.mbtnOrder.UseCustomForeColor = true;
            this.mbtnOrder.UseSelectable = true;
            this.mbtnOrder.Click += new System.EventHandler(this.mbtnOrder_Click);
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
            this.metroPanel1.Location = new System.Drawing.Point(23, 108);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(197, 229);
            this.metroPanel1.TabIndex = 13;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 10;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblUserName.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblUserName.Location = new System.Drawing.Point(60, 37);
            this.lblUserName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(100, 25);
            this.lblUserName.Style = MetroFramework.MetroColorStyle.Red;
            this.lblUserName.TabIndex = 25;
            this.lblUserName.Text = "UserName";
            this.lblUserName.UseCustomForeColor = true;
            this.lblUserName.UseStyleColors = true;
            // 
            // metroLabel3
            // 
            this.metroLabel3.AutoSize = true;
            this.metroLabel3.BackColor = System.Drawing.Color.Black;
            this.metroLabel3.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel3.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.metroLabel3.Location = new System.Drawing.Point(51, 12);
            this.metroLabel3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(91, 25);
            this.metroLabel3.Style = MetroFramework.MetroColorStyle.Red;
            this.metroLabel3.TabIndex = 26;
            this.metroLabel3.Text = "Welcome";
            this.metroLabel3.UseCustomForeColor = true;
            this.metroLabel3.UseStyleColors = true;
            // 
            // mbtnMyProfile
            // 
            this.mbtnMyProfile.BackColor = System.Drawing.Color.Salmon;
            this.mbtnMyProfile.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.mbtnMyProfile.ForeColor = System.Drawing.Color.Black;
            this.mbtnMyProfile.Highlight = true;
            this.mbtnMyProfile.Location = new System.Drawing.Point(51, 89);
            this.mbtnMyProfile.Name = "mbtnMyProfile";
            this.mbtnMyProfile.Size = new System.Drawing.Size(90, 39);
            this.mbtnMyProfile.Style = MetroFramework.MetroColorStyle.Silver;
            this.mbtnMyProfile.TabIndex = 17;
            this.mbtnMyProfile.Text = "My Profile";
            this.mbtnMyProfile.UseCustomBackColor = true;
            this.mbtnMyProfile.UseCustomForeColor = true;
            this.mbtnMyProfile.UseSelectable = true;
            this.mbtnMyProfile.Click += new System.EventHandler(this.mbtnMyProfile_Click);
            // 
            // metroButton2
            // 
            this.metroButton2.BackColor = System.Drawing.Color.Salmon;
            this.metroButton2.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.metroButton2.ForeColor = System.Drawing.Color.Black;
            this.metroButton2.Highlight = true;
            this.metroButton2.Location = new System.Drawing.Point(51, 153);
            this.metroButton2.Name = "metroButton2";
            this.metroButton2.Size = new System.Drawing.Size(90, 38);
            this.metroButton2.Style = MetroFramework.MetroColorStyle.Silver;
            this.metroButton2.TabIndex = 11;
            this.metroButton2.Text = "Sign Out";
            this.metroButton2.UseCustomBackColor = true;
            this.metroButton2.UseCustomForeColor = true;
            this.metroButton2.UseSelectable = true;
            this.metroButton2.Click += new System.EventHandler(this.metroButton2_Click);
            // 
            // pnlAdminProfile
            // 
            this.pnlAdminProfile.Controls.Add(this.pnlWaiterDashboard);
            this.pnlAdminProfile.Controls.Add(this.metroLabel1);
            this.pnlAdminProfile.Controls.Add(this.txtSalary);
            this.pnlAdminProfile.Controls.Add(this.lblAdminBlood_Group);
            this.pnlAdminProfile.Controls.Add(this.txtWaiterBlood_Group);
            this.pnlAdminProfile.Controls.Add(this.lblAdminMarital_Status);
            this.pnlAdminProfile.Controls.Add(this.txtWaiterMaritalStatus);
            this.pnlAdminProfile.Controls.Add(this.lblAdminJoining_Date);
            this.pnlAdminProfile.Controls.Add(this.txtWaiterJoining_Date);
            this.pnlAdminProfile.Controls.Add(this.lblAdminDate_Of_Birth);
            this.pnlAdminProfile.Controls.Add(this.txtWaiterDate_Of_Birth);
            this.pnlAdminProfile.Controls.Add(this.lblAdminGender);
            this.pnlAdminProfile.Controls.Add(this.txtWaiterGender);
            this.pnlAdminProfile.Controls.Add(this.lblAdminEmail);
            this.pnlAdminProfile.Controls.Add(this.txtWaiterEmail);
            this.pnlAdminProfile.Controls.Add(this.lblAdminPhone);
            this.pnlAdminProfile.Controls.Add(this.txtWaiterPhone);
            this.pnlAdminProfile.Controls.Add(this.lblAdminAddress);
            this.pnlAdminProfile.Controls.Add(this.txtWaiterAddress);
            this.pnlAdminProfile.Controls.Add(this.lblAdminName);
            this.pnlAdminProfile.Controls.Add(this.txtWaiterName);
            this.pnlAdminProfile.Controls.Add(this.lblAdminId);
            this.pnlAdminProfile.Controls.Add(this.txtWaiterId);
            this.pnlAdminProfile.Controls.Add(this.btnEdit);
            this.pnlAdminProfile.HorizontalScrollbarBarColor = true;
            this.pnlAdminProfile.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlAdminProfile.HorizontalScrollbarSize = 10;
            this.pnlAdminProfile.Location = new System.Drawing.Point(238, 6);
            this.pnlAdminProfile.Name = "pnlAdminProfile";
            this.pnlAdminProfile.Size = new System.Drawing.Size(554, 447);
            this.pnlAdminProfile.Style = MetroFramework.MetroColorStyle.Lime;
            this.pnlAdminProfile.TabIndex = 14;
            this.pnlAdminProfile.VerticalScrollbarBarColor = true;
            this.pnlAdminProfile.VerticalScrollbarHighlightOnWheel = false;
            this.pnlAdminProfile.VerticalScrollbarSize = 10;
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.metroLabel1.Location = new System.Drawing.Point(41, 354);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(52, 19);
            this.metroLabel1.TabIndex = 23;
            this.metroLabel1.Text = "Salary";
            // 
            // txtSalary
            // 
            this.txtSalary.Location = new System.Drawing.Point(115, 354);
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.ReadOnly = true;
            this.txtSalary.Size = new System.Drawing.Size(100, 20);
            this.txtSalary.TabIndex = 22;
            // 
            // lblAdminBlood_Group
            // 
            this.lblAdminBlood_Group.AutoSize = true;
            this.lblAdminBlood_Group.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminBlood_Group.Location = new System.Drawing.Point(290, 291);
            this.lblAdminBlood_Group.Name = "lblAdminBlood_Group";
            this.lblAdminBlood_Group.Size = new System.Drawing.Size(95, 19);
            this.lblAdminBlood_Group.TabIndex = 21;
            this.lblAdminBlood_Group.Text = "Blood Group";
            // 
            // txtWaiterBlood_Group
            // 
            this.txtWaiterBlood_Group.Location = new System.Drawing.Point(395, 293);
            this.txtWaiterBlood_Group.Name = "txtWaiterBlood_Group";
            this.txtWaiterBlood_Group.ReadOnly = true;
            this.txtWaiterBlood_Group.Size = new System.Drawing.Size(100, 20);
            this.txtWaiterBlood_Group.TabIndex = 20;
            // 
            // lblAdminMarital_Status
            // 
            this.lblAdminMarital_Status.AutoSize = true;
            this.lblAdminMarital_Status.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminMarital_Status.Location = new System.Drawing.Point(286, 226);
            this.lblAdminMarital_Status.Name = "lblAdminMarital_Status";
            this.lblAdminMarital_Status.Size = new System.Drawing.Size(101, 19);
            this.lblAdminMarital_Status.TabIndex = 19;
            this.lblAdminMarital_Status.Text = "Marital Status";
            // 
            // txtWaiterMaritalStatus
            // 
            this.txtWaiterMaritalStatus.Location = new System.Drawing.Point(395, 228);
            this.txtWaiterMaritalStatus.Name = "txtWaiterMaritalStatus";
            this.txtWaiterMaritalStatus.ReadOnly = true;
            this.txtWaiterMaritalStatus.Size = new System.Drawing.Size(100, 20);
            this.txtWaiterMaritalStatus.TabIndex = 18;
            // 
            // lblAdminJoining_Date
            // 
            this.lblAdminJoining_Date.AutoSize = true;
            this.lblAdminJoining_Date.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminJoining_Date.Location = new System.Drawing.Point(287, 163);
            this.lblAdminJoining_Date.Name = "lblAdminJoining_Date";
            this.lblAdminJoining_Date.Size = new System.Drawing.Size(92, 19);
            this.lblAdminJoining_Date.TabIndex = 17;
            this.lblAdminJoining_Date.Text = "Joining Date";
            // 
            // txtWaiterJoining_Date
            // 
            this.txtWaiterJoining_Date.Location = new System.Drawing.Point(395, 163);
            this.txtWaiterJoining_Date.Name = "txtWaiterJoining_Date";
            this.txtWaiterJoining_Date.ReadOnly = true;
            this.txtWaiterJoining_Date.Size = new System.Drawing.Size(100, 20);
            this.txtWaiterJoining_Date.TabIndex = 16;
            // 
            // lblAdminDate_Of_Birth
            // 
            this.lblAdminDate_Of_Birth.AutoSize = true;
            this.lblAdminDate_Of_Birth.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminDate_Of_Birth.Location = new System.Drawing.Point(285, 96);
            this.lblAdminDate_Of_Birth.Name = "lblAdminDate_Of_Birth";
            this.lblAdminDate_Of_Birth.Size = new System.Drawing.Size(94, 19);
            this.lblAdminDate_Of_Birth.TabIndex = 15;
            this.lblAdminDate_Of_Birth.Text = "Date of Birth";
            // 
            // txtWaiterDate_Of_Birth
            // 
            this.txtWaiterDate_Of_Birth.Location = new System.Drawing.Point(395, 98);
            this.txtWaiterDate_Of_Birth.Name = "txtWaiterDate_Of_Birth";
            this.txtWaiterDate_Of_Birth.ReadOnly = true;
            this.txtWaiterDate_Of_Birth.Size = new System.Drawing.Size(100, 20);
            this.txtWaiterDate_Of_Birth.TabIndex = 14;
            // 
            // lblAdminGender
            // 
            this.lblAdminGender.AutoSize = true;
            this.lblAdminGender.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminGender.Location = new System.Drawing.Point(300, 40);
            this.lblAdminGender.Name = "lblAdminGender";
            this.lblAdminGender.Size = new System.Drawing.Size(58, 19);
            this.lblAdminGender.TabIndex = 13;
            this.lblAdminGender.Text = "Gender";
            // 
            // txtWaiterGender
            // 
            this.txtWaiterGender.Location = new System.Drawing.Point(395, 40);
            this.txtWaiterGender.Name = "txtWaiterGender";
            this.txtWaiterGender.ReadOnly = true;
            this.txtWaiterGender.Size = new System.Drawing.Size(100, 20);
            this.txtWaiterGender.TabIndex = 12;
            // 
            // lblAdminEmail
            // 
            this.lblAdminEmail.AutoSize = true;
            this.lblAdminEmail.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminEmail.Location = new System.Drawing.Point(40, 229);
            this.lblAdminEmail.Name = "lblAdminEmail";
            this.lblAdminEmail.Size = new System.Drawing.Size(45, 19);
            this.lblAdminEmail.TabIndex = 11;
            this.lblAdminEmail.Text = "Email";
            // 
            // txtWaiterEmail
            // 
            this.txtWaiterEmail.Location = new System.Drawing.Point(115, 230);
            this.txtWaiterEmail.Name = "txtWaiterEmail";
            this.txtWaiterEmail.ReadOnly = true;
            this.txtWaiterEmail.Size = new System.Drawing.Size(100, 20);
            this.txtWaiterEmail.TabIndex = 10;
            // 
            // lblAdminPhone
            // 
            this.lblAdminPhone.AutoSize = true;
            this.lblAdminPhone.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminPhone.Location = new System.Drawing.Point(40, 294);
            this.lblAdminPhone.Name = "lblAdminPhone";
            this.lblAdminPhone.Size = new System.Drawing.Size(51, 19);
            this.lblAdminPhone.TabIndex = 9;
            this.lblAdminPhone.Text = "Phone";
            // 
            // txtWaiterPhone
            // 
            this.txtWaiterPhone.Location = new System.Drawing.Point(115, 293);
            this.txtWaiterPhone.Name = "txtWaiterPhone";
            this.txtWaiterPhone.ReadOnly = true;
            this.txtWaiterPhone.Size = new System.Drawing.Size(100, 20);
            this.txtWaiterPhone.TabIndex = 8;
            // 
            // lblAdminAddress
            // 
            this.lblAdminAddress.AutoSize = true;
            this.lblAdminAddress.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminAddress.Location = new System.Drawing.Point(33, 165);
            this.lblAdminAddress.Name = "lblAdminAddress";
            this.lblAdminAddress.Size = new System.Drawing.Size(63, 19);
            this.lblAdminAddress.TabIndex = 7;
            this.lblAdminAddress.Text = "Address";
            // 
            // txtWaiterAddress
            // 
            this.txtWaiterAddress.Location = new System.Drawing.Point(115, 166);
            this.txtWaiterAddress.Name = "txtWaiterAddress";
            this.txtWaiterAddress.ReadOnly = true;
            this.txtWaiterAddress.Size = new System.Drawing.Size(100, 20);
            this.txtWaiterAddress.TabIndex = 6;
            // 
            // lblAdminName
            // 
            this.lblAdminName.AutoSize = true;
            this.lblAdminName.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminName.Location = new System.Drawing.Point(37, 103);
            this.lblAdminName.Name = "lblAdminName";
            this.lblAdminName.Size = new System.Drawing.Size(49, 19);
            this.lblAdminName.TabIndex = 5;
            this.lblAdminName.Text = "Name";
            // 
            // txtWaiterName
            // 
            this.txtWaiterName.Location = new System.Drawing.Point(115, 104);
            this.txtWaiterName.Name = "txtWaiterName";
            this.txtWaiterName.ReadOnly = true;
            this.txtWaiterName.Size = new System.Drawing.Size(100, 20);
            this.txtWaiterName.TabIndex = 4;
            // 
            // lblAdminId
            // 
            this.lblAdminId.AutoSize = true;
            this.lblAdminId.BackColor = System.Drawing.Color.Transparent;
            this.lblAdminId.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblAdminId.Location = new System.Drawing.Point(49, 42);
            this.lblAdminId.Name = "lblAdminId";
            this.lblAdminId.Size = new System.Drawing.Size(22, 19);
            this.lblAdminId.TabIndex = 3;
            this.lblAdminId.Text = "Id";
            // 
            // txtWaiterId
            // 
            this.txtWaiterId.Location = new System.Drawing.Point(115, 40);
            this.txtWaiterId.Name = "txtWaiterId";
            this.txtWaiterId.ReadOnly = true;
            this.txtWaiterId.Size = new System.Drawing.Size(100, 20);
            this.txtWaiterId.TabIndex = 2;
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.DimGray;
            this.btnEdit.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(426, 337);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(69, 48);
            this.btnEdit.TabIndex = 24;
            this.btnEdit.Text = "Update";
            this.btnEdit.UseCustomBackColor = true;
            this.btnEdit.UseCustomForeColor = true;
            this.btnEdit.UseSelectable = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click_1);
            // 
            // WaiterDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(799, 450);
            this.Controls.Add(this.pnlAdminProfile);
            this.Controls.Add(this.metroPanel1);
            this.Name = "WaiterDashboard";
            this.Style = MetroFramework.MetroColorStyle.Silver;
            this.Text = "WaiterDashboard";
            this.pnlWaiterDashboard.ResumeLayout(false);
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel1.PerformLayout();
            this.pnlAdminProfile.ResumeLayout(false);
            this.pnlAdminProfile.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel pnlWaiterDashboard;
        private MetroFramework.Controls.MetroButton mbtnOrder;
        private MetroFramework.Controls.MetroButton mbtnViewCart;
        private MetroFramework.Controls.MetroButton mbtnMenu;
        private MetroFramework.Controls.MetroPanel metroPanel1;
        private MetroFramework.Controls.MetroLabel lblUserName;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroButton mbtnMyProfile;
        private MetroFramework.Controls.MetroButton metroButton2;
        private MetroFramework.Controls.MetroPanel pnlAdminProfile;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private System.Windows.Forms.TextBox txtSalary;
        private MetroFramework.Controls.MetroLabel lblAdminBlood_Group;
        private System.Windows.Forms.TextBox txtWaiterBlood_Group;
        private MetroFramework.Controls.MetroLabel lblAdminMarital_Status;
        private System.Windows.Forms.TextBox txtWaiterMaritalStatus;
        private MetroFramework.Controls.MetroLabel lblAdminJoining_Date;
        private System.Windows.Forms.TextBox txtWaiterJoining_Date;
        private MetroFramework.Controls.MetroLabel lblAdminDate_Of_Birth;
        private System.Windows.Forms.TextBox txtWaiterDate_Of_Birth;
        private MetroFramework.Controls.MetroLabel lblAdminGender;
        private System.Windows.Forms.TextBox txtWaiterGender;
        private MetroFramework.Controls.MetroLabel lblAdminEmail;
        private System.Windows.Forms.TextBox txtWaiterEmail;
        private MetroFramework.Controls.MetroLabel lblAdminPhone;
        private System.Windows.Forms.TextBox txtWaiterPhone;
        private MetroFramework.Controls.MetroLabel lblAdminAddress;
        private System.Windows.Forms.TextBox txtWaiterAddress;
        private MetroFramework.Controls.MetroLabel lblAdminName;
        private System.Windows.Forms.TextBox txtWaiterName;
        private MetroFramework.Controls.MetroLabel lblAdminId;
        private System.Windows.Forms.TextBox txtWaiterId;
        private MetroFramework.Controls.MetroButton btnEdit;
        private MetroFramework.Controls.MetroButton mbtnBillGenerate;
        private MetroFramework.Controls.MetroButton mbtnViewWaiter;
        private MetroFramework.Controls.MetroButton mbtnOrderList;
    }
}