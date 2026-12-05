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

namespace Restaurent_Management_System.ApplicationLayer
{
    public partial class ViewCart : MetroFramework.Forms.MetroForm
    {
        WaiterDashboard wd;
        CartRepository cr = new CartRepository();

        public ViewCart(WaiterDashboard wd)
        {
            InitializeComponent();
            this.wd = wd;

        }

        private void PopulateGridView()
        {
            this.dgvCart.AutoGenerateColumns = false;
            this.dgvCart.DataSource = cr.GetCart();
            this.dgvCart.Refresh();
            this.dgvCart.ClearSelection();
        }

        private void tileBack_Click(object sender, EventArgs e)
        {
            wd.Show();
            this.Close();
        }

        private void mtConfirm_Click_1(object sender, EventArgs e)
        {
            cr.InitiateOrder();
            cr.ClearCart();
            PopulateGridView();
            MessageBox.Show("Order added successfully");
        }

        private void tileDispose_Click_1(object sender, EventArgs e)
        {
            if (this.dgvCart.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select Table First");
                return;
            }
            else
            {

                TableEntity te = new TableEntity();
                te.TableId = this.dgvCart.CurrentRow.Cells["Table"].Value.ToString();
                cr.UpdateTable2(te);
                cr.ClearCart();
                PopulateGridView();
            }
        }

        private void mtDelete_Click_1(object sender, EventArgs e)
        {
            if (this.dgvCart.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select A Row First");
                return;
            }
            if (MessageBox.Show("Are You Sure?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            string appid = this.dgvCart.CurrentRow.Cells["Id"].Value.ToString();
            bool decision = cr.Delete(appid);

            if (decision)
            {
                MessageBox.Show("Delete Confirmed.");
                this.PopulateGridView();
            }
            else
                MessageBox.Show("Invalid Id.");

            PopulateGridView();
        }

        private void ViewCart_Load_1(object sender, EventArgs e)
        {
            PopulateGridView();
        }
    }
}
