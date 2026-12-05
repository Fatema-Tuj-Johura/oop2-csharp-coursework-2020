namespace Restaurent_Management_System.ApplicationLayer
{
    partial class LoginPage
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
            this.mbtnLogin = new MetroFramework.Controls.MetroButton();
            this.ckbShowPassword = new MetroFramework.Controls.MetroCheckBox();
            this.txtLoginId = new MetroFramework.Controls.MetroTextBox();
            this.txtLoginPassword = new MetroFramework.Controls.MetroTextBox();
            this.mbtnClear = new MetroFramework.Controls.MetroButton();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.metroPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // mbtnLogin
            // 
            this.mbtnLogin.BackColor = System.Drawing.Color.Crimson;
            this.mbtnLogin.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.mbtnLogin.ForeColor = System.Drawing.Color.White;
            this.mbtnLogin.Location = new System.Drawing.Point(115, 195);
            this.mbtnLogin.Name = "mbtnLogin";
            this.mbtnLogin.Size = new System.Drawing.Size(75, 30);
            this.mbtnLogin.TabIndex = 9;
            this.mbtnLogin.Text = "Login";
            this.mbtnLogin.UseCustomBackColor = true;
            this.mbtnLogin.UseCustomForeColor = true;
            this.mbtnLogin.UseSelectable = true;
            this.mbtnLogin.UseStyleColors = true;
            this.mbtnLogin.Click += new System.EventHandler(this.mbtnLogin_Click);
            // 
            // ckbShowPassword
            // 
            this.ckbShowPassword.AutoSize = true;
            this.ckbShowPassword.BackColor = System.Drawing.Color.Transparent;
            this.ckbShowPassword.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.ckbShowPassword.Location = new System.Drawing.Point(170, 161);
            this.ckbShowPassword.Name = "ckbShowPassword";
            this.ckbShowPassword.Size = new System.Drawing.Size(105, 15);
            this.ckbShowPassword.TabIndex = 6;
            this.ckbShowPassword.Text = "Show Password";
            this.ckbShowPassword.UseCustomBackColor = true;
            this.ckbShowPassword.UseCustomForeColor = true;
            this.ckbShowPassword.UseSelectable = true;
            this.ckbShowPassword.CheckedChanged += new System.EventHandler(this.ckbShowPassword_CheckedChanged_1);
            // 
            // txtLoginId
            // 
            // 
            // 
            // 
            this.txtLoginId.CustomButton.Image = null;
            this.txtLoginId.CustomButton.Location = new System.Drawing.Point(136, 1);
            this.txtLoginId.CustomButton.Name = "";
            this.txtLoginId.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtLoginId.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtLoginId.CustomButton.TabIndex = 1;
            this.txtLoginId.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtLoginId.CustomButton.UseSelectable = true;
            this.txtLoginId.CustomButton.Visible = false;
            this.txtLoginId.Lines = new string[0];
            this.txtLoginId.Location = new System.Drawing.Point(115, 88);
            this.txtLoginId.MaxLength = 32767;
            this.txtLoginId.Name = "txtLoginId";
            this.txtLoginId.PasswordChar = '\0';
            this.txtLoginId.PromptText = "Enter Login ID";
            this.txtLoginId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLoginId.SelectedText = "";
            this.txtLoginId.SelectionLength = 0;
            this.txtLoginId.SelectionStart = 0;
            this.txtLoginId.ShortcutsEnabled = true;
            this.txtLoginId.Size = new System.Drawing.Size(160, 25);
            this.txtLoginId.TabIndex = 7;
            this.txtLoginId.UseSelectable = true;
            this.txtLoginId.WaterMark = "Enter Login ID";
            this.txtLoginId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtLoginId.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtLoginPassword
            // 
            // 
            // 
            // 
            this.txtLoginPassword.CustomButton.Image = null;
            this.txtLoginPassword.CustomButton.Location = new System.Drawing.Point(136, 1);
            this.txtLoginPassword.CustomButton.Name = "";
            this.txtLoginPassword.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtLoginPassword.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtLoginPassword.CustomButton.TabIndex = 1;
            this.txtLoginPassword.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtLoginPassword.CustomButton.UseSelectable = true;
            this.txtLoginPassword.CustomButton.Visible = false;
            this.txtLoginPassword.Lines = new string[0];
            this.txtLoginPassword.Location = new System.Drawing.Point(115, 125);
            this.txtLoginPassword.MaxLength = 32767;
            this.txtLoginPassword.Name = "txtLoginPassword";
            this.txtLoginPassword.PasswordChar = '\0';
            this.txtLoginPassword.PromptText = "Enter password";
            this.txtLoginPassword.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLoginPassword.SelectedText = "";
            this.txtLoginPassword.SelectionLength = 0;
            this.txtLoginPassword.SelectionStart = 0;
            this.txtLoginPassword.ShortcutsEnabled = true;
            this.txtLoginPassword.Size = new System.Drawing.Size(160, 25);
            this.txtLoginPassword.TabIndex = 8;
            this.txtLoginPassword.UseSelectable = true;
            this.txtLoginPassword.WaterMark = "Enter password";
            this.txtLoginPassword.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtLoginPassword.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // mbtnClear
            // 
            this.mbtnClear.BackColor = System.Drawing.Color.Orchid;
            this.mbtnClear.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.mbtnClear.ForeColor = System.Drawing.Color.White;
            this.mbtnClear.Location = new System.Drawing.Point(200, 195);
            this.mbtnClear.Name = "mbtnClear";
            this.mbtnClear.Size = new System.Drawing.Size(75, 30);
            this.mbtnClear.TabIndex = 10;
            this.mbtnClear.Text = "Clear";
            this.mbtnClear.UseCustomBackColor = true;
            this.mbtnClear.UseCustomForeColor = true;
            this.mbtnClear.UseSelectable = true;
            this.mbtnClear.UseStyleColors = true;
            this.mbtnClear.Click += new System.EventHandler(this.mbtnClear_Click_1);
            // 
            // metroPanel1
            // 
            this.metroPanel1.Controls.Add(this.metroLabel1);
            this.metroPanel1.Controls.Add(this.mbtnClear);
            this.metroPanel1.Controls.Add(this.txtLoginPassword);
            this.metroPanel1.Controls.Add(this.txtLoginId);
            this.metroPanel1.Controls.Add(this.ckbShowPassword);
            this.metroPanel1.Controls.Add(this.mbtnLogin);
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 10;
            this.metroPanel1.Location = new System.Drawing.Point(1, 5);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(394, 277);
            this.metroPanel1.TabIndex = 6;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 10;
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.metroLabel1.Location = new System.Drawing.Point(43, 46);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(303, 19);
            this.metroLabel1.TabIndex = 11;
            this.metroLabel1.Text = "Please Enter Your ID and Password to Log In";
            // 
            // LoginPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(399, 287);
            this.Controls.Add(this.metroPanel1);
            this.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Name = "LoginPage";
            this.Text = "Form1";
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroButton mbtnLogin;
        private MetroFramework.Controls.MetroCheckBox ckbShowPassword;
        private MetroFramework.Controls.MetroTextBox txtLoginId;
        private MetroFramework.Controls.MetroTextBox txtLoginPassword;
        private MetroFramework.Controls.MetroButton mbtnClear;
        private MetroFramework.Controls.MetroPanel metroPanel1;
        private MetroFramework.Controls.MetroLabel metroLabel1;
    }
}