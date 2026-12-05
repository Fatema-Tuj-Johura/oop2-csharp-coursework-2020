namespace Restaurent_Management_System.ApplicationLayer
{
    partial class WaiterGenarateBill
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
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.btnChoose = new MetroFramework.Controls.MetroButton();
            this.dgvOrder = new MetroFramework.Controls.MetroGrid();
            this.OrderId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FoodName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Table_Seat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metroPanel2 = new MetroFramework.Controls.MetroPanel();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.txtBillWthoutTax = new MetroFramework.Controls.MetroTextBox();
            this.txtTax = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.btnPay = new MetroFramework.Controls.MetroButton();
            this.tileBack = new MetroFramework.Controls.MetroTile();
            this.txtBill = new MetroFramework.Controls.MetroTextBox();
            this.lblBill = new MetroFramework.Controls.MetroLabel();
            this.txtOrderId = new MetroFramework.Controls.MetroTextBox();
            this.txtTable = new MetroFramework.Controls.MetroTextBox();
            this.lblOrderId = new MetroFramework.Controls.MetroLabel();
            this.lblTable = new MetroFramework.Controls.MetroLabel();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.metroPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).BeginInit();
            this.metroPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // metroPanel1
            // 
            this.metroPanel1.Controls.Add(this.metroLabel3);
            this.metroPanel1.Controls.Add(this.btnChoose);
            this.metroPanel1.Controls.Add(this.dgvOrder);
            this.metroPanel1.Controls.Add(this.metroPanel2);
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 10;
            this.metroPanel1.Location = new System.Drawing.Point(-1, 5);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(788, 444);
            this.metroPanel1.TabIndex = 1;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 10;
            // 
            // btnChoose
            // 
            this.btnChoose.BackColor = System.Drawing.Color.Sienna;
            this.btnChoose.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnChoose.ForeColor = System.Drawing.Color.White;
            this.btnChoose.Location = new System.Drawing.Point(692, 387);
            this.btnChoose.Margin = new System.Windows.Forms.Padding(2);
            this.btnChoose.Name = "btnChoose";
            this.btnChoose.Size = new System.Drawing.Size(62, 38);
            this.btnChoose.TabIndex = 4;
            this.btnChoose.Text = "Choose";
            this.btnChoose.UseCustomBackColor = true;
            this.btnChoose.UseCustomForeColor = true;
            this.btnChoose.UseSelectable = true;
            this.btnChoose.Click += new System.EventHandler(this.btnChoose_Click_1);
            // 
            // dgvOrder
            // 
            this.dgvOrder.AllowUserToAddRows = false;
            this.dgvOrder.AllowUserToDeleteRows = false;
            this.dgvOrder.AllowUserToResizeRows = false;
            this.dgvOrder.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvOrder.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOrder.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvOrder.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrder.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOrder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrder.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.OrderId,
            this.FoodName,
            this.Table_Seat,
            this.Quantity,
            this.Price});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOrder.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOrder.EnableHeadersVisualStyles = false;
            this.dgvOrder.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvOrder.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvOrder.Location = new System.Drawing.Point(236, 44);
            this.dgvOrder.Name = "dgvOrder";
            this.dgvOrder.ReadOnly = true;
            this.dgvOrder.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrder.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvOrder.RowHeadersWidth = 51;
            this.dgvOrder.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvOrder.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrder.Size = new System.Drawing.Size(543, 323);
            this.dgvOrder.Style = MetroFramework.MetroColorStyle.Brown;
            this.dgvOrder.TabIndex = 3;
            // 
            // OrderId
            // 
            this.OrderId.DataPropertyName = "AppId";
            this.OrderId.HeaderText = "Id";
            this.OrderId.MinimumWidth = 6;
            this.OrderId.Name = "OrderId";
            this.OrderId.ReadOnly = true;
            this.OrderId.Width = 125;
            // 
            // FoodName
            // 
            this.FoodName.DataPropertyName = "Item";
            this.FoodName.HeaderText = "Item";
            this.FoodName.MinimumWidth = 6;
            this.FoodName.Name = "FoodName";
            this.FoodName.ReadOnly = true;
            this.FoodName.Width = 125;
            // 
            // Table_Seat
            // 
            this.Table_Seat.DataPropertyName = "Table_Seat";
            this.Table_Seat.HeaderText = "Table";
            this.Table_Seat.MinimumWidth = 6;
            this.Table_Seat.Name = "Table_Seat";
            this.Table_Seat.ReadOnly = true;
            this.Table_Seat.Width = 125;
            // 
            // Quantity
            // 
            this.Quantity.DataPropertyName = "Quantity";
            this.Quantity.HeaderText = "Quantity";
            this.Quantity.MinimumWidth = 6;
            this.Quantity.Name = "Quantity";
            this.Quantity.ReadOnly = true;
            this.Quantity.Width = 125;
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
            // metroPanel2
            // 
            this.metroPanel2.Controls.Add(this.metroLabel2);
            this.metroPanel2.Controls.Add(this.txtBillWthoutTax);
            this.metroPanel2.Controls.Add(this.txtTax);
            this.metroPanel2.Controls.Add(this.metroLabel1);
            this.metroPanel2.Controls.Add(this.btnPay);
            this.metroPanel2.Controls.Add(this.tileBack);
            this.metroPanel2.Controls.Add(this.txtBill);
            this.metroPanel2.Controls.Add(this.lblBill);
            this.metroPanel2.Controls.Add(this.txtOrderId);
            this.metroPanel2.Controls.Add(this.txtTable);
            this.metroPanel2.Controls.Add(this.lblOrderId);
            this.metroPanel2.Controls.Add(this.lblTable);
            this.metroPanel2.HorizontalScrollbarBarColor = true;
            this.metroPanel2.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel2.HorizontalScrollbarSize = 10;
            this.metroPanel2.Location = new System.Drawing.Point(1, 3);
            this.metroPanel2.Name = "metroPanel2";
            this.metroPanel2.Size = new System.Drawing.Size(227, 444);
            this.metroPanel2.TabIndex = 2;
            this.metroPanel2.VerticalScrollbarBarColor = true;
            this.metroPanel2.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel2.VerticalScrollbarSize = 10;
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel2.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel2.Location = new System.Drawing.Point(11, 333);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(76, 25);
            this.metroLabel2.TabIndex = 21;
            this.metroLabel2.Text = "Total Bill";
            // 
            // txtBillWthoutTax
            // 
            // 
            // 
            // 
            this.txtBillWthoutTax.CustomButton.Image = null;
            this.txtBillWthoutTax.CustomButton.Location = new System.Drawing.Point(95, 1);
            this.txtBillWthoutTax.CustomButton.Name = "";
            this.txtBillWthoutTax.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtBillWthoutTax.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBillWthoutTax.CustomButton.TabIndex = 1;
            this.txtBillWthoutTax.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBillWthoutTax.CustomButton.UseSelectable = true;
            this.txtBillWthoutTax.CustomButton.Visible = false;
            this.txtBillWthoutTax.Lines = new string[0];
            this.txtBillWthoutTax.Location = new System.Drawing.Point(92, 205);
            this.txtBillWthoutTax.MaxLength = 32767;
            this.txtBillWthoutTax.Name = "txtBillWthoutTax";
            this.txtBillWthoutTax.PasswordChar = '\0';
            this.txtBillWthoutTax.ReadOnly = true;
            this.txtBillWthoutTax.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBillWthoutTax.SelectedText = "";
            this.txtBillWthoutTax.SelectionLength = 0;
            this.txtBillWthoutTax.SelectionStart = 0;
            this.txtBillWthoutTax.ShortcutsEnabled = true;
            this.txtBillWthoutTax.Size = new System.Drawing.Size(117, 23);
            this.txtBillWthoutTax.TabIndex = 20;
            this.txtBillWthoutTax.UseSelectable = true;
            this.txtBillWthoutTax.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBillWthoutTax.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtTax
            // 
            // 
            // 
            // 
            this.txtTax.CustomButton.Image = null;
            this.txtTax.CustomButton.Location = new System.Drawing.Point(95, 1);
            this.txtTax.CustomButton.Name = "";
            this.txtTax.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtTax.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtTax.CustomButton.TabIndex = 1;
            this.txtTax.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtTax.CustomButton.UseSelectable = true;
            this.txtTax.CustomButton.Visible = false;
            this.txtTax.Lines = new string[0];
            this.txtTax.Location = new System.Drawing.Point(92, 269);
            this.txtTax.MaxLength = 32767;
            this.txtTax.Name = "txtTax";
            this.txtTax.PasswordChar = '\0';
            this.txtTax.ReadOnly = true;
            this.txtTax.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtTax.SelectedText = "";
            this.txtTax.SelectionLength = 0;
            this.txtTax.SelectionStart = 0;
            this.txtTax.ShortcutsEnabled = true;
            this.txtTax.Size = new System.Drawing.Size(117, 23);
            this.txtTax.TabIndex = 19;
            this.txtTax.UseSelectable = true;
            this.txtTax.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtTax.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel1.Location = new System.Drawing.Point(10, 268);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(81, 25);
            this.metroLabel1.TabIndex = 18;
            this.metroLabel1.Text = "Tax(15%)";
            // 
            // btnPay
            // 
            this.btnPay.BackColor = System.Drawing.Color.Sienna;
            this.btnPay.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnPay.ForeColor = System.Drawing.Color.White;
            this.btnPay.Location = new System.Drawing.Point(77, 384);
            this.btnPay.Margin = new System.Windows.Forms.Padding(2);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(62, 38);
            this.btnPay.TabIndex = 17;
            this.btnPay.Text = "Pay";
            this.btnPay.UseCustomBackColor = true;
            this.btnPay.UseCustomForeColor = true;
            this.btnPay.UseSelectable = true;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click_1);
            // 
            // tileBack
            // 
            this.tileBack.ActiveControl = null;
            this.tileBack.Location = new System.Drawing.Point(18, 11);
            this.tileBack.Name = "tileBack";
            this.tileBack.Size = new System.Drawing.Size(57, 47);
            this.tileBack.Style = MetroFramework.MetroColorStyle.Brown;
            this.tileBack.TabIndex = 16;
            this.tileBack.Text = "Back";
            this.tileBack.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tileBack.TileImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tileBack.TileTextFontWeight = MetroFramework.MetroTileTextWeight.Regular;
            this.tileBack.UseSelectable = true;
            this.tileBack.Click += new System.EventHandler(this.tileBack_Click_1);
            // 
            // txtBill
            // 
            // 
            // 
            // 
            this.txtBill.CustomButton.Image = null;
            this.txtBill.CustomButton.Location = new System.Drawing.Point(95, 1);
            this.txtBill.CustomButton.Name = "";
            this.txtBill.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtBill.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBill.CustomButton.TabIndex = 1;
            this.txtBill.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBill.CustomButton.UseSelectable = true;
            this.txtBill.CustomButton.Visible = false;
            this.txtBill.Lines = new string[0];
            this.txtBill.Location = new System.Drawing.Point(92, 336);
            this.txtBill.MaxLength = 32767;
            this.txtBill.Name = "txtBill";
            this.txtBill.PasswordChar = '\0';
            this.txtBill.ReadOnly = true;
            this.txtBill.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBill.SelectedText = "";
            this.txtBill.SelectionLength = 0;
            this.txtBill.SelectionStart = 0;
            this.txtBill.ShortcutsEnabled = true;
            this.txtBill.Size = new System.Drawing.Size(117, 23);
            this.txtBill.TabIndex = 7;
            this.txtBill.UseSelectable = true;
            this.txtBill.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBill.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblBill
            // 
            this.lblBill.AutoSize = true;
            this.lblBill.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblBill.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblBill.Location = new System.Drawing.Point(32, 203);
            this.lblBill.Name = "lblBill";
            this.lblBill.Size = new System.Drawing.Size(34, 25);
            this.lblBill.TabIndex = 6;
            this.lblBill.Text = "Bill";
            // 
            // txtOrderId
            // 
            // 
            // 
            // 
            this.txtOrderId.CustomButton.Image = null;
            this.txtOrderId.CustomButton.Location = new System.Drawing.Point(95, 1);
            this.txtOrderId.CustomButton.Name = "";
            this.txtOrderId.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtOrderId.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtOrderId.CustomButton.TabIndex = 1;
            this.txtOrderId.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtOrderId.CustomButton.UseSelectable = true;
            this.txtOrderId.CustomButton.Visible = false;
            this.txtOrderId.Lines = new string[0];
            this.txtOrderId.Location = new System.Drawing.Point(92, 143);
            this.txtOrderId.MaxLength = 32767;
            this.txtOrderId.Name = "txtOrderId";
            this.txtOrderId.PasswordChar = '\0';
            this.txtOrderId.ReadOnly = true;
            this.txtOrderId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtOrderId.SelectedText = "";
            this.txtOrderId.SelectionLength = 0;
            this.txtOrderId.SelectionStart = 0;
            this.txtOrderId.ShortcutsEnabled = true;
            this.txtOrderId.Size = new System.Drawing.Size(117, 23);
            this.txtOrderId.TabIndex = 5;
            this.txtOrderId.UseSelectable = true;
            this.txtOrderId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtOrderId.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtTable
            // 
            // 
            // 
            // 
            this.txtTable.CustomButton.Image = null;
            this.txtTable.CustomButton.Location = new System.Drawing.Point(95, 1);
            this.txtTable.CustomButton.Name = "";
            this.txtTable.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtTable.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtTable.CustomButton.TabIndex = 1;
            this.txtTable.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtTable.CustomButton.UseSelectable = true;
            this.txtTable.CustomButton.Visible = false;
            this.txtTable.Lines = new string[0];
            this.txtTable.Location = new System.Drawing.Point(92, 79);
            this.txtTable.MaxLength = 32767;
            this.txtTable.Name = "txtTable";
            this.txtTable.PasswordChar = '\0';
            this.txtTable.ReadOnly = true;
            this.txtTable.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtTable.SelectedText = "";
            this.txtTable.SelectionLength = 0;
            this.txtTable.SelectionStart = 0;
            this.txtTable.ShortcutsEnabled = true;
            this.txtTable.Size = new System.Drawing.Size(117, 23);
            this.txtTable.TabIndex = 4;
            this.txtTable.UseSelectable = true;
            this.txtTable.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtTable.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblOrderId
            // 
            this.lblOrderId.AutoSize = true;
            this.lblOrderId.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblOrderId.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblOrderId.Location = new System.Drawing.Point(11, 142);
            this.lblOrderId.Name = "lblOrderId";
            this.lblOrderId.Size = new System.Drawing.Size(79, 25);
            this.lblOrderId.TabIndex = 3;
            this.lblOrderId.Text = "Order Id";
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTable.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblTable.Location = new System.Drawing.Point(23, 78);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(52, 25);
            this.lblTable.TabIndex = 2;
            this.lblTable.Text = "Table";
            // 
            // metroLabel3
            // 
            this.metroLabel3.AutoSize = true;
            this.metroLabel3.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel3.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.metroLabel3.Location = new System.Drawing.Point(427, 15);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(133, 25);
            this.metroLabel3.TabIndex = 5;
            this.metroLabel3.Text = "Served Orders";
            // 
            // WaiterGenarateBill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.metroPanel1);
            this.Name = "WaiterGenarateBill";
            this.Style = MetroFramework.MetroColorStyle.Brown;
            this.Text = "WaiterGenarateBill";
            this.Load += new System.EventHandler(this.WaiterGenarateBill_Load_1);
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).EndInit();
            this.metroPanel2.ResumeLayout(false);
            this.metroPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel metroPanel1;
        private MetroFramework.Controls.MetroButton btnChoose;
        private MetroFramework.Controls.MetroGrid dgvOrder;
        private System.Windows.Forms.DataGridViewTextBoxColumn OrderId;
        private System.Windows.Forms.DataGridViewTextBoxColumn FoodName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Table_Seat;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
        private MetroFramework.Controls.MetroPanel metroPanel2;
        private MetroFramework.Controls.MetroButton btnPay;
        private MetroFramework.Controls.MetroTile tileBack;
        private MetroFramework.Controls.MetroTextBox txtBill;
        private MetroFramework.Controls.MetroLabel lblBill;
        private MetroFramework.Controls.MetroTextBox txtOrderId;
        private MetroFramework.Controls.MetroTextBox txtTable;
        private MetroFramework.Controls.MetroLabel lblOrderId;
        private MetroFramework.Controls.MetroLabel lblTable;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private MetroFramework.Controls.MetroTextBox txtBillWthoutTax;
        private MetroFramework.Controls.MetroTextBox txtTax;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroLabel metroLabel3;
    }
}