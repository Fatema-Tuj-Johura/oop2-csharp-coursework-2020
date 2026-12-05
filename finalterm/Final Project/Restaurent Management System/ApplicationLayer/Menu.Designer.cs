namespace Restaurent_Management_System.ApplicationLayer
{
    partial class Menu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMenuManage = new MetroFramework.Controls.MetroPanel();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.txtSearch = new MetroFramework.Controls.MetroTextBox();
            this.tileBack = new MetroFramework.Controls.MetroTile();
            this.pnlAddMenu = new MetroFramework.Controls.MetroPanel();
            this.txtMenuPrice = new MetroFramework.Controls.MetroTextBox();
            this.lblPrice = new MetroFramework.Controls.MetroLabel();
            this.cmbMenuCategory = new MetroFramework.Controls.MetroComboBox();
            this.lblCatagory = new MetroFramework.Controls.MetroLabel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.tileSave = new MetroFramework.Controls.MetroTile();
            this.txtMenuName = new MetroFramework.Controls.MetroTextBox();
            this.txtMenuId = new MetroFramework.Controls.MetroTextBox();
            this.lblName = new MetroFramework.Controls.MetroLabel();
            this.lblId = new MetroFramework.Controls.MetroLabel();
            this.dgvMenu = new MetroFramework.Controls.MetroGrid();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddMenuName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Catagory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tileSearch = new MetroFramework.Controls.MetroTile();
            this.tileDelete = new MetroFramework.Controls.MetroTile();
            this.pnlMenuManage.SuspendLayout();
            this.pnlAddMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMenuManage
            // 
            this.pnlMenuManage.Controls.Add(this.metroLabel2);
            this.pnlMenuManage.Controls.Add(this.txtSearch);
            this.pnlMenuManage.Controls.Add(this.tileBack);
            this.pnlMenuManage.Controls.Add(this.pnlAddMenu);
            this.pnlMenuManage.Controls.Add(this.dgvMenu);
            this.pnlMenuManage.Controls.Add(this.tileSearch);
            this.pnlMenuManage.Controls.Add(this.tileDelete);
            this.pnlMenuManage.HorizontalScrollbarBarColor = true;
            this.pnlMenuManage.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlMenuManage.HorizontalScrollbarSize = 10;
            this.pnlMenuManage.Location = new System.Drawing.Point(0, 5);
            this.pnlMenuManage.Name = "pnlMenuManage";
            this.pnlMenuManage.Size = new System.Drawing.Size(800, 443);
            this.pnlMenuManage.TabIndex = 1;
            this.pnlMenuManage.VerticalScrollbarBarColor = true;
            this.pnlMenuManage.VerticalScrollbarHighlightOnWheel = false;
            this.pnlMenuManage.VerticalScrollbarSize = 10;
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel2.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.metroLabel2.Location = new System.Drawing.Point(492, 67);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(61, 25);
            this.metroLabel2.TabIndex = 17;
            this.metroLabel2.Text = "Menu";
            // 
            // txtSearch
            // 
            // 
            // 
            // 
            this.txtSearch.CustomButton.Image = null;
            this.txtSearch.CustomButton.Location = new System.Drawing.Point(105, 1);
            this.txtSearch.CustomButton.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearch.CustomButton.Name = "";
            this.txtSearch.CustomButton.Size = new System.Drawing.Size(17, 17);
            this.txtSearch.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtSearch.CustomButton.TabIndex = 1;
            this.txtSearch.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtSearch.CustomButton.UseSelectable = true;
            this.txtSearch.CustomButton.Visible = false;
            this.txtSearch.Lines = new string[0];
            this.txtSearch.Location = new System.Drawing.Point(584, 27);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearch.MaxLength = 32767;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PasswordChar = '\0';
            this.txtSearch.PromptText = "Search by name";
            this.txtSearch.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSearch.SelectedText = "";
            this.txtSearch.SelectionLength = 0;
            this.txtSearch.SelectionStart = 0;
            this.txtSearch.ShortcutsEnabled = true;
            this.txtSearch.Size = new System.Drawing.Size(123, 19);
            this.txtSearch.TabIndex = 16;
            this.txtSearch.UseSelectable = true;
            this.txtSearch.WaterMark = "Search by name";
            this.txtSearch.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtSearch.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // tileBack
            // 
            this.tileBack.ActiveControl = null;
            this.tileBack.Location = new System.Drawing.Point(21, 13);
            this.tileBack.Name = "tileBack";
            this.tileBack.Size = new System.Drawing.Size(63, 38);
            this.tileBack.Style = MetroFramework.MetroColorStyle.Orange;
            this.tileBack.TabIndex = 15;
            this.tileBack.Text = "Back";
            this.tileBack.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tileBack.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Bold;
            this.tileBack.UseSelectable = true;
            this.tileBack.Click += new System.EventHandler(this.tileBack_Click_1);
            // 
            // pnlAddMenu
            // 
            this.pnlAddMenu.Controls.Add(this.txtMenuPrice);
            this.pnlAddMenu.Controls.Add(this.lblPrice);
            this.pnlAddMenu.Controls.Add(this.cmbMenuCategory);
            this.pnlAddMenu.Controls.Add(this.lblCatagory);
            this.pnlAddMenu.Controls.Add(this.metroLabel1);
            this.pnlAddMenu.Controls.Add(this.tileSave);
            this.pnlAddMenu.Controls.Add(this.txtMenuName);
            this.pnlAddMenu.Controls.Add(this.txtMenuId);
            this.pnlAddMenu.Controls.Add(this.lblName);
            this.pnlAddMenu.Controls.Add(this.lblId);
            this.pnlAddMenu.HorizontalScrollbarBarColor = true;
            this.pnlAddMenu.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlAddMenu.HorizontalScrollbarSize = 10;
            this.pnlAddMenu.Location = new System.Drawing.Point(11, 69);
            this.pnlAddMenu.Name = "pnlAddMenu";
            this.pnlAddMenu.Size = new System.Drawing.Size(270, 374);
            this.pnlAddMenu.TabIndex = 14;
            this.pnlAddMenu.VerticalScrollbarBarColor = true;
            this.pnlAddMenu.VerticalScrollbarHighlightOnWheel = false;
            this.pnlAddMenu.VerticalScrollbarSize = 10;
            // 
            // txtMenuPrice
            // 
            // 
            // 
            // 
            this.txtMenuPrice.CustomButton.Image = null;
            this.txtMenuPrice.CustomButton.Location = new System.Drawing.Point(153, 1);
            this.txtMenuPrice.CustomButton.Name = "";
            this.txtMenuPrice.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtMenuPrice.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtMenuPrice.CustomButton.TabIndex = 1;
            this.txtMenuPrice.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtMenuPrice.CustomButton.UseSelectable = true;
            this.txtMenuPrice.CustomButton.Visible = false;
            this.txtMenuPrice.Lines = new string[0];
            this.txtMenuPrice.Location = new System.Drawing.Point(83, 227);
            this.txtMenuPrice.MaxLength = 32767;
            this.txtMenuPrice.Name = "txtMenuPrice";
            this.txtMenuPrice.PasswordChar = '\0';
            this.txtMenuPrice.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtMenuPrice.SelectedText = "";
            this.txtMenuPrice.SelectionLength = 0;
            this.txtMenuPrice.SelectionStart = 0;
            this.txtMenuPrice.ShortcutsEnabled = true;
            this.txtMenuPrice.Size = new System.Drawing.Size(175, 23);
            this.txtMenuPrice.TabIndex = 14;
            this.txtMenuPrice.UseSelectable = true;
            this.txtMenuPrice.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtMenuPrice.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblPrice.Location = new System.Drawing.Point(19, 227);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(38, 19);
            this.lblPrice.TabIndex = 13;
            this.lblPrice.Text = "Price";
            // 
            // cmbMenuCategory
            // 
            this.cmbMenuCategory.FormattingEnabled = true;
            this.cmbMenuCategory.ItemHeight = 23;
            this.cmbMenuCategory.Items.AddRange(new object[] {
            "Appetizer",
            "Main Course",
            "Dessert",
            "Beverages"});
            this.cmbMenuCategory.Location = new System.Drawing.Point(83, 133);
            this.cmbMenuCategory.Name = "cmbMenuCategory";
            this.cmbMenuCategory.Size = new System.Drawing.Size(175, 29);
            this.cmbMenuCategory.TabIndex = 12;
            this.cmbMenuCategory.UseSelectable = true;
            // 
            // lblCatagory
            // 
            this.lblCatagory.AutoSize = true;
            this.lblCatagory.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblCatagory.Location = new System.Drawing.Point(7, 137);
            this.lblCatagory.Name = "lblCatagory";
            this.lblCatagory.Size = new System.Drawing.Size(65, 19);
            this.lblCatagory.TabIndex = 11;
            this.lblCatagory.Text = "Catagory";
            // 
            // metroLabel1
            // 
            this.metroLabel1.AllowDrop = true;
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.metroLabel1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.metroLabel1.Location = new System.Drawing.Point(45, 31);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(169, 25);
            this.metroLabel1.TabIndex = 10;
            this.metroLabel1.Text = "Enter Information ";
            // 
            // tileSave
            // 
            this.tileSave.ActiveControl = null;
            this.tileSave.Location = new System.Drawing.Point(116, 285);
            this.tileSave.Name = "tileSave";
            this.tileSave.Size = new System.Drawing.Size(53, 41);
            this.tileSave.Style = MetroFramework.MetroColorStyle.Orange;
            this.tileSave.TabIndex = 8;
            this.tileSave.Text = "Save";
            this.tileSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tileSave.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Bold;
            this.tileSave.UseSelectable = true;
            this.tileSave.Click += new System.EventHandler(this.tileSave_Click_1);
            // 
            // txtMenuName
            // 
            // 
            // 
            // 
            this.txtMenuName.CustomButton.Image = null;
            this.txtMenuName.CustomButton.Location = new System.Drawing.Point(153, 1);
            this.txtMenuName.CustomButton.Name = "";
            this.txtMenuName.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtMenuName.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtMenuName.CustomButton.TabIndex = 1;
            this.txtMenuName.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtMenuName.CustomButton.UseSelectable = true;
            this.txtMenuName.CustomButton.Visible = false;
            this.txtMenuName.Lines = new string[0];
            this.txtMenuName.Location = new System.Drawing.Point(83, 181);
            this.txtMenuName.MaxLength = 32767;
            this.txtMenuName.Name = "txtMenuName";
            this.txtMenuName.PasswordChar = '\0';
            this.txtMenuName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtMenuName.SelectedText = "";
            this.txtMenuName.SelectionLength = 0;
            this.txtMenuName.SelectionStart = 0;
            this.txtMenuName.ShortcutsEnabled = true;
            this.txtMenuName.Size = new System.Drawing.Size(175, 23);
            this.txtMenuName.TabIndex = 6;
            this.txtMenuName.UseSelectable = true;
            this.txtMenuName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtMenuName.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtMenuId
            // 
            // 
            // 
            // 
            this.txtMenuId.CustomButton.Image = null;
            this.txtMenuId.CustomButton.Location = new System.Drawing.Point(153, 1);
            this.txtMenuId.CustomButton.Name = "";
            this.txtMenuId.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtMenuId.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtMenuId.CustomButton.TabIndex = 1;
            this.txtMenuId.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtMenuId.CustomButton.UseSelectable = true;
            this.txtMenuId.CustomButton.Visible = false;
            this.txtMenuId.Enabled = false;
            this.txtMenuId.Lines = new string[0];
            this.txtMenuId.Location = new System.Drawing.Point(83, 93);
            this.txtMenuId.MaxLength = 32767;
            this.txtMenuId.Name = "txtMenuId";
            this.txtMenuId.PasswordChar = '\0';
            this.txtMenuId.ReadOnly = true;
            this.txtMenuId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtMenuId.SelectedText = "";
            this.txtMenuId.SelectionLength = 0;
            this.txtMenuId.SelectionStart = 0;
            this.txtMenuId.ShortcutsEnabled = true;
            this.txtMenuId.Size = new System.Drawing.Size(175, 23);
            this.txtMenuId.TabIndex = 5;
            this.txtMenuId.UseSelectable = true;
            this.txtMenuId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtMenuId.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblName.Location = new System.Drawing.Point(18, 181);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(45, 19);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Name";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblId.Location = new System.Drawing.Point(28, 93);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(21, 19);
            this.lblId.TabIndex = 2;
            this.lblId.Text = "Id";
            // 
            // dgvMenu
            // 
            this.dgvMenu.AllowUserToAddRows = false;
            this.dgvMenu.AllowUserToDeleteRows = false;
            this.dgvMenu.AllowUserToResizeRows = false;
            this.dgvMenu.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvMenu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMenu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvMenu.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMenu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMenu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.AddMenuName,
            this.Catagory,
            this.Price});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMenu.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvMenu.EnableHeadersVisualStyles = false;
            this.dgvMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvMenu.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvMenu.Location = new System.Drawing.Point(287, 99);
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.ReadOnly = true;
            this.dgvMenu.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMenu.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvMenu.RowHeadersWidth = 51;
            this.dgvMenu.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenu.Size = new System.Drawing.Size(510, 322);
            this.dgvMenu.Style = MetroFramework.MetroColorStyle.Orange;
            this.dgvMenu.TabIndex = 13;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "AppId";
            this.Id.HeaderText = "Id";
            this.Id.MinimumWidth = 6;
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.Width = 125;
            // 
            // AddMenuName
            // 
            this.AddMenuName.DataPropertyName = "Name";
            this.AddMenuName.HeaderText = "Name";
            this.AddMenuName.MinimumWidth = 6;
            this.AddMenuName.Name = "AddMenuName";
            this.AddMenuName.ReadOnly = true;
            this.AddMenuName.Width = 125;
            // 
            // Catagory
            // 
            this.Catagory.DataPropertyName = "Category";
            this.Catagory.HeaderText = "Catagory";
            this.Catagory.MinimumWidth = 6;
            this.Catagory.Name = "Catagory";
            this.Catagory.ReadOnly = true;
            this.Catagory.Width = 125;
            // 
            // Price
            // 
            this.Price.DataPropertyName = "Price";
            this.Price.HeaderText = "Price";
            this.Price.MinimumWidth = 6;
            this.Price.Name = "Price";
            this.Price.ReadOnly = true;
            this.Price.Width = 125;
            // 
            // tileSearch
            // 
            this.tileSearch.ActiveControl = null;
            this.tileSearch.Location = new System.Drawing.Point(505, 14);
            this.tileSearch.Name = "tileSearch";
            this.tileSearch.Size = new System.Drawing.Size(64, 46);
            this.tileSearch.Style = MetroFramework.MetroColorStyle.Orange;
            this.tileSearch.TabIndex = 12;
            this.tileSearch.Text = "Search";
            this.tileSearch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tileSearch.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Bold;
            this.tileSearch.UseSelectable = true;
            this.tileSearch.Click += new System.EventHandler(this.tileSearch_Click_1);
            // 
            // tileDelete
            // 
            this.tileDelete.ActiveControl = null;
            this.tileDelete.Location = new System.Drawing.Point(425, 14);
            this.tileDelete.Name = "tileDelete";
            this.tileDelete.Size = new System.Drawing.Size(63, 46);
            this.tileDelete.Style = MetroFramework.MetroColorStyle.Orange;
            this.tileDelete.TabIndex = 11;
            this.tileDelete.Text = "Delete";
            this.tileDelete.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tileDelete.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Bold;
            this.tileDelete.UseSelectable = true;
            this.tileDelete.Click += new System.EventHandler(this.tileDelete_Click_1);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlMenuManage);
            this.Name = "Menu";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "Menu";
            this.pnlMenuManage.ResumeLayout(false);
            this.pnlMenuManage.PerformLayout();
            this.pnlAddMenu.ResumeLayout(false);
            this.pnlAddMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel pnlMenuManage;
        private MetroFramework.Controls.MetroTextBox txtSearch;
        private MetroFramework.Controls.MetroTile tileBack;
        private MetroFramework.Controls.MetroPanel pnlAddMenu;
        private MetroFramework.Controls.MetroTextBox txtMenuPrice;
        private MetroFramework.Controls.MetroLabel lblPrice;
        private MetroFramework.Controls.MetroComboBox cmbMenuCategory;
        private MetroFramework.Controls.MetroLabel lblCatagory;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroTile tileSave;
        private MetroFramework.Controls.MetroTextBox txtMenuName;
        private MetroFramework.Controls.MetroTextBox txtMenuId;
        private MetroFramework.Controls.MetroLabel lblName;
        private MetroFramework.Controls.MetroLabel lblId;
        private MetroFramework.Controls.MetroGrid dgvMenu;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddMenuName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Catagory;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
        private MetroFramework.Controls.MetroTile tileSearch;
        private MetroFramework.Controls.MetroTile tileDelete;
        private MetroFramework.Controls.MetroLabel metroLabel2;
    }
}