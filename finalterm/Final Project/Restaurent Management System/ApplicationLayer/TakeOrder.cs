using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Restaurent_Management_System.ApplicationLayer;
using Restaurent_Management_System.DataLayer;
using Restaurent_Management_System.RepositoryLayer;
using Restaurent_Management_System.EntityLayer;

namespace Restaurent_Management_System.ApplicationLayer
{
    public partial class TakeOrder : MetroFramework.Forms.MetroForm
    {
        CartRepository cr = new CartRepository();
        CartEntity ce = new CartEntity();
        MenuRepository mepo = new MenuRepository();


        WaiterDashboard wd;
        public TakeOrder(WaiterDashboard wd)
        {
            InitializeComponent();
            this.wd = wd;
            AutoCartAppId();
        }

        private void Clear()
        {
            txtItem.Text = "";
            txtPrice.Text = "";
            cmbQuantity.Text = "";
            //txtTable.Text = "";
        }
        private void PopulateGridView()
        {
            this.dgvMenu.AutoGenerateColumns = false;
            this.dgvMenu.DataSource = cr.GetMenu();
            this.dgvMenu.Refresh();
            this.dgvMenu.ClearSelection();
        }

        private void PopulateGridViewTable()
        {
            this.dgvTable.AutoGenerateColumns = false;
            this.dgvTable.DataSource = cr.GetTable();
            this.dgvTable.Refresh();
            this.dgvTable.ClearSelection();
        }


        private void AutoCartAppId()
        {

            var s = cr.AutoLoadOrderId().ToString();
            ce.CartIdGenerate = s;
            txtId.Text = ce.CartIdGenerate;

        }

        private void tileBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
            wd.Show();
            //cr.UpdateTable(te);
            Clear();
            dgvTable.Enabled = true;
        }

        private void mtAdd_Click_1(object sender, EventArgs e)
        {
            CartRepository cr = new CartRepository();
            CartEntity c = new CartEntity();
            if (txtId.Text == "" || txtItem.Text == "" || txtPrice.Text == "" || cmbQuantity.Text == "" || txtTable.Text == "")
            {
                MessageBox.Show("Please Fill up the Fields");
            }
            else
            {

                AutoCartAppId();
                c.Id = txtId.Text;
                c.Item = txtItem.Text;
                c.Table = txtTable.Text;
                c.Price = float.Parse(txtPrice.Text) * Int32.Parse(cmbQuantity.Text);
                c.Quantity = Int32.Parse(cmbQuantity.Text);
            

                cr.Save(c);
                Clear();

            }
        }

        private void tileAdd_Click_1(object sender, EventArgs e)
        {
            if (this.dgvMenu.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select A Row First");
                return;
            }
            else
            {
                this.txtItem.Text = this.dgvMenu.CurrentRow.Cells["FoodName"].Value.ToString();
                this.txtPrice.Text = this.dgvMenu.CurrentRow.Cells["Price"].Value.ToString();
            }
        }

        private void tileAddTable_Click_1(object sender, EventArgs e)
        {

            TableEntity te = new TableEntity();

            if (this.dgvTable.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select A Row First");
                return;
            }
            else
            {
                this.txtTable.Text = this.dgvTable.CurrentRow.Cells["Table"].Value.ToString();
                te.TableId = txtTable.Text;
                cr.UpdateTable(te);
                dgvTable.Enabled = false;
            }
        }

        private void TakeOrder_Load_1(object sender, EventArgs e)
        {
            PopulateGridView();
            AutoCartAppId();
            PopulateGridViewTable();
        }

        private void mtSearch_Click(object sender, EventArgs e)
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
        private void SearchGridView(String Name)
        {
            this.dgvMenu.AutoGenerateColumns = false;
            this.dgvMenu.DataSource = mepo.Search(Name);
            this.dgvMenu.Refresh();
            this.dgvMenu.ClearSelection();
        }
    }
}
