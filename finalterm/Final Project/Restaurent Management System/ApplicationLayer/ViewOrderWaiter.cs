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
using Restaurent_Management_System.EntityLayer;
using Restaurent_Management_System.RepositoryLayer;

namespace Restaurent_Management_System.ApplicationLayer
{
    public partial class ViewOrderWaiter : MetroFramework.Forms.MetroForm
    {

        WaiterDashboard md;

        OrderRepository or = new OrderRepository();
        public ViewOrderWaiter(WaiterDashboard md)
        {
            InitializeComponent();
            this.md = md;
        }
        private void PopulateGridView()
        {
            this.dgvOrder.AutoGenerateColumns = false;
            this.dgvOrder.DataSource = or.GetAllWaiter();
            this.dgvOrder.Refresh();
            this.dgvOrder.ClearSelection();
        }

        private void SearchGridView(String Name)
        {
            this.dgvOrder.AutoGenerateColumns = false;
            this.dgvOrder.DataSource = or.Search(Name);
            this.dgvOrder.Refresh();
            this.dgvOrder.ClearSelection();
        }

        

        private void tileBack_Click(object sender, EventArgs e)
        {
            md.Show();
            this.Hide();
        }

        private void tileBack_Click_1(object sender, EventArgs e)
        {
            md.Show();
            this.Hide();
        }

        private void tileSearch_Click(object sender, EventArgs e)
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

        private void ViewOrderWaiter_Load(object sender, EventArgs e)
        {
            PopulateGridView();
        }

        private void metroTile1_Click_1(object sender, EventArgs e)
        {
            if (this.dgvOrder.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please Select A Row First");
                return;
            }
            else if (this.dgvOrder.SelectedRows.Count == 1)
            {
                var u = this.dgvOrder.CurrentRow.Cells["Id"].Value.ToString();
                string query = "update OrderData set Status = 'Served' where AppId = '" + u + "';";
                int count = DataAccess.ExecuteQuery(query);
                PopulateGridView();

            }
        }
    }
}
