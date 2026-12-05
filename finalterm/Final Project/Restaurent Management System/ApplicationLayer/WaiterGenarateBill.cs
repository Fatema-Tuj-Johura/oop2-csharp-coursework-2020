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
using Restaurent_Management_System.DataLayer;

namespace Restaurent_Management_System.ApplicationLayer
{
    public partial class WaiterGenarateBill : MetroFramework.Forms.MetroForm
    {
        WaiterDashboard md;
        CartRepository cr = new CartRepository();
        FinancialEntity fe = new FinancialEntity();

        public WaiterGenarateBill(WaiterDashboard md)
        {
            InitializeComponent();
            this.md = md;
            PopulateGridView();
        }

        private void PopulateGridView()
        {
            this.dgvOrder.AutoGenerateColumns = false;
            this.dgvOrder.DataSource = cr.GetOrder();
            this.dgvOrder.Refresh();
            this.dgvOrder.ClearSelection();
        }

        public void Clear()
        {
            txtOrderId.Text = "";
            txtTable.Text = "";
            txtBill.Text = "";
        }

        private void tileBack_Click_1(object sender, EventArgs e)
        {
            md.Show();
            this.Close();
        }

        private void btnPay_Click_1(object sender, EventArgs e)
        {
            TableEntity te = new TableEntity();
            fe.OrderId = txtOrderId.Text;
            fe.Bill = float.Parse(txtBill.Text);
            fe.Table = txtTable.Text;
            te.TableId = txtTable.Text;
            fe.Id = cr.AutoLoadFinanceId();
            cr.SaveFinancial(fe);
            cr.UpdateTable2(te);
            
            var u = txtOrderId.Text;
            string query = "update OrderData set Status = 'Paid' where AppId = '" + u + "';";
            int count = DataAccess.ExecuteQuery(query);
            PopulateGridView();
            Clear();
        }

        private void btnChoose_Click_1(object sender, EventArgs e)
        {
            if (this.dgvOrder.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select A Row First");
                return;
            }
            else if (this.dgvOrder.SelectedRows.Count == 1)
            {
                this.txtOrderId.Text = this.dgvOrder.CurrentRow.Cells["OrderId"].Value.ToString();
                this.txtTable.Text = this.dgvOrder.CurrentRow.Cells["Table_Seat"].Value.ToString();
                this.txtBillWthoutTax.Text = cr.BillGenerate(this.dgvOrder.CurrentRow.Cells["OrderId"].Value.ToString());
                float a = float.Parse(this.txtBillWthoutTax.Text);
                this.txtTax.Text = cr.TaxGenerate(a);
                float b = float.Parse(this.txtBillWthoutTax.Text);
                float c = float.Parse(this.txtTax.Text);
                this.txtBill.Text = cr.TotalBill(b, c);
                
                
            }
        }

        private void WaiterGenarateBill_Load_1(object sender, EventArgs e)
        {
            PopulateGridView();
        }
    }
}
